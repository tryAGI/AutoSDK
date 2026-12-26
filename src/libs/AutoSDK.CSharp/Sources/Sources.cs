using AutoSDK.Extensions;
using AutoSDK.Models;
using Microsoft.OpenApi;

namespace AutoSDK.Generation;

public static partial class Sources
{
    /// <summary>
    /// A single-space string used as a "trimmed line" placeholder in template ternaries.
    /// <see cref="StringExtensions.RemoveBlankLinesWhereOnlyWhitespaces"/> removes any line
    /// that contains only whitespace, so emitting <c>" "</c> effectively suppresses a line.
    /// Use this as the false-branch of conditionals inside <c>$@"..."</c> templates:
    /// <code>{(condition ? "content" : TrimmedLine)}</code>
    /// </summary>
    internal const string TrimmedLine = " ";

    public static FileWithName HttpFile(
        string tag,
        IReadOnlyList<OperationContext> operations,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{tag}.http",
            Text: GenerateHttpFile(tag, operations));
    }

    public static FileWithName HttpEnvironmentFile(
        IReadOnlyList<OpenApiServer> servers,
        IReadOnlyList<OpenApiSecuritySchemeReference> securitySchemes,
        Uri? documentSelf = null,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: "http-client.env.json",
            Text: GenerateHttpEnvironmentFile(servers, securitySchemes, documentSelf));
    }

    public static FileWithName WebhooksHttpFile(
        IReadOnlyList<OperationContext> operations,
        CancellationToken cancellationToken = default)
    {
        if (operations == null || operations.Count == 0)
        {
            return FileWithName.Empty;
        }

        return new FileWithName(
            Name: "webhooks.http",
            Text: GenerateWebhookHttpFile(operations));
    }

    public static FileWithName Class(
        ModelData modelData,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{modelData.FileNameWithoutExtension}.g.cs",
            Text: GenerateModel(modelData, cancellationToken: cancellationToken));
    }
    
    public static FileWithName ClassJsonExtensions(
        ModelData modelData,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{modelData.FileNameWithoutExtension}.Json.g.cs",
            Text: GenerateClassFromToJsonMethods(modelData, cancellationToken: cancellationToken));
    }
    
    public static FileWithName ClassValidation(
        ModelData modelData,
        CancellationToken cancellationToken = default)
    {
        if (!modelData.Settings.GenerateModelValidationMethods)
        {
            return FileWithName.Empty;
        }
        
        return new FileWithName(
            Name: $"{modelData.FileNameWithoutExtension}.IValidatableObject.g.cs",
            Text: GenerateClassValidationMethods(modelData, cancellationToken: cancellationToken));
    }
    
    public static FileWithName Enum(
        ModelData modelData,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{modelData.FileNameWithoutExtension}.g.cs",
            Text: GenerateModel(modelData, cancellationToken: cancellationToken));
    }
    
    public static FileWithName Command(
        EndPoint endPoint,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{endPoint.GlobalSettings.Namespace}.Commands.{endPoint.CliCommandClassName}.g.cs",
            Text: GenerateCommand(endPoint, cancellationToken: cancellationToken));
    }
    
    public static FileWithName GroupCommand(
        Tag tag,
        EquatableArray<EndPoint> methods,
        CancellationToken cancellationToken = default)
    {
        if (methods.IsEmpty)
        {
            return FileWithName.Empty;
        }
        
        return new FileWithName(
            Name: $"{methods[0].GlobalSettings.Namespace}.Commands.{tag.SingularizedName}GroupCommand.g.cs",
            Text: GenerateGroupCommand(tag, methods, cancellationToken: cancellationToken));
    }
    
    public static FileWithName MainCommand(
        EquatableArray<Tag> values,
        CancellationToken cancellationToken = default)
    {
        if (values.IsEmpty)
        {
            return FileWithName.Empty;
        }
        
        return new FileWithName(
            Name: $"{values[0].GlobalSettings.Namespace}.Commands.MainCommand.g.cs",
            Text: GenerateMainCommand(values, cancellationToken: cancellationToken));
    }
    
    public static FileWithName AddCommands(
        EquatableArray<EndPoint> methods,
        EquatableArray<Tag> tags,
        CancellationToken cancellationToken = default)
    {
        if (methods.IsEmpty || tags.IsEmpty)
        {
            return FileWithName.Empty;
        }
        
        return new FileWithName(
            Name: $"{methods[0].Settings.Namespace}.ServiceCollectionExtensions.AddCommands.g.cs",
            Text: GenerateAddCommands(methods, tags, cancellationToken: cancellationToken));
    }
    
    public static FileWithName AnyOf(
        AnyOfData data,
        CancellationToken cancellationToken = default)
    {
        var name = string.IsNullOrWhiteSpace(data.Name)
            ? $"{data.Namespace}.{data.SubType}.{data.Count}"
            : $"{data.Namespace}.Models.{data.Name}";
        
        return new FileWithName(
            Name: $"{name}.g.cs",
            Text: GenerateAnyOf(data, cancellationToken: cancellationToken));
    }
    
    public static FileWithName AnyOfJsonExtensions(
        AnyOfData data,
        CancellationToken cancellationToken = default)
    {
        var name = string.IsNullOrWhiteSpace(data.Name)
            ? $"{data.Namespace}.{data.SubType}.{data.Count}"
            : $"{data.Namespace}.Models.{data.Name}";
        
        return new FileWithName(
            Name: $"{name}.Json.g.cs",
            Text: GenerateAnyOfFromToJsonMethods(data, cancellationToken: cancellationToken));
    }
    
    public static FileWithName AnyOfValidation(
        AnyOfData data,
        CancellationToken cancellationToken = default)
    {
        if (!data.Settings.GenerateModelValidationMethods)
        {
            return FileWithName.Empty;
        }

        var name = string.IsNullOrWhiteSpace(data.Name)
            ? $"{data.Namespace}.{data.SubType}.{data.Count}"
            : $"{data.Namespace}.Models.{data.Name}";
        
        return new FileWithName(
            Name: $"{name}.IValidatableObject.g.cs",
            Text: GenerateAnyOfValidationMethods(data, cancellationToken: cancellationToken));
    }
    
    public static FileWithName AnyOfJsonConverter(
        AnyOfData data,
        CancellationToken cancellationToken = default)
    {
        if (data.Settings.UsesNewtonsoftJson())
        {
            return FileWithName.Empty;
        }
        
        var name = string.IsNullOrWhiteSpace(data.Name)
            ? $"{data.SubType}{data.Count}"
            : data.Name;

        return new FileWithName(
            Name: $"{data.Namespace}.JsonConverters.{name}.g.cs",
            Text: GenerateAnyOfJsonConverter(data, cancellationToken: cancellationToken));
    }
    
    public static FileWithName EnumJsonConverter(
        ModelData data,
        CancellationToken cancellationToken = default)
    {
        if (data.Style != ModelStyle.Enumeration)
        {
            return FileWithName.Empty;
        }
        
        return new FileWithName(
            Name: $"{data.Namespace}.JsonConverters.{data.ClassName}.g.cs",
            Text: GenerateEnumJsonConverter(data, cancellationToken: cancellationToken));
    }
    
    public static FileWithName EnumNullableJsonConverter(
        ModelData data,
        CancellationToken cancellationToken = default)
    {
        if (data.Style != ModelStyle.Enumeration)
        {
            return FileWithName.Empty;
        }
        
        return new FileWithName(
            Name: $"{data.Namespace}.JsonConverters.{data.ClassName}Nullable.g.cs",
            Text: GenerateEnumNullableJsonConverter(data, cancellationToken: cancellationToken));
    }

    // Not used in the current implementation because not compatible with NativeAOT
    // public static FileWithName AnyOfJsonConverterFactory(
    //     AnyOfData anyOf,
    //     CancellationToken cancellationToken = default)
    // {
    //     if (anyOf.Settings.JsonSerializerType == JsonSerializerType.NewtonsoftJson ||
    //         anyOf.IsNamed)
    //     {
    //         return FileWithName.Empty;
    //     }
    //     
    //     return new FileWithName(
    //         Name: $"JsonConverters.{anyOf.SubType}Factory{anyOf.Count}.g.cs",
    //         Text: GenerateAnyOfJsonConverterFactory(anyOf, cancellationToken: cancellationToken));
    // }
    
    public static FileWithName UnixTimestampJsonConverter(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.JsonConverters.UnixTimestamp.g.cs",
            Text: GenerateUnixTimestampJsonConverter(settings, cancellationToken: cancellationToken));
    }
    
    public static FileWithName JsonSerializerContextTypes(
        Client client,
        EquatableArray<TypeData> types,
        CancellationToken cancellationToken = default)
    {
        return JsonSerializerContextTypes(
            client,
            types,
            new JsonSerializerContextGenerationState(),
            cancellationToken);
    }

    internal static FileWithName JsonSerializerContextTypes(
        Client client,
        EquatableArray<TypeData> types,
        JsonSerializerContextGenerationState generationState,
        CancellationToken cancellationToken = default)
    {
        if (types.IsEmpty)
        {
            return FileWithName.Empty;
        }
        
        var contextTypesClassName = GetJsonSerializerContextTypesClassName(client);
        return new FileWithName(
            Name: $"{client.Settings.Namespace}.{contextTypesClassName}.g.cs",
            Text: GenerateJsonSerializerContextTypes(
                client.Settings.Namespace,
                types,
                generationState,
                contextTypesClassName,
                cancellationToken));
    }
    
    public static FileWithName JsonSerializerContext(
        Client client,
        EquatableArray<TypeData> types,
        CancellationToken cancellationToken = default)
    {
        return JsonSerializerContext(
            client,
            types,
            new JsonSerializerContextGenerationState(),
            fallbackContextNames: null,
            cancellationToken: cancellationToken);
    }

    internal static FileWithName JsonSerializerContext(
        Client client,
        EquatableArray<TypeData> types,
        JsonSerializerContextGenerationState generationState,
        IReadOnlyList<string>? fallbackContextNames = null,
        IReadOnlyCollection<ModelData>? models = null,
        bool includeFallbackConverters = true,
        bool internalContext = false,
        SharedJsonMetadataPlan? sharedMetadata = null,
        CancellationToken cancellationToken = default)
    {
        if (!client.Settings.FromCli ||
            !client.Settings.ShouldGenerateJsonSerializerContextTypes())
        {
            return FileWithName.Empty;
        }

        var fileNameWithoutExtension = client.FileNameWithoutExtension.TrimEnd('.');
        if (string.IsNullOrWhiteSpace(fileNameWithoutExtension))
        {
            fileNameWithoutExtension = client.Settings.Namespace;
        }
        
        var contextClassName = GetJsonSerializerContextClassName(client);
        var contextFileSuffix = contextClassName == "SourceGenerationContext" || fallbackContextNames is not null
            ? "JsonSerializerContext"
            : $"{contextClassName}.JsonSerializerContext";
        return new FileWithName(
            Name: $"{fileNameWithoutExtension}.{contextFileSuffix}.g.cs",
            Text: GenerateJsonSerializerContext(
                client,
                types,
                generationState,
                fallbackContextNames,
                models,
                includeFallbackConverters,
                internalContext,
                sharedMetadata,
                cancellationToken));
    }

    private static string GetJsonSerializerContextClassName(Client client)
    {
        var contextName = client.Settings.JsonSerializerContext;
        return contextName.Contains('.')
            ? contextName.Substring(contextName.LastIndexOf('.') + 1)
            : "SourceGenerationContext";
    }

    private static string GetJsonSerializerContextTypesClassName(Client client)
    {
        var contextClassName = GetJsonSerializerContextClassName(client);
        return contextClassName == "SourceGenerationContext"
            ? "JsonSerializerContextTypes"
            : $"{contextClassName}Types";
    }
    
    public static FileWithName JsonSerializerContextConverters(
        Client client,
        CancellationToken cancellationToken = default)
    {
        if (!client.Settings.ShouldGenerateJsonSerializerContextTypes())
        {
            return FileWithName.Empty;
        }
        
        return new FileWithName(
            Name: $"{client.Settings.Namespace}.JsonSerializerContextConverters.g.cs",
            Text: GenerateJsonSerializerContextConverters(client));
    }
    
    public static FileWithName Client(
        Client client,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{client.FileNameWithoutExtension}.g.cs",
            Text: GenerateClient(client));
    }
    
    public static FileWithName ClientInterface(
        Client client,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{client.InterfaceFileNameWithoutExtension}.g.cs",
            Text: GenerateClientInterface(client));
    }
    
    public static FileWithName Method(
        EndPoint endPoint,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{endPoint.FileNameWithoutExtension}.g.cs",
            Text: GenerateEndPoint(endPoint, cancellationToken: cancellationToken));
    }
    
    public static FileWithName MethodInterface(
        EndPoint endPoint,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{endPoint.InterfaceFileNameWithoutExtension}.g.cs",
            Text: GenerateEndPointInterface(endPoint, cancellationToken: cancellationToken));
    }
    
    public static FileWithName Authorization(
        Authorization authorization,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{authorization.Settings.Namespace}.{authorization.Settings.ClassName}.Authorizations.{authorization.FriendlyName}.g.cs",
            Text: GenerateAuthorization(authorization));
    }
    
    public static FileWithName AuthorizationInterface(
        Authorization authorization,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{authorization.Settings.Namespace}.I{authorization.Settings.ClassName}.Authorizations.{authorization.FriendlyName}.g.cs",
            Text: GenerateAuthorizationInterface(authorization));
    }
    
    /// <summary>
    /// The OAuth2 support types emitted as namespace-level types, so split-by-tags families can
    /// keep them in the Core package instead of nesting them in the facade's root client.
    /// </summary>
    /// <remarks>
    /// Empty outside split mode, where the types stay nested exactly as before. Only the first
    /// OAuth2 authorization contributes, matching the nested form: the type family is emitted once
    /// per document, not once per scheme.
    /// </remarks>
    public static FileWithName OAuth2SupportTypes(
        EquatableArray<Authorization> authorizations,
        CancellationToken cancellationToken = default)
    {
        var oAuth2Authorization = authorizations
            .FirstOrDefault(static x => x.Type is SecuritySchemeType.OAuth2 && x.Settings.SplitByTags);
        if (oAuth2Authorization.Settings.Namespace is null or "")
        {
            return FileWithName.Empty;
        }

        return new FileWithName(
            Name: $"{oAuth2Authorization.Settings.Namespace}.AutoSDKOAuth2.g.cs",
            Text: GenerateOAuth2SupportTypesFile(oAuth2Authorization));
    }

    public static FileWithName MainAuthorizationConstructor(
        EquatableArray<Authorization> authorizations,
        CancellationToken cancellationToken = default)
    {
        if (authorizations.IsEmpty)
        {
            return FileWithName.Empty;
        }
        
        var mainAuthorization = authorizations[0];
        
        return new FileWithName(
            Name: $"{mainAuthorization.Settings.Namespace}.{mainAuthorization.Settings.ClassName}.Constructors.{mainAuthorization.FriendlyName}.g.cs",
            Text: GenerateMainAuthorizationConstructor(mainAuthorization));
    }

    public static FileWithName ClientAuthorization(
        Client client,
        EquatableArray<Authorization> authorizations,
        CancellationToken cancellationToken = default)
    {
        if (!TryCreatePrimaryClientAuthorization(client, authorizations, out var authorization))
        {
            return FileWithName.Empty;
        }

        return new FileWithName(
            Name: $"{authorization.Settings.Namespace}.{client.ClassName}.Authorizations.{authorization.FriendlyName}.g.cs",
            Text: GenerateAuthorization(authorization));
    }

    public static FileWithName ClientAuthorizationInterface(
        Client client,
        EquatableArray<Authorization> authorizations,
        CancellationToken cancellationToken = default)
    {
        if (!TryCreatePrimaryClientAuthorization(client, authorizations, out var authorization))
        {
            return FileWithName.Empty;
        }

        return new FileWithName(
            Name: $"{authorization.Settings.Namespace}.I{client.ClassName}.Authorizations.{authorization.FriendlyName}.g.cs",
            Text: GenerateAuthorizationInterface(authorization));
    }

    public static FileWithName ClientAuthorizationConstructor(
        Client client,
        EquatableArray<Authorization> authorizations,
        CancellationToken cancellationToken = default)
    {
        if (!TryCreatePrimaryClientAuthorization(client, authorizations, out var authorization))
        {
            return FileWithName.Empty;
        }

        return new FileWithName(
            Name: $"{authorization.Settings.Namespace}.{client.ClassName}.Constructors.{authorization.FriendlyName}.g.cs",
            Text: GenerateMainAuthorizationConstructor(authorization));
    }

    private static bool TryCreatePrimaryClientAuthorization(
        Client client,
        EquatableArray<Authorization> authorizations,
        out Authorization authorization)
    {
        authorization = default;
        if (client.Id == "MainConstructor" || authorizations.IsEmpty)
        {
            return false;
        }

        var primaryAuthorization = authorizations[0];
        var supportsConfiguredSimpleScheme =
            primaryAuthorization.Type is SecuritySchemeType.Http or SecuritySchemeType.ApiKey &&
            !primaryAuthorization.Settings.SecuritySchemes.IsDefaultOrEmpty;
        var supportsTokenScheme =
            primaryAuthorization.Type is SecuritySchemeType.OAuth2 or SecuritySchemeType.OpenIdConnect;
        if ((!supportsConfiguredSimpleScheme && !supportsTokenScheme) ||
            GetMainAuthorizationConstructorParameters(primaryAuthorization).Length == 0)
        {
            return false;
        }

        authorization = primaryAuthorization with
        {
            Settings = primaryAuthorization.Settings with
            {
                ClassName = client.ClassName,
            },
        };
        return true;
    }
    
    public static FileWithName Polyfills(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.Polyfills.g.cs",
            Text: GeneratePolyfills(settings));
    }
    
    public static FileWithName Exceptions(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.Exceptions.g.cs",
            Text: GenerateExceptions(settings));
    }
    
    public static FileWithName PathBuilder(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.PathBuilder.g.cs",
            Text: GeneratePathBuilder(settings, cancellationToken: cancellationToken));
    }

    public static FileWithName ServerSelectionSupport(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.ServerSelection.g.cs",
            Text: GenerateServerSelectionSupport(settings));
    }

    public static FileWithName OptionsSupport(
        CSharpSettings settings,
        bool includePollingSupport = false,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.OptionsSupport.g.cs",
            Text: GenerateOptionsSupport(
                settings,
                includePollingSupport: includePollingSupport,
                cancellationToken: cancellationToken));
    }

    public static FileWithName DependencyInjection(
        Client client,
        bool includeConfigurationBinding = false,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{client.Settings.Namespace}.{client.ClassName}.DependencyInjection.g.cs",
            Text: GenerateDependencyInjection(
                client,
                includeConfigurationBinding: includeConfigurationBinding,
                cancellationToken: cancellationToken));
    }

    public static FileWithName HttpResilienceExtensions(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.HttpResilience.g.cs",
            Text: GenerateHttpResilienceExtensions(
                settings,
                cancellationToken: cancellationToken));
    }

    public static FileWithName SecuritySupport(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.Security.g.cs",
            Text: GenerateSecuritySupport(settings, cancellationToken: cancellationToken));
    }

    public static FileWithName WebhookVerifier(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (!settings.GenerateWebhookVerifier)
        {
            return FileWithName.Empty;
        }

        var className = GetWebhookVerifierClassName(settings);

        return new FileWithName(
            Name: $"{settings.Namespace}.{className}.g.cs",
            Text: GenerateWebhookVerifier(settings, className, cancellationToken: cancellationToken));
    }

    public static FileWithName DynamicMultipartHelpers(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (!settings.GenerateDynamicMultipartHelpers)
        {
            return FileWithName.Empty;
        }

        var className = GetDynamicMultipartHelperClassName(settings);

        return new FileWithName(
            Name: $"{settings.Namespace}.{className}.g.cs",
            Text: GenerateDynamicMultipartHelpers(settings, className, cancellationToken: cancellationToken));
    }

    public static FileWithName PromptTemplateHelpers(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (!settings.GeneratePromptTemplateHelpers)
        {
            return FileWithName.Empty;
        }

        var className = GetPromptTemplateHelperClassName(settings);

        return new FileWithName(
            Name: $"{settings.Namespace}.{className}.g.cs",
            Text: GeneratePromptTemplateHelpers(settings, className, cancellationToken: cancellationToken));
    }

    public static FileWithName ObservabilityLifecycleHelpers(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (!settings.GenerateObservabilityLifecycleHelpers)
        {
            return FileWithName.Empty;
        }

        var className = GetObservabilityLifecycleHelperClassName(settings);

        return new FileWithName(
            Name: $"{settings.Namespace}.{className}.g.cs",
            Text: GenerateObservabilityLifecycleHelpers(settings, className, cancellationToken: cancellationToken));
    }

    public static FileWithName PredictionWorkflowHelpers(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (!settings.GeneratePredictionWorkflowHelpers)
        {
            return FileWithName.Empty;
        }

        var className = GetPredictionWorkflowHelperClassName(settings);

        return new FileWithName(
            Name: $"{settings.Namespace}.{className}.g.cs",
            Text: GeneratePredictionWorkflowHelpers(settings, className, cancellationToken: cancellationToken));
    }

    public static FileWithName EvaluationWorkflowHelpers(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (!settings.GenerateEvaluationWorkflowHelpers)
        {
            return FileWithName.Empty;
        }

        var className = GetEvaluationWorkflowHelperClassName(settings);

        return new FileWithName(
            Name: $"{settings.Namespace}.{className}.g.cs",
            Text: GenerateEvaluationWorkflowHelpers(settings, className, cancellationToken: cancellationToken));
    }

    public static FileWithName CloudSigningHelpers(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (!settings.GenerateCloudSigningHelpers)
        {
            return FileWithName.Empty;
        }

        var className = GetCloudSigningHelperClassName(settings);

        return new FileWithName(
            Name: $"{settings.Namespace}.{className}.g.cs",
            Text: GenerateCloudSigningHelpers(settings, className, cancellationToken: cancellationToken));
    }

    public static FileWithName BufferSupport(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return new FileWithName(
            Name: $"{settings.Namespace}.AutoSDKBufferSupport.g.cs",
            Text: GenerateBufferSupport(settings));
    }

    public static FileWithName ResponseStream(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.ResponseStream.g.cs",
            Text: GenerateResponseStream(settings));
    }

    public static FileWithName HttpResponse(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return HttpResponse(settings, settings.Namespace, cancellationToken);
    }

    public static FileWithName HttpResponse(
        CSharpSettings settings,
        string exceptionNamespace,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.AutoSDKHttpResponse.g.cs",
            Text: GenerateHttpResponse(settings, exceptionNamespace));
    }

    public static FileWithName AwsEventStreamSupport(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        return new FileWithName(
            Name: $"{settings.Namespace}.AutoSDKAwsEventStream.g.cs",
            Text: GenerateAwsEventStreamSupport(settings, cancellationToken));
    }

    public static FileWithName PageableHelpers(
        CSharpSettings settings,
        CancellationToken cancellationToken = default)
    {
        if (!settings.GeneratePageableHelpers)
        {
            return new FileWithName(
                Name: $"{settings.Namespace}.AutoSDKPager.g.cs",
                Text: string.Empty);
        }

        return new FileWithName(
            Name: $"{settings.Namespace}.AutoSDKPager.g.cs",
            Text: GeneratePageableHelpers(settings, cancellationToken));
    }
}
