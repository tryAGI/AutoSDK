using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using AutoSDK.Extensions;
using AutoSDK.Helpers;
using AutoSDK.Models;
using AutoSDK.Naming.Clients;
using AutoSDK.Naming.Models;
using AutoSDK.Packaging;

namespace AutoSDK.Generation;

public static class CSharpPipeline
{
    private const int MaxRenderParallelism = 8;

    public static Models.Data PrepareAndEnrich(
        ((string Text, Settings Settings) Context, Settings GlobalSettings) tuple,
        CancellationToken cancellationToken = default)
    {
        return PrepareAndEnrichWithCoreResult(tuple, cancellationToken).Data;
    }

    public static (Models.Data Data, CorePipelineResult CoreResult) PrepareAndEnrichWithCoreResult(
        ((string Text, Settings Settings) Context, Settings GlobalSettings) tuple,
        CancellationToken cancellationToken = default)
    {
        var totalTime = System.Diagnostics.Stopwatch.StartNew();
        var coreResult = PrepareCore(tuple, cancellationToken);
        var data = Enrich(coreResult, cancellationToken);
        return (data with
        {
            Times = data.Times with
            {
                Total = totalTime.Elapsed,
            },
        }, coreResult);
    }

    private static CorePipelineResult PrepareCore(
        ((string Text, Settings Settings) Context, Settings GlobalSettings) tuple,
        CancellationToken cancellationToken)
    {
        return CorePipeline.Prepare(
            tuple,
            static (document, settings) => document.GetSchemas((CSharpSettings)settings),
            ApplyModelNaming,
            static text => text.ToClassName(),
            static text => text.ToPropertyName(),
            cancellationToken);
    }

    public static void ApplyModelNaming(IReadOnlyList<SchemaContext> schemas)
    {
        schemas = schemas ?? throw new ArgumentNullException(nameof(schemas));

        for (var i = 0; i < schemas.Count; i++)
        {
            if (schemas[i].IsModel)
            {
                _ = ModelNameGenerator.ComputeId(schemas[i]);
            }
        }

        ModelNameGenerator.ResolveCollisions(schemas);
    }

    public static Models.Data PrepareAndEnrich(
        ((string Text, CSharpSettings Settings) Context, CSharpSettings GlobalSettings) tuple,
        CancellationToken cancellationToken = default)
    {
        return PrepareAndEnrich(
            (
                (tuple.Context.Text, tuple.Context.Settings.ToSettings()),
                tuple.GlobalSettings.ToSettings()
            ),
            cancellationToken);
    }

    public static Models.Data Enrich(
        CorePipelineResult coreResult,
        CancellationToken cancellationToken = default)
    {
        return coreResult.Format switch
        {
            SpecFormat.AsyncApi => AsyncApiData.Enrich(coreResult, cancellationToken),
            _ => Data.Enrich(coreResult, cancellationToken),
        };
    }

    public static IReadOnlyList<FileWithName> GenerateFiles(
        CorePipelineResult coreResult,
        CancellationToken cancellationToken = default)
    {
        return GenerateFiles(Enrich(coreResult, cancellationToken), cancellationToken);
    }

    public static IReadOnlyList<FileWithName> GenerateFiles(
        Models.Data data,
        CancellationToken cancellationToken = default)
    {
        return GenerateFilesCore(data, collectDiagnostics: false, cancellationToken).Files;
    }

    public static CSharpRenderResult GenerateFilesWithDiagnostics(
        Models.Data data,
        CancellationToken cancellationToken = default)
    {
        return GenerateFilesCore(data, collectDiagnostics: true, cancellationToken);
    }

