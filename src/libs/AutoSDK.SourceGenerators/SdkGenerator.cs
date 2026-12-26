using System.Collections.Immutable;
using AutoSDK.Generation;
using AutoSDK.Models;
using Microsoft.CodeAnalysis;
namespace AutoSDK.SourceGenerators;

[Generator]
public class SdkGenerator : IIncrementalGenerator
{
    #region Constants

    private const string Id = "OAG";
    private static readonly DiagnosticDescriptor ConfigurationBindingRequiresDependencyInjectionDescriptor = new(
        id: "OAG002",
        title: "Configuration binding requires dependency injection generation",
        messageFormat: "AutoSDK_GenerateConfigurationBinding requires AutoSDK_GenerateDependencyInjection=true.",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);
    private static readonly DiagnosticDescriptor SplitByTagsRequiresCliDescriptor = new(
        id: "OAG004",
        title: "Split-by-tags generation requires the AutoSDK CLI",
        messageFormat: "AutoSDK_SplitByTags is ignored by the source generator because a Roslyn generator cannot create projects. Run 'autosdk generate --split-by-tags' instead.",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);
    private static readonly DiagnosticDescriptor JsonSerializerContextCompositionDescriptor = new(
        id: "OAG003",
        title: "Generated converters composed with JSON serializer context",
        messageFormat: "AutoSDK composed JSON serializer context '{0}' with {1} generated converter(s): {2}",
        category: "Generation",
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true);

    #endregion

    #region Methods

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var declaredSettings = context.DetectSettings();
        context.RegisterSourceOutput(declaredSettings, ReportInvalidSettings);

        // Split-by-tags changes the shape of the emitted code *and* requires new project files.
        // A Roslyn generator cannot create projects, so honouring only half of the mode would leave
        // consumers with code that never compiles. It is reported through OAG004 and switched off
        // here so generator output is exactly what it was before the mode existed.
        var settings = declaredSettings.Select(static (x, _) => x with { SplitByTags = false });

        var data = context.AdditionalTextsProvider
            .Combine(context.AnalyzerConfigOptionsProvider)
            .Where(static pair =>
                pair.Right.GetOption(pair.Left, "OpenApiSpecification", prefix: "AutoSDK")?.ToUpperInvariant() == "TRUE" ||
                pair.Right.GetOption(pair.Left, "AsyncApiSpecification", prefix: "AutoSDK")?.ToUpperInvariant() == "TRUE")
            .Select((pair, cancellationToken) => (
                GetContent(pair.Left, cancellationToken),
                pair.Right.GetSettings(prefix: "AutoSDK", additionalText: pair.Left) with { SplitByTags = false }))
            .Combine(settings)
            .SelectAndReportExceptions(CSharpPipeline.PrepareAndEnrich, context, Id);

        var supportData = settings.Combine(data.Collect());