    private static CSharpRenderResult GenerateFilesCore(
        Models.Data data,
        bool collectDiagnostics,
        CancellationToken cancellationToken)
    {
        var settings = data.Converters.Settings;

        // Split packages retarget model defaults to their owning package. Monolithic operation
        // scopes keep endpoint and model helpers off the complete SDK's serializer graph, while
        // preserving the public facade context for callers who explicitly request every model.
        var serializerPlan = !settings.SplitByTags && settings.FromCli &&
                             settings.ShouldGenerateJsonSerializerContextTypes() &&
                             settings.UsesSystemTextJson() && settings.UseSharedJsonMetadata
            ? SerializerContextPlan.Create(data)
            : null;
        var modelOwners = settings.SplitByTags
            ? ModelOwnershipResolver.Resolve(data)
            : serializerPlan is null ? ResolveLargeMonolithicContextOwners(data) : EmptyOwners;
        var partitionedMonolithicContext = !settings.SplitByTags && modelOwners.Count != 0;
        var tagReachability = !partitionedMonolithicContext && ShouldGenerateTreeShakeableTagContexts(data)
            ? TagOwnershipAnalyzer.Analyze(data.FilteredSchemas)
            : EmptyTagReachability;
        if (settings.SplitByTags && modelOwners.Count != 0)
        {
            var contextNamesByTag = BuildContextNamesByTag(data);
            data = data with
            {
                Classes = RetargetSerializerContext(data.Classes, modelOwners, contextNamesByTag),
                Enums = RetargetSerializerContext(data.Enums, modelOwners, contextNamesByTag),
                AnyOfs = RetargetSerializerContext(data.AnyOfs, modelOwners, contextNamesByTag),
            };
        }
        if (serializerPlan is not null)
        {
            data = data with
            {
                Classes = data.Classes.Select(model => model with
                    { Settings = model.Settings with
                        { JsonSerializerContext = serializerPlan.ModelContexts[model.GlobalClassName], UseCachedJsonMetadata = true } })
                    .ToImmutableArray().AsEquatableArray(),
                Enums = data.Enums.Select(model => model with
                    { Settings = model.Settings with
                        { JsonSerializerContext = serializerPlan.ModelContexts[model.GlobalClassName], UseCachedJsonMetadata = true } })
                    .ToImmutableArray().AsEquatableArray(),
                AnyOfs = data.AnyOfs.Select(union => union.IsNamed
                        ? union with { Settings = union.Settings with
                            { JsonSerializerContext = serializerPlan.ModelContexts[$"global::{union.Namespace}.{union.Name}"],
                                UseCachedJsonMetadata = true } }
                        : union with { Settings = union.Settings with { UseCachedJsonMetadata = true } })
                    .ToImmutableArray().AsEquatableArray(),
                Methods = data.Methods.Select(method => method with
                    {
                        JsonSerializerContextOverride = serializerPlan.OperationContexts.TryGetValue(method.Id, out var contexts) &&
                            contexts.Length != 0
                            ? GetOperationContextName(data.Converters.Settings, method.Id, contexts)
                            : method.JsonSerializerContextOverride,
                    })
                    .ToImmutableArray().AsEquatableArray(),
            };
        }
        string? WebSocketContext(TypeData type) =>
            serializerPlan is not null && serializerPlan.ModelContexts.TryGetValue(type.CSharpTypeWithoutNullability, out var name)
                ? name : null;
        var webSocketMessageModels = data.Classes
            .Where(x => data.WebSocketOperations.Any(y => string.Equals(
                y.MessageType.CSharpTypeWithoutNullability,
                x.GlobalClassName,
                StringComparison.Ordinal)))
            .ToDictionary(x => x.GlobalClassName, x => x, StringComparer.Ordinal);

        var files = new List<FileWithName>(
            settings.GenerateModels
                ? data.Enums.Length * 3 + data.Classes.Length * 4 + data.Methods.Length * 2 + 32
                : data.WebSocketClients.Length * 2 + data.WebSocketOperations.Length);
        var phases = collectDiagnostics
            ? new List<CSharpRenderPhase>(12)
            : null;

        void AddPhase(string name, Func<IEnumerable<FileWithName>> generate)
        {
            var allocationStart = collectDiagnostics
                ? GetRenderAllocatedBytes()
                : 0;
            var stopwatch = collectDiagnostics
                ? System.Diagnostics.Stopwatch.StartNew()
                : null;
            var fileCount = 0;
            long characterCount = 0;
            foreach (var file in generate())
            {
                if (file.IsEmpty)
                {
                    continue;
                }

                files.Add(file);
                fileCount++;
                characterCount += file.Text.Length;
            }

            if (phases is null || stopwatch is null)
            {
                return;
            }

            stopwatch.Stop();
            phases.Add(new CSharpRenderPhase(
                name,
                stopwatch.Elapsed,
                GetRenderAllocatedBytes() - allocationStart,
                fileCount,
                characterCount));
        }

        FileWithName[] MeasurePhase(string name, Func<FileWithName[]> generate)
        {
            var allocationStart = collectDiagnostics
                ? GetRenderAllocatedBytes()
                : 0;
            var stopwatch = collectDiagnostics
                ? System.Diagnostics.Stopwatch.StartNew()
                : null;
            var phaseFiles = generate();

            if (phases is null || stopwatch is null)
            {
                return phaseFiles;
            }

            stopwatch.Stop();
            var fileCount = 0;
            long characterCount = 0;
            for (var index = 0; index < phaseFiles.Length; index++)
            {
                if (phaseFiles[index].IsEmpty)
                {
                    continue;
                }

                fileCount++;
                characterCount += phaseFiles[index].Text.Length;
            }

            phases.Add(new CSharpRenderPhase(
                name,
                stopwatch.Elapsed,
                GetRenderAllocatedBytes() - allocationStart,
                fileCount,
                characterCount));
            return phaseFiles;
        }

        if (settings.GenerateCli)
        {
            AddPhase("cli", () => data.Methods
                .SelectMany(x => new[]
                {
                    Sources.Command(x, cancellationToken),
                })
                .Concat(data.Methods
                    .GroupBy(x => x.Tag)
                    .SelectMany(x => new[]
                    {
                        Sources.GroupCommand(x.Key, x.ToImmutableArray(), cancellationToken),
                }))
                .Concat([Sources.MainCommand(data.Tags, cancellationToken)])
                .Concat([Sources.AddCommands(data.Methods, data.Tags, cancellationToken)]));
        }
        else if (settings.GenerateModels)
        {
            var enumFiles = MeasurePhase(
                "enums",
                () => GenerateEnumFiles(data.Enums, cancellationToken));
            for (var index = 0; index < enumFiles.Length; index++)
            {
                AddIfNotEmpty(enumFiles[index]);
            }
            var modelTypeFiles = MeasurePhase(
                "model_types",
                () => GenerateClassTypeFiles(data.Classes, webSocketMessageModels, cancellationToken));
            var modelJsonFiles = MeasurePhase(
                "model_json",
                () => GenerateClassJsonFiles(data.Classes, cancellationToken));
            var modelValidationFiles = MeasurePhase(
                "model_validation",
                () => GenerateClassValidationFiles(data.Classes, cancellationToken));
            for (var index = 0; index < data.Classes.Length; index++)
            {
                AddIfNotEmpty(modelTypeFiles[index * 2]);
                AddIfNotEmpty(modelTypeFiles[(index * 2) + 1]);
                AddIfNotEmpty(modelJsonFiles[index]);
                AddIfNotEmpty(modelValidationFiles[index]);
            }

            var methodImplementationFiles = MeasurePhase(
                "method_implementations",
                () => GenerateMethodImplementationFiles(data.Methods, cancellationToken));
            var methodInterfaceFiles = MeasurePhase(
                "method_interfaces",
                () => GenerateMethodInterfaceFiles(data.Methods, cancellationToken));
            for (var index = 0; index < data.Methods.Length; index++)
            {
                AddIfNotEmpty(methodImplementationFiles[index]);
                AddIfNotEmpty(methodInterfaceFiles[index]);
            }
            var clients = settings.SplitByTags && modelOwners.Count != 0
                ? ApplyPackageSerializerContexts(data, modelOwners)
                : partitionedMonolithicContext
                    ? ApplyMonolithicPartitionSerializerContexts(data, modelOwners)
                : tagReachability.Count != 0
                    ? ApplyTagSerializerContexts(data, tagReachability)
                    : data.Clients;
            AddPhase("clients_auth", () => clients
                        .SelectMany(x => new[]
                        {
                            Sources.Client(x, cancellationToken),
                            Sources.ClientInterface(x, cancellationToken),
                        })
                    .Concat(data.Authorizations
                        .SelectMany(x => new[]
                        {
                            Sources.Authorization(x, cancellationToken),
                            Sources.AuthorizationInterface(x, cancellationToken),
                        }))
                    .Concat(clients
                        .Where(static x => x.Id != "MainConstructor")
                        .SelectMany(x => new[]
                        {
                            Sources.ClientAuthorization(x, data.Authorizations, cancellationToken),
                            Sources.ClientAuthorizationInterface(x, data.Authorizations, cancellationToken),
                            Sources.ClientAuthorizationConstructor(x, data.Authorizations, cancellationToken),
                        }))
                    .Concat([Sources.MainAuthorizationConstructor(data.Authorizations, cancellationToken)])
                    .Concat([Sources.OAuth2SupportTypes(data.Authorizations, cancellationToken)]));
            AddPhase("unions", () => data.AnyOfs
                        .SelectMany(x => new[]
                        {
                            Sources.AnyOf(x, cancellationToken),
                            Sources.AnyOfJsonExtensions(x, cancellationToken),
                            Sources.AnyOfJsonConverter(x, cancellationToken),
                            Sources.AnyOfValidation(x, cancellationToken),
                        }));
            var serializerContextGenerationState = new Sources.JsonSerializerContextGenerationState();
            var serializerContextFiles = MeasurePhase(
                "serializer_context",
                () => serializerPlan is not null
                    ? CreatePlannedJsonSerializerContexts(data, serializerPlan, cancellationToken)
                    : settings.SplitByTags && modelOwners.Count != 0
                    ? CreatePackageJsonSerializerContexts(data, modelOwners, cancellationToken)
                    : partitionedMonolithicContext
                        ? CreateMonolithicPartitionJsonSerializerContexts(data, modelOwners, cancellationToken)
                    : [
                        Sources.JsonSerializerContext(
                            data.Converters,
                            data.Types,
                            serializerContextGenerationState,
                            fallbackContextNames: null,
                            models: data.Classes.Where(static model => model.IsDeprecated).ToArray(),
                            cancellationToken: cancellationToken),
                        .. CreateTreeShakeableTagJsonSerializerContexts(
                            data,
                            tagReachability,
                            cancellationToken),
                    ]);
            var serializerContextTypesFile = MeasurePhase(
                "serializer_context_types",
                () => [Sources.JsonSerializerContextTypes(
                    data.Converters,
                    settings.SplitByTags && modelOwners.Count != 0
                        ? GetCoreTypes(data, modelOwners)
                        : data.Types,
                    serializerContextGenerationState,
                    cancellationToken)]);
            foreach (var file in serializerContextFiles)
            {
                AddIfNotEmpty(file);
            }
            AddIfNotEmpty(serializerContextTypesFile[0]);
            AddPhase("support", () => new[] { Sources.Polyfills(settings, cancellationToken) }
                    .Concat([Sources.Exceptions(settings, cancellationToken)])
                    .Concat([Sources.PathBuilder(settings, cancellationToken)])
                    .Concat(data.Clients.Any(static x => x.UsesServerSelectionSupport) ||
                            data.Methods.Any(static x => x.ClientUsesServerSelectionSupport)
                        ? [Sources.ServerSelectionSupport(settings, cancellationToken)]
                        : [])
                    .Concat([Sources.OptionsSupport(
                        settings,
                        includePollingSupport: data.Methods.Any(static x =>
                            !x.PollingOperations.IsEmpty || x.HasLocationWaitCompanion),
                        cancellationToken: cancellationToken)])
                    .Concat(settings.GenerateDependencyInjection
                        ? data.Clients
                            .Where(static x => x.Id == "MainConstructor")
                            .Take(1)
                            .Select(x => Sources.DependencyInjection(
                                x,
                                includeConfigurationBinding: settings.GenerateConfigurationBinding,
                                cancellationToken: cancellationToken))
                        : [])
                    .Concat(settings.GenerateHttpResilienceExtensions
                        ? [Sources.HttpResilienceExtensions(settings, cancellationToken)]
                        : [])
                    .Concat([Sources.WebhookVerifier(settings, cancellationToken)])
                    .Concat([Sources.DynamicMultipartHelpers(settings, cancellationToken)])
                    .Concat([Sources.MultipartUploadHelpers(settings, cancellationToken)])
                    .Concat([Sources.PolymorphicArrayHelpers(settings, cancellationToken)])
                    .Concat(Sources.PolymorphicArrayClasses(settings, data.Schemas, cancellationToken))
                    .Concat([Sources.PromptTemplateHelpers(settings, cancellationToken)])
                    .Concat([Sources.ObservabilityLifecycleHelpers(settings, cancellationToken)])
                    .Concat([Sources.PredictionWorkflowHelpers(settings, cancellationToken)])
                    .Concat([Sources.EvaluationWorkflowHelpers(settings, cancellationToken)])
                    .Concat([Sources.CloudSigningHelpers(settings, cancellationToken)])
                    .Concat(!data.Authorizations.IsEmpty
                        ? [Sources.SecuritySupport(settings, cancellationToken)]
                        : [])
                    .Concat(data.Methods.Any(static x => x.GenerateResponseWrapper && !x.EnumerableStream) ||
                            settings.GeneratePageableHelpers
                        ? [Sources.HttpResponse(settings, settings.Namespace, cancellationToken)]
                        : [])
                    .Concat(data.Methods.Any(static x => Sources.ShouldGenerateResponseStreamSupport(x))
                        ? [Sources.ResponseStream(data.Converters.Settings, cancellationToken)]
                        : [])
                    .Concat(data.Methods.Any(static x => Sources.ShouldGenerateBufferSupport(x))
                        ? [Sources.BufferSupport(data.Converters.Settings, cancellationToken)]
                        : [])
                    .Concat(data.Methods.Any(static x => x.StreamFormat == AutoSDK.Models.StreamFormat.AwsEventStream)
                        ? [Sources.AwsEventStreamSupport(settings, cancellationToken)]
                        : [])
                    .Concat(settings.GeneratePageableHelpers
                        ? [Sources.PageableHelpers(settings, cancellationToken)]
                        : [])
                    .Concat([Sources.UnixTimestampJsonConverter(settings, cancellationToken)]));
            AddPhase("websockets", () => data.WebSocketClients
                        .SelectMany(x => new[]
                        {
                            Sources.WebSocketClient(x, cancellationToken),
                            Sources.WebSocketReceiveMethod(x, WebSocketContext(x.BaseReceiveEventType), cancellationToken),
                        })
                    .Concat(data.WebSocketClients
                        .Where(x => x.QueryParameters.Length > 0 &&
                                    x.Settings.Namespace != settings.Namespace)
                        .Select(x => x.Settings)
                        .Distinct()
                        .Select(x => Sources.PathBuilder(x, cancellationToken)))
                    .Concat(data.WebSocketOperations
                        .Where(x => x.Direction == AutoSDK.Models.WebSocketDirection.Send)
                        .Select(x => Sources.WebSocketSendMethod(
                            x,
                            webSocketMessageModels.TryGetValue(x.MessageType.CSharpTypeWithoutNullability, out var model)
                                ? model
                                : default,
                            WebSocketContext(x.MessageType), cancellationToken))));
        }
        else
        {
            AddPhase("websockets", () => data.WebSocketClients
                .SelectMany(x => new[]
                {
                    Sources.WebSocketClient(x, cancellationToken),
                    Sources.WebSocketReceiveMethod(x, WebSocketContext(x.BaseReceiveEventType), cancellationToken),
                })
                .Concat(data.WebSocketOperations
                    .Where(x => x.Direction == AutoSDK.Models.WebSocketDirection.Send)
                    .Select(x => Sources.WebSocketSendMethod(
                        x,
                        webSocketMessageModels.TryGetValue(x.MessageType.CSharpTypeWithoutNullability, out var model)
                            ? model
                            : default,
                        WebSocketContext(x.MessageType), cancellationToken))));
        }

        if (serializerPlan is not null)
        {
            AddPhase("websocket-scoped-parsers", () => data.WebSocketOperations
                .Where(static operation => operation.Direction == WebSocketDirection.Receive &&
                    !operation.MessageType.IsBinary &&
                    !string.Equals(operation.ContentType, "text/plain", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(operation.ContentType, "application/octet-stream", StringComparison.OrdinalIgnoreCase))
                .Where(operation => WebSocketContext(operation.MessageType) is not null)
                .GroupBy(static operation => (operation.Settings.Namespace, operation.ClassName, Name: operation.MessageName.ToPropertyName()))
                .SelectMany(group =>
                {
                    var messages = group.GroupBy(static operation => operation.MessageType.CSharpTypeWithoutNullability,
                            StringComparer.Ordinal).Select(static variants => variants.First()).ToArray();
                    return messages.Select(operation => Sources.WebSocketDeserializeMethod(operation,
                        WebSocketContext(operation.MessageType)!, messages.Length == 1 ? null :
                            SerializerContextPlan.GetContextName(operation.Settings, "Message",
                                operation.MessageType.CSharpTypeWithoutNullability).Split('_').Last()));
                }));
        }
        return new CSharpRenderResult(
            files.ToArray(),
            phases?.ToArray() ?? []);

        void AddIfNotEmpty(FileWithName file)
        {
            if (!file.IsEmpty)
            {
                files.Add(file);
            }
        }
    }

    private static FileWithName[] GenerateMethodImplementationFiles(
        EquatableArray<EndPoint> methods,
        CancellationToken cancellationToken)
    {
        var files = new FileWithName[methods.Length];
        var parallelOptions = new ParallelOptions
        {
            CancellationToken = cancellationToken,
            MaxDegreeOfParallelism = Math.Min(Environment.ProcessorCount, MaxRenderParallelism),
        };

        Parallel.For(0, methods.Length, parallelOptions, index =>
        {
            var method = methods[index];
            files[index] = Sources.Method(method, cancellationToken);
        });

        return files;
    }

    private static FileWithName[] GenerateEnumFiles(
        EquatableArray<ModelData> enums,
        CancellationToken cancellationToken)
    {
        var files = new FileWithName[enums.Length * 3];
        var parallelOptions = CreateRenderParallelOptions(cancellationToken);

        Parallel.For(0, enums.Length, parallelOptions, index =>
        {
            var model = enums[index];
            files[index * 3] = Sources.Enum(model, cancellationToken);
            files[(index * 3) + 1] = Sources.EnumJsonConverter(model, cancellationToken);
            files[(index * 3) + 2] = Sources.EnumNullableJsonConverter(model, cancellationToken);
        });

        return files;
    }

    private static FileWithName[] GenerateMethodInterfaceFiles(
        EquatableArray<EndPoint> methods,
        CancellationToken cancellationToken)
    {
        var files = new FileWithName[methods.Length];
        var parallelOptions = CreateRenderParallelOptions(cancellationToken);

        Parallel.For(0, methods.Length, parallelOptions, index =>
        {
            files[index] = Sources.MethodInterface(methods[index], cancellationToken);
        });

        return files;
    }

    /// <summary>
    /// Maps an owning tag name to the serializer context class its package emits.
    /// </summary>
    private static Dictionary<string, string> BuildContextNamesByTag(Models.Data data)
    {
        var settings = data.Converters.Settings;
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var tag in data.Tags)
        {
            if (tag.Name is not null)
            {
                result[tag.Name] = GetPackageContextName(settings, tag.SafeName);
            }
        }

        return result;
    }

    /// <summary>
    /// Points each model's generated JSON helpers at the context of the package it ships in.
    /// </summary>
    /// <remarks>
    /// <c>ToJson()</c> and <c>FromJson(string)</c> take no context and fall back to the configured
    /// one, which is Core's. A model that moved into a tag package is not registered there, so the
    /// fallback throws at runtime for exactly the models the split moved.
    /// </remarks>
    private static EquatableArray<ModelData> RetargetSerializerContext(
        EquatableArray<ModelData> models,
        IReadOnlyDictionary<string, string> modelOwners,
        IReadOnlyDictionary<string, string> contextNamesByTag)
    {
        return models
            .Select(model => ResolveContextName(model.GlobalClassName, modelOwners, contextNamesByTag) is { } contextName
                ? model with { Settings = model.Settings with { JsonSerializerContext = contextName } }
                : model)
            .ToImmutableArray()
            .AsEquatableArray();
    }

    private static EquatableArray<AnyOfData> RetargetSerializerContext(
        EquatableArray<AnyOfData> anyOfs,
        IReadOnlyDictionary<string, string> modelOwners,
        IReadOnlyDictionary<string, string> contextNamesByTag)
    {
        return anyOfs
            .Select(anyOf => anyOf.IsNamed &&
                    ResolveContextName($"global::{anyOf.Namespace}.{anyOf.Name}", modelOwners, contextNamesByTag) is { } contextName
                ? anyOf with { Settings = anyOf.Settings with { JsonSerializerContext = contextName } }
                : anyOf)
            .ToImmutableArray()
            .AsEquatableArray();
    }