        supportData
            .SelectAndReportExceptions((x, c) => ShouldGeneratePolyfills(x.Right)
                ? Sources.Polyfills(x.Left, c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);
        supportData
            .SelectAndReportExceptions((x, c) => ShouldGenerateExceptions(x.Right)
                ? Sources.Exceptions(x.Left, c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);
        supportData
            .SelectAndReportExceptions((x, c) => ShouldGeneratePathBuilder(x.Right)
                ? Sources.PathBuilder(x.Left, c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectAndReportExceptions((x, c) => x.Clients.Any(static y => y.UsesServerSelectionSupport) ||
                                                x.Methods.Any(static y => y.ClientUsesServerSelectionSupport)
                ? Sources.ServerSelectionSupport(x.Converters.Settings, c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .Collect()
            .SelectMany(static (x, _) => GetOptionsSupportSettings(x))
            .SelectAndReportExceptions((x, c) => Sources.OptionsSupport(
                x.Settings,
                includePollingSupport: x.IncludePollingSupport,
                cancellationToken: c), context, Id)
            .AddSource(context);
        data
            .Collect()
            .SelectMany(static (x, _) => GetDependencyInjectionSettings(x))
            .SelectAndReportExceptions((x, c) => Sources.DependencyInjection(
                x.Client,
                includeConfigurationBinding: x.IncludeConfigurationBinding,
                cancellationToken: c), context, Id)
            .AddSource(context);
        data
            .Collect()
            .SelectMany(static (x, _) => GetHttpResilienceExtensionSettings(x))
            .SelectAndReportExceptions((x, c) => Sources.HttpResilienceExtensions(x, c), context, Id)
            .AddSource(context);
        data
            .Collect()
            .SelectMany(static (x, _) => GetCloudSigningHelperSettings(x))
            .SelectAndReportExceptions((x, c) => Sources.CloudSigningHelpers(x, c), context, Id)
            .AddSource(context);
        supportData
            .SelectAndReportExceptions((x, c) => ShouldGenerateSecuritySupport(x.Right)
                ? Sources.SecuritySupport(x.Left, c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);
        supportData
            .SelectAndReportExceptions((x, c) => ShouldGenerateUnixTimestampJsonConverter(x.Right)
                ? Sources.UnixTimestampJsonConverter(x.Left, c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);

        data
            .SelectAndReportExceptions((x, c) => x.Methods.Any(static y => Sources.ShouldGenerateResponseStreamSupport(y))
                ? Sources.ResponseStream(x.Converters.Settings, c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectAndReportExceptions((x, c) => x.Methods.Any(static y => Sources.ShouldGenerateBufferSupport(y))
                ? Sources.BufferSupport(x.Converters.Settings, c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectAndReportExceptions((x, c) => x.Methods.Any(y => y.GenerateResponseWrapper && !y.EnumerableStream)
                ? Sources.HttpResponse(
                    x.Converters.Settings,
                    x.Converters.GlobalSettings.Namespace,
                    c)
                : FileWithName.Empty
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Methods)
            .SelectAndReportExceptions((x, c) => Sources.Method(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Methods)
            .SelectAndReportExceptions((x, c) => Sources.MethodInterface(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Clients)
            .SelectAndReportExceptions((x, c) => Sources.Client(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Clients)
            .SelectAndReportExceptions((x, c) => Sources.ClientInterface(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Authorizations)
            .SelectAndReportExceptions((x, c) => Sources.Authorization(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Authorizations)
            .SelectAndReportExceptions((x, c) => Sources.AuthorizationInterface(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .Select(static (x, _) => x.Authorizations)
            .SelectAndReportExceptions((x, c) => Sources.MainAuthorizationConstructor(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Clients
                .Where(static client => client.Id != "MainConstructor")
                .SelectMany(client => new[]
                {
                    Sources.ClientAuthorization(client, x.Authorizations),
                    Sources.ClientAuthorizationInterface(client, x.Authorizations),
                    Sources.ClientAuthorizationConstructor(client, x.Authorizations),
                }))
            .SelectAndReportExceptions(static (x, _) => x.AsFileWithName(), context, Id)
            .AddSource(context);
        
        data
            .SelectMany(static (x, _) => x.Classes)
            .SelectAndReportExceptions((x, c) => Sources.Class(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Classes)
            .SelectAndReportExceptions((x, c) => Sources.ClassJsonExtensions(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Classes
                .Where(y => x.WebSocketOperations.Any(z => z.MessageType.CSharpTypeWithoutNullability == y.GlobalClassName)))
            .SelectAndReportExceptions((x, c) => Sources.ClassWebSocketBinaryPayloadHelpers(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        
        data
            .SelectMany(static (x, _) => x.Enums)
            .SelectAndReportExceptions((x, c) => Sources.Enum(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .Select(static (x, _) => (Converters: x.Converters, Types: x.Types))
            .SelectAndReportExceptions((x, c) => Sources.JsonSerializerContextTypes(x.Converters, x.Types, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
    
        data
            .SelectMany(static (x, _) => x.Enums)
            .SelectAndReportExceptions((x, c) => Sources.EnumJsonConverter(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.Enums)
            .SelectAndReportExceptions((x, c) => Sources.EnumNullableJsonConverter(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        
        data
            .SelectMany(static (x, _) => x.AnyOfs)
            .SelectAndReportExceptions((x, c) => Sources.AnyOf(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.AnyOfs)
            .SelectAndReportExceptions((x, c) => Sources.AnyOfJsonExtensions(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.AnyOfs)
            .SelectAndReportExceptions((x, c) => Sources.AnyOfJsonConverter(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        // data
        //     .SelectMany(static (x, _) => x.AnyOfs)
        //     .SelectAndReportExceptions((x, c) => Sources.AnyOfJsonConverterFactory(x, c)
        //         .AsFileWithName(), context, Id)
        //     .AddSource(context);
        
        data
            .Select(static (x, _) => x.Converters)
            .SelectAndReportExceptions((x, c) => Sources.JsonSerializerContextConverters(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        var jsonSerializerContextWrapperClients = data
            .Collect()
            .SelectMany(static (x, _) => GetJsonSerializerContextWrapperClients(x));
        jsonSerializerContextWrapperClients
            .SelectAndReportExceptions((x, c) => Sources.JsonSerializerContextWrapper(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        context.RegisterSourceOutput(
            jsonSerializerContextWrapperClients,
            ReportJsonSerializerContextComposition);

        // WebSocket client generation (from AsyncAPI specs)
        data
            .SelectMany(static (x, _) => x.WebSocketClients)
            .SelectAndReportExceptions((x, c) => Sources.WebSocketClient(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.WebSocketOperations
                .Where(y => y.Direction == AutoSDK.Models.WebSocketDirection.Send)
                .Select(y => (Operation: y, MessageModel: x.Classes.FirstOrDefault(z => z.GlobalClassName == y.MessageType.CSharpTypeWithoutNullability))))
            .SelectAndReportExceptions((x, c) => Sources.WebSocketSendMethod(x.Operation, x.MessageModel, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
        data
            .SelectMany(static (x, _) => x.WebSocketClients)
            .SelectAndReportExceptions((x, c) => Sources.WebSocketReceiveMethod(x, c)
                .AsFileWithName(), context, Id)
            .AddSource(context);
    }

    private static string GetContent(AdditionalText additionalText, CancellationToken cancellationToken = default)
    {
        return additionalText.Path.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            ? Task.Run(() => new HttpClient().GetStringAsync(new Uri(additionalText.Path)), cancellationToken).Result
            : additionalText.GetText(cancellationToken)?.ToString() ?? string.Empty;
    }

    private static bool ShouldGeneratePolyfills(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data.Any(static x =>
            x.Converters.Settings.GeneratePolyfills &&
            !x.Methods.IsEmpty);
    }

    private static bool ShouldGenerateExceptions(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data.Any(static x =>
            x.Converters.Settings.GenerateExceptions &&
            (!x.Methods.IsEmpty || !x.Clients.IsEmpty));
    }

    private static bool ShouldGeneratePathBuilder(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data.Any(static x =>
            !x.Methods.IsEmpty ||
            !x.Clients.IsEmpty ||
            !x.WebSocketClients.IsEmpty);
    }

    private static bool ShouldGenerateOptionsSupport(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data.Any(static x =>
            !x.Methods.IsEmpty ||
            !x.Clients.IsEmpty);
    }

    private static IEnumerable<(CSharpSettings Settings, bool IncludePollingSupport)> GetOptionsSupportSettings(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data
            .Where(static x =>
                !x.Methods.IsEmpty ||
                !x.Clients.IsEmpty)
            .GroupBy(static x => x.Converters.Settings.Namespace, StringComparer.Ordinal)
            .Select(static x => (
                Settings: CSharpSettings.FromSettings(x.First().Converters.Settings),
                IncludePollingSupport: x.Any(static y => y.Methods.Any(static z => !z.PollingOperations.IsEmpty))));
    }

    private static IEnumerable<(Client Client, bool IncludeConfigurationBinding)> GetDependencyInjectionSettings(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data
            .Where(static x =>
                x.Converters.Settings.GenerateDependencyInjection &&
                !x.Clients.IsEmpty)
            .SelectMany(static x => x.Clients
                .Where(static client => client.Id == "MainConstructor")
                .Select(client => (
                    Client: client,
                    IncludeConfigurationBinding: x.Converters.Settings.GenerateConfigurationBinding)))
            .GroupBy(
                static x => $"{x.Client.Settings.Namespace}\n{x.Client.ClassName}",
                StringComparer.Ordinal)
            .Select(static x => x.First());
    }

    private static IEnumerable<CSharpSettings> GetHttpResilienceExtensionSettings(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data
            .Where(static x =>
                x.Converters.Settings.GenerateHttpResilienceExtensions &&
                (!x.Methods.IsEmpty || !x.Clients.IsEmpty))
            .GroupBy(static x => x.Converters.Settings.Namespace, StringComparer.Ordinal)
            .Select(static x => CSharpSettings.FromSettings(x.First().Converters.Settings));
    }

    private static IEnumerable<CSharpSettings> GetCloudSigningHelperSettings(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data
            .Where(static x => x.Converters.Settings.GenerateCloudSigningHelpers)
            .GroupBy(
                static x => $"{x.Converters.Settings.Namespace}\n{x.Converters.Settings.CloudSigningHelperClassName}",
                StringComparer.Ordinal)
            .Select(static x => CSharpSettings.FromSettings(x.First().Converters.Settings));
    }

    private static bool ShouldGenerateSecuritySupport(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data.Any(static x => !x.Authorizations.IsEmpty);
    }

    private static bool ShouldGenerateUnixTimestampJsonConverter(ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data.Any(static x =>
            x.Converters.Settings.GenerateJsonSerializerContextTypes ||
            (!x.Clients.IsEmpty &&
             x.Clients.Any(client => !client.Settings.HasJsonSerializerContext())));
    }

    private static IEnumerable<Client> GetJsonSerializerContextWrapperClients(
        ImmutableArray<AutoSDK.Models.Data> data)
    {
        return data
            .Select(static x => x.Converters)
            .Where(static x =>
                !x.Settings.FromCli &&
                !x.Settings.GenerateJsonSerializerContextTypes &&
                x.Settings.HasJsonSerializerContext() &&
                x.Settings.UsesSystemTextJson())
            .GroupBy(
                static x => $"{x.Settings.Namespace}\n{x.Settings.JsonSerializerContext}",
                StringComparer.Ordinal)
            .Select(static x =>
            {
                var client = x.First();
                return client with
                {
                    Converters = x
                        .SelectMany(static y => y.Converters)
                        .Distinct(StringComparer.Ordinal)
                        .ToImmutableArray(),
                };
            });
    }

    private static void ReportInvalidSettings(SourceProductionContext context, Settings settings)
    {
        if (settings.GenerateConfigurationBinding &&
            !settings.GenerateDependencyInjection)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                ConfigurationBindingRequiresDependencyInjectionDescriptor,
                Location.None));
        }

        if (settings.SplitByTags)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                SplitByTagsRequiresCliDescriptor,
                Location.None));
        }
    }

    private static void ReportJsonSerializerContextComposition(
        SourceProductionContext context,
        Client client)
    {
        context.ReportDiagnostic(Diagnostic.Create(
            JsonSerializerContextCompositionDescriptor,
            Location.None,
            client.Settings.JsonSerializerContext,
            client.Converters.Length,
            string.Join(", ", client.Converters)));
    }

    #endregion
}