    private static string? ResolveContextName(
        string globalClassName,
        IReadOnlyDictionary<string, string> modelOwners,
        IReadOnlyDictionary<string, string> contextNamesByTag)
    {
        return modelOwners.TryGetValue(globalClassName, out var tagName) &&
               contextNamesByTag.TryGetValue(tagName, out var contextName)
            ? contextName
            : null;
    }

    private static readonly IReadOnlyDictionary<string, string> EmptyOwners =
        new Dictionary<string, string>(StringComparer.Ordinal);

    private static readonly IReadOnlyDictionary<string, ImmutableArray<string>> EmptyTagReachability =
        new Dictionary<string, ImmutableArray<string>>(StringComparer.Ordinal);

    private static string GetOperationContextName(Settings settings, string operationId, string[] contexts)
    {
        if (contexts.Length == 1)
        {
            return contexts[0];
        }
        return SerializerContextPlan.GetContextName(settings, "Operation", operationId);
    }

    private static FileWithName[] CreatePlannedJsonSerializerContexts(
        Models.Data data, SerializerContextPlan plan, CancellationToken cancellationToken)
    {
        var files = new List<FileWithName>();
        var deprecated = data.Classes.Where(static model => model.IsDeprecated).ToArray();
        var sharedMetadata = data.Converters.Settings.UseSharedJsonMetadata
            ? Sources.CreateSharedJsonMetadataPlan(data with
            {
                Types = data.Types.Concat(plan.Groups.SelectMany(static group => group.Types))
                    .Select(SerializerContextPlan.NormalizeMetadataType)
                    .GroupBy(static type => (type.CSharpTypeWithNullability, type.IsValueType))
                    .Select(static group => group.First()).ToImmutableArray().AsEquatableArray(),
            })
            : null;
        if (sharedMetadata is not null)
        {
            files.Add(sharedMetadata.Manifest);
            files.Add(sharedMetadata.Runtime);
            files.Add(sharedMetadata.PackageBinding);
        }
        void AddContext(string name, EquatableArray<TypeData> types, ImmutableArray<string> converters,
            string[] fallbacks, bool includeFallbackConverters = true, string? fileName = null, bool internalContext = false)
        {
            var client = data.Converters with
            {
                FileNameWithoutExtension = fileName ?? name,
                Settings = data.Converters.Settings with { JsonSerializerContext = name },
                Converters = converters,
            };
            if (sharedMetadata is not null)
            {
                files.Add(Sources.SharedJsonMetadataContext(client, types, fallbacks, sharedMetadata, internalContext, deprecated));
                return;
            }
            files.Add(Sources.JsonSerializerContext(client, types, new Sources.JsonSerializerContextGenerationState(),
                fallbackContextNames: fallbacks.Select(static name => "global::" + name).ToArray(),
                models: deprecated, includeFallbackConverters: includeFallbackConverters,
                cancellationToken: cancellationToken, internalContext: internalContext, sharedMetadata: sharedMetadata));
        }
        foreach (var group in plan.Groups)
        {
            AddContext(group.Name, group.Types, group.Converters, group.Dependencies.ToArray(), internalContext: true);
        }
        foreach (var operation in plan.OperationContexts.Where(static pair => pair.Value.Length > 1))
        {
            AddContext(GetOperationContextName(data.Converters.Settings, operation.Key, operation.Value),
                default, [], operation.Value, internalContext: true);
        }
        foreach (var tag in data.Tags.Where(static tag => tag.Name is not null))
        {
            var contexts = data.Methods.Where(method => string.Equals(method.Tag.Name, tag.Name, StringComparison.Ordinal))
                .Where(method => plan.OperationContexts.ContainsKey(method.Id))
                .SelectMany(method => plan.OperationContexts[method.Id])
                .Distinct(StringComparer.Ordinal).ToArray();
            AddContext(GetPackageContextName(data.Converters.Settings, tag.SafeName), default, [], contexts,
                fileName: data.Converters.Settings.Namespace + "." + tag.SafeName);
        }
        AddContext(data.Converters.Settings.JsonSerializerContext, default,
            sharedMetadata is null ? data.Converters.Converters : [], plan.Groups.Select(static group => group.Name).ToArray(),
            includeFallbackConverters: false, fileName: data.Converters.FileNameWithoutExtension);
        if (sharedMetadata is not null)
        {
            var legacyOwners = ResolveLargeMonolithicContextOwners(data);
            if (legacyOwners.Count != 0)
            {
                var names = new HashSet<string>(files.Select(static file => file.Name), StringComparer.Ordinal);
                foreach (var compatibility in CreateMonolithicPartitionJsonSerializerContexts(
                             data, legacyOwners, cancellationToken, plan, sharedMetadata))
                    if (names.Add(compatibility.Name)) files.Add(compatibility);
            }
        }
        return files.ToArray();
    }

    private const int MaximumTagContextReachabilityPercentage = 35;
    private const int AggregateContextFallbackTagThreshold = 32;
    private const int AggregateContextFallbackTypeThreshold = 1000;
    private const int MonolithicContextPartitionTypeThreshold = 2000;
    private const int MonolithicContextPartitionTagThreshold = 16;

    private static IReadOnlyDictionary<string, string> ResolveLargeMonolithicContextOwners(Models.Data data)
    {
        var settings = data.Converters.Settings;
        if (!settings.FromCli ||
            !settings.GroupByTags ||
            !settings.ShouldGenerateJsonSerializerContextTypes() ||
            data.Types.Length < MonolithicContextPartitionTypeThreshold ||
            data.Tags.Length < MonolithicContextPartitionTagThreshold)
        {
            return EmptyOwners;
        }

        var owners = ModelOwnershipResolver.Resolve(data);
        return owners.Count != 0 && GetCoreTypes(data, owners).Length * 2 < data.Types.Length
            ? owners
            : EmptyOwners;
    }

    private static bool ShouldGenerateTreeShakeableTagContexts(Models.Data data)
    {
        var settings = data.Converters.Settings;
        return !settings.SplitByTags &&
               settings.GroupByTags &&
               settings.FromCli &&
               settings.ShouldGenerateJsonSerializerContextTypes() &&
               data.Tags.Length > 1;
    }

    /// <summary>
    /// Emits one self-contained serializer context per tag client. Unlike the aggregate root
    /// context, these contexts deliberately do not register JsonSerializerContextTypes: that
    /// carrier names every generated model and would make one leaf client root the whole SDK.
    /// </summary>
    private static FileWithName[] CreateTreeShakeableTagJsonSerializerContexts(
        Models.Data data,
        IReadOnlyDictionary<string, ImmutableArray<string>> tagReachability,
        CancellationToken cancellationToken)
    {
        if (tagReachability.Count == 0)
        {
            return [];
        }

        // Compatibility profile for SDKs not yet migrated to the build-only metadata package.
        // The shared-metadata path bypasses this method and emits no aggregate fallback.
        // Keep legacy compilation costs stable during the coordinated rollout (#429).
        var reuseAggregateContext = data.Tags.Length >= AggregateContextFallbackTagThreshold &&
                                    data.Types.Length >= AggregateContextFallbackTypeThreshold;
        var aggregateContextName = data.Converters.Settings.JsonSerializerContext.StartsWith("global::", StringComparison.Ordinal)
            ? data.Converters.Settings.JsonSerializerContext
            : $"global::{data.Converters.Settings.JsonSerializerContext}";
        var files = new List<FileWithName>(data.Tags.Length);
        foreach (var tag in data.Tags.OrderBy(static x => x.SafeName, StringComparer.Ordinal))
        {
            if (tag.Name is null || !ShouldGenerateTagSerializerContext(data, tag.Name, tagReachability))
            {
                continue;
            }

            var tagTypes = reuseAggregateContext
                ? ImmutableArray<TypeData>.Empty.AsEquatableArray()
                : data.Types
                    .Where(type => IsReachableFromTag(type.CSharpTypeWithoutNullability, tag.Name, tagReachability))
                    .ToImmutableArray()
                    .AsEquatableArray();
            var contextName = GetPackageContextName(data.Converters.Settings, tag.SafeName);
            files.Add(Sources.JsonSerializerContext(
                CreatePackageContextClient(
                    data.Converters,
                    tag.SafeName,
                    contextName,
                    reuseAggregateContext
                        ? ImmutableArray<string>.Empty
                        : GetReachableConverters(data, tag.Name, tagReachability)),
                tagTypes,
                new Sources.JsonSerializerContextGenerationState(),
                // An empty chain keeps small tag contexts independent; the large-SDK chain
                // delegates to the aggregate resolver without duplicating its registrations.
                fallbackContextNames: reuseAggregateContext ? [aggregateContextName] : [],
                models: data.Classes.Where(static model => model.IsDeprecated).ToArray(),
                cancellationToken: cancellationToken));
        }

        return files.ToArray();
    }

    private static bool ShouldGenerateTagSerializerContext(
        Models.Data data,
        string tagName,
        IReadOnlyDictionary<string, ImmutableArray<string>> tagReachability)
    {
        if (data.Types.Length == 0)
        {
            return false;
        }

        var reachableTypeCount = data.Types.Count(
            type => IsReachableFromTag(type.CSharpTypeWithoutNullability, tagName, tagReachability));
        return reachableTypeCount != 0 &&
               (long)reachableTypeCount * 100 <
               (long)data.Types.Length * MaximumTagContextReachabilityPercentage;
    }

    private static ImmutableArray<string> GetReachableConverters(
        Models.Data data,
        string tagName,
        IReadOnlyDictionary<string, ImmutableArray<string>> tagReachability)
    {
        var converterTargets = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var value in data.Enums.Where(static x => x.Style == ModelStyle.Enumeration))
        {
            converterTargets[$"global::{value.Namespace}.JsonConverters.{value.ClassName}JsonConverter"] =
                value.GlobalClassName;
            converterTargets[$"global::{value.Namespace}.JsonConverters.{value.ClassName}NullableJsonConverter"] =
                value.GlobalClassName;
        }

        foreach (var value in data.AnyOfs.Where(static x => x.IsNamed && x.Settings.UsesSystemTextJson()))
        {
            converterTargets[$"global::{value.Namespace}.JsonConverters.{value.Name}JsonConverter"] =
                $"global::{value.Namespace}.{value.Name}";
        }

        var generatedTypes = new HashSet<string>(
            data.Classes.Select(static x => x.GlobalClassName)
                .Concat(data.Enums.Select(static x => x.GlobalClassName))
                .Concat(data.AnyOfs
                    .Where(static x => x.IsNamed)
                    .Select(static x => $"global::{x.Namespace}.{x.Name}")),
            StringComparer.Ordinal);

        return data.Converters.Converters
            .Where(converter =>
            {
                if (converterTargets.TryGetValue(converter, out var target))
                {
                    return IsReachableFromTag(target, tagName, tagReachability);
                }

                var referencedModels = ModelOwnershipResolver.GetGlobalTypeNames(converter)
                    .Where(generatedTypes.Contains)
                    .ToArray();
                return referencedModels.Length == 0 || referencedModels.All(
                    model => IsReachableFromTag(model, tagName, tagReachability));
            })
            .ToImmutableArray();
    }

    private static bool IsReachableFromTag(
        string typeName,
        string tagName,
        IReadOnlyDictionary<string, ImmutableArray<string>> tagReachability)
    {
        return tagReachability.TryGetValue(typeName, out var tags) &&
               tags.Contains(tagName, StringComparer.Ordinal);
    }

    /// <summary>
    /// The types that stay in the Core package: everything no single tag exclusively owns.
    /// </summary>
    private static EquatableArray<TypeData> GetCoreTypes(
        Models.Data data,
        IReadOnlyDictionary<string, string> modelOwners)
    {
        return data.Types
            .Where(x => ModelOwnershipResolver.ResolveTypeOwner(x.CSharpTypeWithoutNullability, modelOwners) is null)
            .ToImmutableArray()
            .AsEquatableArray();
    }

    /// <summary>
    /// Uses the package ownership graph to partition a large single-assembly context without
    /// changing the public context or the model/client defaults. The public context delegates to
    /// the partitions, so every generated type remains available through the original API.
    /// </summary>
    internal static FileWithName[] CreateMonolithicPartitionJsonSerializerContexts(
        Models.Data data,
        IReadOnlyDictionary<string, string> modelOwners,
        CancellationToken cancellationToken,
        SerializerContextPlan? serializerPlan = null,
        Sources.SharedJsonMetadataPlan? sharedMetadata = null)
    {
        var settings = data.Converters.Settings;
        var deprecatedModels = data.Classes.Where(static model => model.IsDeprecated).ToArray();

        FileWithName EmitContext(Client client, EquatableArray<TypeData> types,
            IReadOnlyList<string> fallbacks, bool includeFallbackConverters = true)
        {
            if (sharedMetadata is null)
                return Sources.JsonSerializerContext(client, types, new Sources.JsonSerializerContextGenerationState(),
                    fallbackContextNames: fallbacks, models: deprecatedModels,
                    includeFallbackConverters: includeFallbackConverters, cancellationToken: cancellationToken);

            var componentPlan = serializerPlan ?? throw new InvalidOperationException("Shared compatibility contexts require a serializer plan.");
            var dependencies = types.Select(type => componentPlan.ModelContexts[
                    SerializerContextPlan.NormalizeMetadataType(type).CSharpTypeWithoutNullability])
                .Concat(fallbacks.Select(static name => name.StartsWith("global::", StringComparison.Ordinal) ? name.Substring(8) : name))
                .Distinct(StringComparer.Ordinal).ToArray();
            // Public compatibility identities reuse the existing component scopes and factories.
            return Sources.SharedJsonMetadataContext(client, default, dependencies, sharedMetadata,
                internalContext: false, models: deprecatedModels);
        }

        var convertersByTag = ModelOwnershipResolver.ResolveConverters(data, modelOwners);
        var ownedConverters = new HashSet<string>(
            convertersByTag.Values.SelectMany(static converters => converters),
            StringComparer.Ordinal);
        var coreConverters = data.Converters.Converters
            .Where(converter => !ownedConverters.Contains(converter))
            .ToImmutableArray();
        var coreSafeName = "PartitionCore";
        while (data.Tags.Any(tag => string.Equals(tag.SafeName, coreSafeName, StringComparison.Ordinal)))
        {
            coreSafeName += "_";
        }
        var coreContextName = GetPackageContextName(settings, coreSafeName);
        var coreClient = CreatePackageContextClient(
            data.Converters,
            coreSafeName,
            coreContextName,
            coreConverters);
        var files = new List<FileWithName>(data.Tags.Length + 2)
        {
            EmitContext(coreClient, GetCoreTypes(data, modelOwners), []),
        };

        var collidingTypes = new HashSet<string>(
            Sources.GetCollidingTypeInfoNameTypes(data.Converters, data.Types),
            StringComparer.Ordinal);
        var sharedCollidingTypes = data.Types
            .Where(type => collidingTypes.Contains(type.CSharpTypeWithoutNullability) &&
                           ModelOwnershipResolver.ResolveTypeOwner(
                               type.CSharpTypeWithoutNullability,
                               modelOwners) is null)
            .ToImmutableArray();
        var contextNames = new List<string>(data.Tags.Length + 1) { $"global::{coreContextName}" };
        var partitionTags = data.Tags
            .Where(static tag => tag.Name is not null)
            .Select(static tag => (Name: tag.Name!, tag.SafeName))
            .ToList();
        var activeTagNames = new HashSet<string>(partitionTags.Select(static tag => tag.Name), StringComparer.Ordinal);
        var reservedSafeNames = new HashSet<string>(partitionTags.Select(static tag => tag.SafeName), StringComparer.Ordinal)
        {
            coreSafeName,
        };
        var orphanIndex = 0;
        foreach (var ownerTag in modelOwners.Values.Distinct(StringComparer.Ordinal).OrderBy(static name => name, StringComparer.Ordinal))
        {
            if (activeTagNames.Contains(ownerTag))
            {
                continue;
            }

            // SDK group names can rename an operation's public tag. The ownership graph still
            // uses the original tag, so retain a private partition for its models.
            string safeName;
            do
            {
                safeName = $"PartitionOrphan{orphanIndex++}";
            }
            while (!reservedSafeNames.Add(safeName));
            partitionTags.Add((ownerTag, safeName));
        }

        foreach (var tag in partitionTags.OrderBy(static tag => tag.SafeName, StringComparer.Ordinal))
        {
            var tagTypes = data.Types
                .Where(type => string.Equals(
                    ModelOwnershipResolver.ResolveTypeOwner(type.CSharpTypeWithoutNullability, modelOwners),
                    tag.Name,
                    StringComparison.Ordinal))
                .ToImmutableArray();
            if (tagTypes.Length == 0)
            {
                continue;
            }

            var contextName = GetPackageContextName(settings, tag.SafeName);
            files.Add(EmitContext(
                CreatePackageContextClient(
                    data.Converters,
                    tag.SafeName,
                    contextName,
                    convertersByTag.TryGetValue(tag.Name, out var converters)
                        ? converters
                        : ImmutableArray<string>.Empty),
                tagTypes.AddRange(sharedCollidingTypes).AsEquatableArray(),
                [$"global::{coreContextName}"]));
            contextNames.Add($"global::{contextName}");
        }

        files.Add(EmitContext(data.Converters, ImmutableArray<TypeData>.Empty.AsEquatableArray(),
            contextNames, includeFallbackConverters: false));
        return files.ToArray();
    }

    private static EquatableArray<Client> ApplyMonolithicPartitionSerializerContexts(
        Models.Data data,
        IReadOnlyDictionary<string, string> modelOwners)
    {
        var settings = data.Converters.Settings;
        var rootClassName = settings.ClassName.Replace(".", string.Empty);
        return ApplyPackageSerializerContexts(data, modelOwners)
            .Select(client => client.ClassName == rootClassName
                ? client with { Settings = client.Settings with { JsonSerializerContext = settings.JsonSerializerContext } }
                : client)
            .ToImmutableArray()
            .AsEquatableArray();
    }

    /// <summary>
    /// One serializer context per package: Core registers what it keeps, each tag registers what it
    /// took and chains onto Core, and the facade chains all of them so the root client can still
    /// hand one context down to every sub-client.
    /// </summary>
    private static FileWithName[] CreatePackageJsonSerializerContexts(
        Models.Data data,
        IReadOnlyDictionary<string, string> modelOwners,
        CancellationToken cancellationToken)
    {
        var settings = data.Converters.Settings;
        var convertersByTag = ModelOwnershipResolver.ResolveConverters(data, modelOwners);
        var ownedConverters = new HashSet<string>(
            convertersByTag.Values.SelectMany(static x => x),
            StringComparer.Ordinal);

        // Each package carries only the converters it owns and picks up the rest by calling down
        // the chain, which every generated context does before it builds its options. A chained
        // resolver builds its JsonTypeInfo against the *calling* context's options, so the
        // converters still have to arrive there -- but written once per package rather than copied
        // into all of them, which on a large family is most of the generated context.
        var coreConverters = data.Converters.Converters
            .Where(x => !ownedConverters.Contains(x))
            .ToImmutableArray();
        var coreClient = data.Converters with { Converters = coreConverters };
        var files = new List<FileWithName>
        {
            Sources.JsonSerializerContext(
                coreClient,
                GetCoreTypes(data, modelOwners),
                new Sources.JsonSerializerContextGenerationState(),
                // Empty rather than null: Core chains onto nothing, but still needs the shape that
                // publishes a resolver for the tag packages above it.
                fallbackContextNames: [],
                models: data.Classes.Where(static model => model.IsDeprecated).ToArray(),
                cancellationToken: cancellationToken),
        };

        // Types whose type-info name collides family-wide are added to every context that is not
        // Core's. A context registers only its own share and lets System.Text.Json discover the
        // rest implicitly, which is where the collision would otherwise surface as SYSLIB1031;
        // registering both halves lets the context name them apart. Only Core-owned ones, since
        // those are the only types every package in the family can see.
        var collidingTypes = new HashSet<string>(
            Sources.GetCollidingTypeInfoNameTypes(data.Converters, data.Types),
            StringComparer.Ordinal);
        var sharedCollidingTypes = data.Types
            .Where(x => collidingTypes.Contains(x.CSharpTypeWithoutNullability) &&
                        ModelOwnershipResolver.ResolveTypeOwner(x.CSharpTypeWithoutNullability, modelOwners) is null)
            .ToImmutableArray();

        var coreContext = $"global::{settings.JsonSerializerContext}";
        var chain = new List<string> { coreContext };
        foreach (var tag in data.Tags.OrderBy(static x => x.SafeName, StringComparer.Ordinal))
        {
            if (tag.Name is null)
            {
                continue;
            }

            var tagTypes = data.Types
                .Where(x => string.Equals(
                    ModelOwnershipResolver.ResolveTypeOwner(x.CSharpTypeWithoutNullability, modelOwners),
                    tag.Name,
                    StringComparison.Ordinal))
                .ToImmutableArray();
            if (tagTypes.Length == 0)
            {
                continue;
            }

            var contextName = GetPackageContextName(settings, tag.SafeName);
            files.Add(Sources.JsonSerializerContext(
                CreatePackageContextClient(
                    data.Converters,
                    tag.SafeName,
                    contextName,
                    convertersByTag.TryGetValue(tag.Name, out var converters)
                        ? converters
                        : ImmutableArray<string>.Empty),
                tagTypes.AddRange(sharedCollidingTypes).AsEquatableArray(),
                new Sources.JsonSerializerContextGenerationState(),
                // Core last: a tag's own registrations must win over the ones it left behind.
                fallbackContextNames: [coreContext],
                models: data.Classes.Where(static model => model.IsDeprecated).ToArray(),
                cancellationToken: cancellationToken));
            chain.Add($"global::{contextName}");
        }

        if (chain.Count > 1)
        {
            var rootClassName = settings.ClassName.Replace(".", string.Empty);
            files.Add(Sources.JsonSerializerContext(
                CreatePackageContextClient(
                    data.Converters,
                    rootClassName,
                    GetPackageContextName(settings, rootClassName),
                    // The facade owns no models, so it contributes nothing of its own and picks up
                    // every package's converters through the chain.
                    ImmutableArray<string>.Empty),
                sharedCollidingTypes.AsEquatableArray(),
                new Sources.JsonSerializerContextGenerationState(),
                fallbackContextNames: chain,
                models: data.Classes.Where(static model => model.IsDeprecated).ToArray(),
                cancellationToken: cancellationToken));
        }

        return files.ToArray();
    }

    /// <summary>
    /// The context class a tag, partition, or package owns. Custom root context names also
    /// scope their child contexts: System.Text.Json source hint names ignore namespaces.
    /// </summary>
    internal static string GetPackageContextName(Settings settings, string safeName)
    {
        var rootContext = settings.JsonSerializerContext;
        var rootClassName = rootContext.Substring(rootContext.LastIndexOf('.') + 1);
        if (rootClassName.StartsWith("global::", StringComparison.Ordinal))
        {
            rootClassName = rootClassName.Substring("global::".Length);
        }

        // Preserve existing public names for the default context. A custom context is the
        // caller's explicit identity for another API generation in the same assembly.
        var className = string.IsNullOrEmpty(rootClassName) || rootClassName == "SourceGenerationContext"
            ? $"{safeName}SourceGenerationContext"
            : $"{rootClassName}_{safeName}";
        return $"{settings.Namespace}.{className}";
    }

    /// <summary>
    /// A stand-in client that carries just what the context emitter reads: the file name, the
    /// context's own fully-qualified name, and the converters that package registers.
    /// </summary>
    private static Client CreatePackageContextClient(
        Client template,
        string safeName,
        string contextName,
        ImmutableArray<string> converters)
    {
        return template with
        {
            FileNameWithoutExtension = $"{template.Settings.Namespace}.{safeName}",
            Settings = template.Settings with { JsonSerializerContext = contextName },
            Converters = converters,
        };
    }

    /// <summary>
    /// Points each client at the context of the package it ships in.
    /// </summary>
    /// <remarks>
    /// A tag client that took models from Core must default to its own context or those models
    /// would not resolve; the root client takes the chained one, which it then hands down to every
    /// sub-client exactly as it does in single-project mode.
    /// </remarks>
    private static EquatableArray<Client> ApplyPackageSerializerContexts(
        Models.Data data,
        IReadOnlyDictionary<string, string> modelOwners)
    {
        var settings = data.Converters.Settings;
        var owningTags = new HashSet<string>(modelOwners.Values, StringComparer.Ordinal);
        var contextByClientClassName = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var tag in data.Tags)
        {
            if (tag.Name is not null && owningTags.Contains(tag.Name))
            {
                contextByClientClassName[CSharpClientNameGenerator.Generate(tag)] =
                    GetPackageContextName(settings, tag.SafeName);
            }
        }

        if (contextByClientClassName.Count == 0)
        {
            return data.Clients;
        }

        var rootClassName = settings.ClassName.Replace(".", string.Empty);
        contextByClientClassName[rootClassName] = GetPackageContextName(settings, rootClassName);

        return data.Clients
            .Select(client => contextByClientClassName.TryGetValue(client.ClassName, out var contextName)
                ? client with { Settings = client.Settings with { JsonSerializerContext = contextName } }
                : client)
            .ToImmutableArray()
            .AsEquatableArray();
    }

    /// <summary>
    /// Points directly constructed tag clients at their own reachable serializer graph while the
    /// root client keeps the aggregate context and continues to share it with child instances.
    /// </summary>
    private static EquatableArray<Client> ApplyTagSerializerContexts(
        Models.Data data,
        IReadOnlyDictionary<string, ImmutableArray<string>> tagReachability)
    {
        if (tagReachability.Count == 0)
        {
            return data.Clients;
        }

        var contextByClientClassName = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var tag in data.Tags)
        {
            if (tag.Name is null || !ShouldGenerateTagSerializerContext(data, tag.Name, tagReachability))
            {
                continue;
            }

            contextByClientClassName[CSharpClientNameGenerator.Generate(tag)] =
                GetPackageContextName(data.Converters.Settings, tag.SafeName);
        }

        return data.Clients
            .Select(client => contextByClientClassName.TryGetValue(client.ClassName, out var contextName)
                ? client with { Settings = client.Settings with { JsonSerializerContext = contextName } }
                : client)
            .ToImmutableArray()
            .AsEquatableArray();
    }

    private static FileWithName[] GenerateClassTypeFiles(
        EquatableArray<ModelData> classes,
        Dictionary<string, ModelData> webSocketMessageModels,
        CancellationToken cancellationToken)
    {
        var files = new FileWithName[classes.Length * 2];
        var parallelOptions = CreateRenderParallelOptions(cancellationToken);

        Parallel.For(0, classes.Length, parallelOptions, index =>
        {
            var model = classes[index];
            files[index * 2] = Sources.Class(model, cancellationToken);
            files[(index * 2) + 1] = webSocketMessageModels.ContainsKey(model.GlobalClassName)
                ? Sources.ClassWebSocketBinaryPayloadHelpers(model, cancellationToken)
                : FileWithName.Empty;
        });

        return files;
    }

    private static FileWithName[] GenerateClassJsonFiles(
        EquatableArray<ModelData> classes,
        CancellationToken cancellationToken)
    {
        var files = new FileWithName[classes.Length];
        var parallelOptions = CreateRenderParallelOptions(cancellationToken);

        Parallel.For(0, classes.Length, parallelOptions, index =>
        {
            files[index] = Sources.ClassJsonExtensions(classes[index], cancellationToken);
        });

        return files;
    }

    private static FileWithName[] GenerateClassValidationFiles(
        EquatableArray<ModelData> classes,
        CancellationToken cancellationToken)
    {
        var files = new FileWithName[classes.Length];
        var parallelOptions = CreateRenderParallelOptions(cancellationToken);

        Parallel.For(0, classes.Length, parallelOptions, index =>
        {
            files[index] = Sources.ClassValidation(classes[index], cancellationToken);
        });

        return files;
    }

    private static ParallelOptions CreateRenderParallelOptions(CancellationToken cancellationToken)
    {
        return new ParallelOptions
        {
            CancellationToken = cancellationToken,
            MaxDegreeOfParallelism = Math.Min(Environment.ProcessorCount, MaxRenderParallelism),
        };
    }

    private static long GetRenderAllocatedBytes()
    {
#if NET6_0_OR_GREATER
        return GC.GetTotalAllocatedBytes(precise: true);
#else
        return 0;
#endif
    }
}

public sealed class CSharpRenderPhase
{
    public CSharpRenderPhase(
        string name,
        TimeSpan elapsed,
        long allocatedBytes,
        int fileCount,
        long characterCount)
    {
        Name = name;
        Elapsed = elapsed;
        AllocatedBytes = allocatedBytes;
        FileCount = fileCount;
        CharacterCount = characterCount;
    }

    public string Name { get; }
    public TimeSpan Elapsed { get; }
    public long AllocatedBytes { get; }
    public int FileCount { get; }
    public long CharacterCount { get; }
}

public sealed class CSharpRenderResult
{
    public CSharpRenderResult(
        IReadOnlyList<FileWithName> files,
        IReadOnlyList<CSharpRenderPhase> phases)
    {
        Files = files;
        Phases = phases;
    }

    public IReadOnlyList<FileWithName> Files { get; }
    public IReadOnlyList<CSharpRenderPhase> Phases { get; }
}
