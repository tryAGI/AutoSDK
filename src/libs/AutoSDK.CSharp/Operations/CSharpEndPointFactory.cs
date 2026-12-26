using System.Collections.Immutable;
using System.Text.Json.Nodes;
using AutoSDK.Extensions;
using AutoSDK.Helpers;
using AutoSDK.Models;
using AutoSDK.Naming.Clients;
using AutoSDK.Naming.Parameters;
using AutoSDK.Naming.Properties;
using AutoSDK.Serialization.Form;
using AutoSDK.TypeMapping;
using Microsoft.OpenApi;

#pragma warning disable CA1308

namespace AutoSDK.Generation;

public static class CSharpEndPointFactory
{
    internal sealed class EndPointCreationCache
    {
        internal RequestRepresentationPlanner.BinarySchemaCache BinarySchemas { get; } = new();
        internal AuthorizationHelpers.RequirementSetCache AuthorizationRequirements { get; } = new();
    }

    private readonly struct RequestPropertySelection
    {
        public RequestPropertySelection(
            ImmutableArray<PropertyData> properties,
            TypeData requestInitializationType)
        {
            Properties = properties;
            RequestInitializationType = requestInitializationType;
        }

        public ImmutableArray<PropertyData> Properties { get; }
        public TypeData RequestInitializationType { get; }
    }

    public static EndPoint CreateEndPoint(
        OperationContext operation,
        string? preferredMimeType = null,
        string? methodNameSuffix = null,
        bool? forcedRequestStreamValue = null,
        EndPointResponse? successResponseOverride = null,
        StreamFormat? streamFormatOverride = null,
        string? streamTerminator = null,
        IReadOnlyCollection<AnyOfData>? anyOfDatas = null,
        string? preferredRequestMediaType = null)
    {
        return CreateEndPointWithCache(
            operation,
            new EndPointCreationCache(),
            preferredMimeType,
            methodNameSuffix,
            forcedRequestStreamValue,
            successResponseOverride,
            streamFormatOverride,
            streamTerminator,
            anyOfDatas,
            preferredRequestMediaType);
    }

    internal static EndPoint CreateEndPointWithCache(
        OperationContext operation,
        EndPointCreationCache cache,
        string? preferredMimeType = null,
        string? methodNameSuffix = null,
        bool? forcedRequestStreamValue = null,
        EndPointResponse? successResponseOverride = null,
        StreamFormat? streamFormatOverride = null,
        string? streamTerminator = null,
        IReadOnlyCollection<AnyOfData>? anyOfDatas = null,
        string? preferredRequestMediaType = null)
    {
        operation = operation ?? throw new ArgumentNullException(nameof(operation));

        var authorizationData = cache.AuthorizationRequirements.GetOrCreate(operation);
        var authorizationRequirements = authorizationData.RequirementSets;
        var authorizations = authorizationData.Authorizations;

        var requestRepresentation = RequestRepresentationPlanner.Select(
            operation,
            cache.BinarySchemas,
            preferredRequestMediaType);
        var requestMediaType = requestRepresentation.MediaType;
        var requestContext = requestRepresentation.SchemaContext;
        var requestItemContext = requestRepresentation.ItemSchemaContext;
        TypeData? requestType = requestContext?.TypeData;
        if (requestType == null &&
            requestItemContext?.TypeData is { CSharpTypeWithoutNullability.Length: > 0 } requestItemType &&
            (requestMediaType.IsSequentialJsonMimeType() || requestMediaType.IsServerSentEventsMimeType()))
        {
            requestType = CreateSequentialCollectionType(requestItemType, operation.Settings);
        }

        if (requestType == null &&
            MediaTypeCapabilities.GetRequestSupport(requestMediaType) == MediaTypeTransportSupport.Raw)
        {
            var rawText = MediaTypeCapabilities.Classify(requestMediaType) == MediaTypeKind.Text;
            requestType = (TypeData.Default with
            {
                CSharpTypeRaw = rawText ? "string" : "byte[]",
                IsBinary = !rawText,
                GeneratedNamespace = operation.Settings.Namespace,
            }).WithCSharpComputedValues();
        }

        if (requestType?.IsBase64 == true)
        {
            requestMediaType = "application/octet-stream";
        }

        var responses = (operation.Operation.Responses ?? new Dictionary<string, IOpenApiResponse>())
            .Select(x => CSharpEndPointResponseFactory.FromResponse(x, operation, preferredMimeType: preferredMimeType))
            .ToArray();

        var hasMultipleSuccessStatuses = operation.Operation.Responses?.Keys.Count(
            static key => key.StartsWith("2", StringComparison.OrdinalIgnoreCase)) > 1;
        var allSuccessResponses = !hasMultipleSuccessStatuses ? [] : (operation.Operation.Responses ?? new Dictionary<string, IOpenApiResponse>())
            .Where(static x => x.Key.StartsWith("2", StringComparison.OrdinalIgnoreCase))
            .SelectMany(x => x.Value.Content is { Count: > 0 }
                ? x.Value.Content.Keys.Select(mimeType => CSharpEndPointResponseFactory.FromResponse(x, operation, mimeType))
                : [CSharpEndPointResponseFactory.FromResponse(x, operation)])
            .ToArray();
        var heterogeneousSuccessResponses =
            successResponseOverride == null && streamFormatOverride == null &&
            allSuccessResponses.Any(static x => x.Type.IsBinary) &&
            allSuccessResponses.Select(static x => x.StatusCode).Distinct().Count() > 1 &&
            allSuccessResponses.All(static x => string.IsNullOrEmpty(x.MimeType) ||
                MediaTypeCapabilities.GetResponseSupport(x.MimeType) != MediaTypeTransportSupport.Streaming &&
                MediaTypeCapabilities.GetResponseSupport(x.MimeType) != MediaTypeTransportSupport.Unsupported) &&
            allSuccessResponses.Select(static x => (x.ContentType, x.Type.CSharpType)).Distinct().Count() > 1;

        var requestPropertySelection = GetRequestProperties(requestContext);
        var parameterCount = 0;
        foreach (var schema in operation.Schemas)
        {
            if (schema is { Hint: Hint.Parameter, ParameterData: not null })
            {
                parameterCount++;
            }
        }
        for (var index = 0; index < requestPropertySelection.Properties.Length; index++)
        {
            if (!requestPropertySelection.Properties[index].IsReadOnly)
            {
                parameterCount++;
            }
        }

        var parameters = new List<MethodParameter>(parameterCount);
        foreach (var schema in operation.Schemas)
        {
            if (schema is { Hint: Hint.Parameter, ParameterData: not null } parameter)
            {
                parameters.Add(parameter.ParameterData.Value);
            }
        }
        foreach (var requestProperty in requestPropertySelection.Properties)
        {
            if (requestProperty.IsReadOnly)
            {
                continue;
            }

            var encoding = requestRepresentation.MediaTypeData?.Encoding != null &&
                           requestRepresentation.MediaTypeData.Encoding.TryGetValue(requestProperty.Id, out var propertyEncoding)
                ? propertyEncoding
                : null;
            var unionVariantNames = GetUnionVariantNames(requestContext, requestProperty, anyOfDatas);

            parameters.Add((MethodParameter.Default with
            {
                Id = requestProperty.Id,
                Name = parameters.All(x => x.Name != requestProperty.Name)
                    ? requestProperty.Name
                    : $"request{requestProperty.Name.ToPropertyName()}",
                Type = (requestProperty.Type with
                {
                    CSharpTypeNullability =
                        requestProperty.Type.IsNullable ||
                        (requestProperty.Type.CSharpTypeNullability && !requestProperty.IsRequired),
                }).WithCSharpComputedValues(),
                IsRequired = requestProperty.IsRequired,
                IsMultiPartFormDataFilename = requestProperty.IsMultiPartFormDataFilename,
                DefaultValue = requestProperty.DefaultValue,
                IsDeprecated = requestProperty.IsDeprecated,
                Settings = requestProperty.Settings,
                Summary = requestProperty.Summary,
                ConverterType = requestProperty.ConverterType,
                Description = requestProperty.Description,
                ContentType = encoding?.ContentType ??
                              GetDefaultMultipartPartContentType(requestMediaType, requestRepresentation.MediaTypeData, requestProperty.Id),
                Style = encoding?.Style,
                Explode = encoding?.Explode ?? false,
                UnionVariantNames = unionVariantNames,
            }).WithCSharpParameterNames().WithCSharpComputedValues());
        }

        ApplyIdempotencyHeaders(operation, parameters);
        DeduplicateMethodParameterNames(parameters);

        // A spec cannot declare two operations on the same path and method, so specs that expose a
        // beta variant of an endpoint disambiguate it by appending a query string to the path key
        // (`/v1/messages?beta=true`). `x-autosdk-path` lets such a spec say what the real request
        // path is, so the disambiguator is not sent to the service.
        var operationPath = OpenApiExtensions.TryGetExtensionStringValue(
            operation.Operation.Extensions,
            "x-autosdk-path",
            out var pathOverride) && !string.IsNullOrWhiteSpace(pathOverride)
            ? pathOverride
            : operation.OperationPath;
        var preparedPath = operationPath.PreparePath(parameters);
        var queryParameters = ParameterSerializer.SerializeQueryParametersImmutable(parameters);

        var successResponse = responses.Any(x => x.Is2XX && !string.IsNullOrWhiteSpace(x.Type.CSharpTypeRaw))
            ? responses.First(x => x.Is2XX && !string.IsNullOrWhiteSpace(x.Type.CSharpTypeRaw))
            : responses.Any(x => x.Is2XX && !string.IsNullOrWhiteSpace(x.MimeType))
                ? responses.First(x => x.Is2XX && !string.IsNullOrWhiteSpace(x.MimeType))
            : responses.Any(x => x.Is2XX)
                ? responses.First(x => x.Is2XX)
                : responses.Any(x => x.IsDefault)
                    ? responses.First(x => x.IsDefault)
                    : EndPointResponse.Default;
        var streamFormat = preferredMimeType.IsServerSentEventsMimeType()
            ? StreamFormat.ServerSentEvents
            : preferredMimeType.IsSequentialJsonMimeType()
                ? StreamFormat.Ndjson
                : preferredMimeType.IsAwsEventStreamMimeType()
                ? StreamFormat.AwsEventStream
                : responses.Any(x => x.MimeType.IsAwsEventStreamMimeType())
                    ? StreamFormat.AwsEventStream
                    : responses.Any(x => x.MimeType.IsSequentialJsonMimeType())
                    ? StreamFormat.Ndjson
                    : responses.Any(x => x.MimeType.IsServerSentEventsMimeType())
                    ? StreamFormat.ServerSentEvents
                    : StreamFormat.None;
        if (successResponseOverride is EndPointResponse responseOverride)
        {
            successResponse = responseOverride;
        }

        if (streamFormatOverride is StreamFormat streamFormatValue)
        {
            streamFormat = streamFormatValue;
        }

        // A streaming media type on a 2XX is the only thing that makes AutoSDK emit an
        // `IAsyncEnumerable` method, and enumerating events means deserializing each one into a
        // type. A response that declares `text/event-stream` (or NDJSON, or an AWS event stream)
        // and carries no schema at all gives it nothing to enumerate: the method's return type
        // cannot be written, and code generation threw `InvalidOperationException` out of a
        // `Parallel.For` worker, which failed the whole run over one operation.
        //
        // Weaviate's `POST /mcp` is that operation - it lists `text/event-stream` among its
        // `produces` while describing its 200 only as "JSON-RPC response or SSE stream". Treating
        // such a response as the ordinary one it is loses nothing that could have been generated,
        // and the CLI reports it, so the spec gap stays visible instead of becoming a crash.
        if (streamFormat is not StreamFormat.None and not StreamFormat.Binary &&
            string.IsNullOrWhiteSpace(successResponse.Type.CSharpTypeRaw))
        {
            streamFormat = StreamFormat.None;
        }

        var pollingOperations = streamFormat == StreamFormat.None
            ? operation.Operation.GetPollingOperations()
            : ImmutableArray<PollingOperation>.Empty.AsEquatableArray();

        if (streamFormat == StreamFormat.None &&
            operation.Settings.AutoDetectStatusPolling &&
            pollingOperations.IsEmpty)
        {
            pollingOperations = operation.Operation.AutoDetectStatusPollingOperations(operation.OperationType);
        }

        var endPointId = string.IsNullOrWhiteSpace(methodNameSuffix)
            ? operation.MethodName
            : operation.MethodName + methodNameSuffix;
        var className = operation.Settings.GroupByTags && operation.Tag != Tag.Empty
            ? CSharpClientNameGenerator.Generate(operation.Tag)
            : operation.Settings.ClassName.Replace(".", string.Empty);
        var notAsyncMethodName = endPointId.ToPropertyName();
        var generateResponseWrapper =
            streamFormat == StreamFormat.None ||
            streamFormat == StreamFormat.Binary ||
            OpenApiExtensions.GetExtensionBooleanValue(
                operation.Operation.Extensions,
                "x-autosdk-response-wrapper");
        var servers = CSharpServerFactory.CreateServerOptions(operation.Servers);
        var primaryServer = servers.Length > 0
            ? servers[0]
            : default;

        var base64ResponsePath = streamFormat == StreamFormat.None &&
                                 !heterogeneousSuccessResponses &&
                                 successResponse.MimeType.IsJsonMimeType() &&
                                 operation.Operation.Responses != null &&
                                 operation.Operation.Responses.TryGetValue(successResponse.StatusCode, out var successResponseValue) &&
                                 successResponseValue.Content != null &&
                                 successResponseValue.Content.TryGetValue(successResponse.MimeType, out var successMediaType)
            ? Base64ResponsePathDetector.TryDetect(successMediaType.Schema)
            : null;

        // The same detector discipline on the request side, narrowed to a
        // direct required property of the request model: that is the one
        // shape whose payload can be taken as borrowed memory and spliced
        // into the serialized body. A nested, array, map, or optional
        // payload, and every shape the detector rejects (two or more
        // leaves, a real union, a discriminator, a cycle), declares
        // nothing and keeps only the model/flattened byte[] surfaces.
        var base64RequestPath = requestMediaType.IsJsonMimeType() &&
                                !requestMediaType.IsSequentialJsonMimeType() &&
                                requestRepresentation.MediaTypeData?.Schema is not null
            ? Base64ResponsePathDetector.TryDetect(requestRepresentation.MediaTypeData.Schema)
            : null;
        var base64RequestPropertyId = base64RequestPath is { Length: 1 } &&
                                      base64RequestPath[0] is { } requestLeafId &&
                                      parameters.Any(parameter =>
                                          parameter.Location is null &&
                                          parameter.Id == requestLeafId &&
                                          parameter.IsRequired &&
                                          !parameter.HasSchemaDefault &&
                                          !parameter.IsDeprecated &&
                                          !parameter.IsMultiPartFormDataFilename &&
                                          parameter.Type.IsBase64 &&
                                          parameter.Type.CSharpTypeWithoutNullability == "byte[]")
            ? base64RequestPath[0]
            : null;

        var endPoint = new EndPoint(
            Id: endPointId,
            ClassName: className,
            NotAsyncMethodName: notAsyncMethodName,
            MethodName: $"{notAsyncMethodName}Async",
            CliCommandClassName: operation.Tag != Tag.Empty && !string.IsNullOrWhiteSpace(operation.Tag.SafeName)
                ? $"{operation.Tag.SafeName}{notAsyncMethodName}Command"
                : $"{notAsyncMethodName}Command",
            FileNameWithoutExtension: $"{operation.Settings.Namespace}.{className}.{notAsyncMethodName}",
            InterfaceFileNameWithoutExtension: $"{operation.Settings.Namespace}.I{className}.{notAsyncMethodName}",
            Tag: operation.Tag,
            BaseUrl: primaryServer.Url ?? string.Empty,
            StreamFormat: streamFormat,
            Path: preparedPath,
            RequestMediaType: requestMediaType,
            Parameters: parameters.ToImmutableArray(),
            SuccessResponse: successResponse,
            ErrorResponses: responses.Where(x => !x.Is2XX).ToImmutableArray(),
            Authorizations: authorizations,
            AuthorizationRequirements: authorizationRequirements,
            QueryParameters: queryParameters,
            HttpMethod: operation.OperationType,
            ContentType: successResponse.ContentType,
            Summary: operation.Operation.GetXmlDocumentationSummary(),
            Description: operation.Operation.Description ?? string.Empty,
            BaseUrlSummary: operation.Servers.Count > 0
                ? operation.Servers[0].Description?.ClearForXml() ?? string.Empty
                : string.Empty,
            CliAction:
                (OpenApiExtensions.TryGetExtensionStringValue(
                    operation.Operation.Extensions, "x-cli-command-name", out var cliCommandNameForAction)
                    ? cliCommandNameForAction
                    : null) ??
                (OpenApiExtensions.TryGetExtensionStringValue(
                    operation.Operation.Extensions, "x-cli-action", out var cliActionStr)
                    ? cliActionStr
                    : null) ??
                operation.MethodName.FirstWord().ToLowerInvariant(),
            CliCommandName:
                OpenApiExtensions.TryGetExtensionStringValue(
                    operation.Operation.Extensions, "x-cli-command-name", out var cliCommandNameStr)
                    ? cliCommandNameStr
                    : string.Empty,
            Settings: operation.Settings,
            GlobalSettings: operation.GlobalSettings,
            IsDeprecated: operation.Operation.IsDeprecated(),
            DeprecationMessage: operation.Operation.GetDeprecationMessage(),
            ExperimentalStage: operation.Operation.GetExperimentalStage(),
            RequestType: requestType ?? TypeData.Default,
            RequestInitializationType: requestPropertySelection.RequestInitializationType,
            ForcedRequestStreamValue: forcedRequestStreamValue,
            StreamTerminator: streamFormat == StreamFormat.ServerSentEvents
                ? streamTerminator ?? "[DONE]"
                : string.Empty,
            Remarks: GetCodeSamplesRemarks(operation.Operation),
            GenerateResponseWrapper: generateResponseWrapper,
            PollingOperations: pollingOperations,
            Servers: servers,
            HasServerOverride: operation.HasServerOverride,
            HasLocationHeaderOnSuccess: responses.Any(static r => r.Is2XX && r.HasLocationHeader),
            // An operation's `security` block overrides the document-level security entirely
            // when its content differs from the document default. We only flag the override
            // case to avoid stamping the AuthorizationOverride marker on every operation in
            // specs that redundantly declare the global security per-op (e.g. specs with no
            // global `security` where each operation lists the same single scheme). The
            // marker signals to consumer DelegatingHandlers that the auth this op resolved
            // is NOT the account default and should not be replaced by rotation logic.
            HasCallScopedSecurity: HasCallScopedSecurityOverride(operation),
            PaginationItemsPropertyId: OpenApiExtensions.TryGetExtensionStringValue(
                operation.Operation.Extensions, "x-autosdk-pageable-items", out var pageableItems)
                ? pageableItems
                : string.Empty,
            PaginationNextUrlPropertyPath: OpenApiExtensions.TryGetExtensionStringValue(
                operation.Operation.Extensions, "x-autosdk-pageable-next-url", out var pageableNextUrl)
                ? pageableNextUrl
                : string.Empty);

        if (base64ResponsePath is not null)
        {
            endPoint = endPoint with
            {
                HasBase64ResponsePayload = true,
                Base64ResponsePath = base64ResponsePath
                    .Select(static segment => segment is null ? "A" : "P" + segment)
                    .ToImmutableArray(),
            };
        }

        if (base64RequestPropertyId is not null)
        {
            endPoint = endPoint with
            {
                HasBase64RequestPayload = true,
                Base64RequestPropertyId = base64RequestPropertyId,
            };
        }

        if (heterogeneousSuccessResponses)
        {
            var resultType = (TypeData.Default with
            {
                CSharpTypeRaw = $"global::{operation.Settings.Namespace}.{className}.{notAsyncMethodName}Result",
                GeneratedNamespace = operation.Settings.Namespace,
            }).WithCSharpComputedValues();
            endPoint = endPoint with
            {
                SuccessResponses = allSuccessResponses.ToImmutableArray(),
                SuccessResponse = successResponse with { Type = resultType },
                StreamFormat = StreamFormat.None,
                GenerateResponseWrapper = true,
            };
        }

        return endPoint;
    }

    private static bool HasCallScopedSecurityOverride(OperationContext operation)
    {
        // Explicit opt-in via vendor extension. Useful for cases where the OpenAPI
        // security model can't express the call-scoped distinction — e.g. two
        // endpoints share the same security scheme reference but expect different
        // runtime credentials (a session-scoped bearer returned by an upstream
        // poll vs. the account default), so structural detection alone can't tell
        // them apart. Setting `x-call-scoped-auth: true` on such an operation
        // forces the marker without forcing the spec author to restructure the
        // operation's `security` block.
        if (OpenApiExtensions.GetExtensionBooleanValue(
                operation.Operation.Extensions,
                "x-call-scoped-auth"))
        {
            return true;
        }

        var operationSecurity = operation.Operation.Security;
        if (operationSecurity == null)
        {
            return false;
        }

        var globalSecurity = operation.GlobalSecurityRequirements;
        if (SecurityRequirementsEqual(operationSecurity, globalSecurity))
        {
            return false;
        }

        // Empty operation security disables auth for this op — definitionally not
        // call-scoped, since "no auth" can't be a per-call override.
        var hasAtLeastOneRequirement = false;
        foreach (var requirement in operationSecurity)
        {
            if (requirement.Count > 0)
            {
                hasAtLeastOneRequirement = true;
                break;
            }
        }

        return hasAtLeastOneRequirement;
    }

    private static bool SecurityRequirementsEqual(
        IList<Microsoft.OpenApi.OpenApiSecurityRequirement> first,
        IList<Microsoft.OpenApi.OpenApiSecurityRequirement> second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first.Count != second.Count)
        {
            return false;
        }

        var firstKeys = SerializeSecurityRequirementSet(first);
        var secondKeys = SerializeSecurityRequirementSet(second);
        return firstKeys.SetEquals(secondKeys);
    }

    private static HashSet<string> SerializeSecurityRequirementSet(
        IEnumerable<Microsoft.OpenApi.OpenApiSecurityRequirement> requirements)
    {
        var serialized = new HashSet<string>(StringComparer.Ordinal);
        foreach (var requirement in requirements)
        {
            var entries = requirement
                .Select(pair =>
                {
                    var schemeKey = pair.Key.Reference?.Id
                                    ?? pair.Key.Name
                                    ?? pair.Key.Scheme
                                    ?? string.Empty;
                    var scopes = pair.Value is null ? string.Empty : string.Join(",", pair.Value);
                    return $"{schemeKey}:{scopes}";
                })
                .OrderBy(static x => x, StringComparer.Ordinal);
            serialized.Add(string.Join("|", entries));
        }

        return serialized;
    }

    private static void DeduplicateMethodParameterNames(List<MethodParameter> parameters)
    {
        var usedParameterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var suffixes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < parameters.Count; i++)
        {
            var parameter = parameters[i];
            if (usedParameterNames.Add(parameter.ParameterName))
            {
                continue;
            }

            suffixes.TryGetValue(parameter.Name, out var suffix);
            suffix = Math.Max(suffix, 1);

            MethodParameter updated;
            do
            {
                suffix++;
                updated = (parameter with
                {
                    Name = $"{parameter.Name}{suffix}",
                }).WithCSharpParameterNames().WithCSharpComputedValues();
            }
            while (!usedParameterNames.Add(updated.ParameterName));

            suffixes[parameter.Name] = suffix;
            parameters[i] = updated;
        }
    }

    /// <summary>
    /// OpenAPI's default content type for a multipart part whose schema is an object, when the request's
    /// <c>encoding</c> names none: <c>application/json</c>. Without it a free-form object (no declared
    /// properties) was sent as <c>ToString()</c> with no content type.
    /// </summary>
    private static string? GetDefaultMultipartPartContentType(
        string mediaType,
        IOpenApiMediaType? mediaTypeData,
        string propertyId)
    {
        if (!mediaType.NormalizeMimeType().Equals("multipart/form-data", StringComparison.OrdinalIgnoreCase) ||
            mediaTypeData?.Schema?.Properties is not { } properties ||
            !properties.TryGetValue(propertyId, out var property) ||
            property.Type is not { } type)
        {
            return null;
        }

        return (type & ~JsonSchemaType.Null) == JsonSchemaType.Object
            ? "application/json"
            : null;
    }

    private static RequestPropertySelection GetRequestProperties(SchemaContext? requestContext)
    {
        if (requestContext == null)
        {
            return new([], TypeData.Default);
        }

        var sourceContext = requestContext.ResolvedReference ?? requestContext;
        if (sourceContext.ClassData?.Properties is { Length: > 0 } properties)
        {
            return new(properties, TypeData.Default);
        }

        var directProperties = GetDirectRequestProperties(sourceContext);
        if (directProperties.Length > 0)
        {
            return new(directProperties, TypeData.Default);
        }

        var current = sourceContext;
        while (current.IsAllOf)
        {
            var source = GetPropertySource(current);
            if (source == null || source.Count != 1 || source[0].IsProperty)
            {
                return new([], TypeData.Default);
            }

            current = source[0].ResolvedReference ?? source[0];
            if (current.ClassData?.Properties is { Length: > 0 } unwrappedProperties)
            {
                return new(unwrappedProperties, current.TypeData);
            }

            directProperties = GetDirectRequestProperties(current);
            if (directProperties.Length > 0)
            {
                return new(directProperties, current.TypeData);
            }
        }

        return new([], TypeData.Default);
    }

    private static ImmutableArray<PropertyData> GetDirectRequestProperties(SchemaContext context)
    {
        var source = GetPropertySource(context);
        if (source == null || source.Count == 0)
        {
            return [];
        }

        var discriminatorPropertyName = context.IsBaseClass
            ? context.Schema.Discriminator?.PropertyName
            : null;
        var hasDiscriminator = !string.IsNullOrWhiteSpace(discriminatorPropertyName);

        var builder = ImmutableArray.CreateBuilder<PropertyData>(source.Count);
        var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (var i = 0; i < source.Count; i++)
        {
            var child = source[i];
            if (child is not { IsProperty: true, PropertyData: not null })
            {
                continue;
            }

            foreach (var property in child.ComputedProperties)
            {
                if ((!hasDiscriminator || property.Id != discriminatorPropertyName) &&
                    seenNames.Add(property.Name))
                {
                    builder.Add(property);
                }
            }
        }

        return builder.ToImmutable();
    }

    private static EquatableArray<string> GetUnionVariantNames(
        SchemaContext? requestContext,
        PropertyData property,
        IReadOnlyCollection<AnyOfData>? anyOfDatas)
    {
        if (!property.Type.IsAnyOfLike)
        {
            return [];
        }

        var propertyContext = FindPropertyContext(requestContext, property);
        var anyOfData = propertyContext?.AnyOfData;
        if (anyOfData is not { Properties.Length: > 0 })
        {
            anyOfData = propertyContext?.ResolvedReference?.AnyOfData;
        }
        if (anyOfData is not { Properties.Length: > 0 })
        {
            anyOfData = FindUnionData(requestContext, property.Type);
        }
        if (anyOfData is not { Properties.Length: > 0 })
        {
            anyOfData = anyOfDatas?.FirstOrDefault(x =>
                            x.IsNamed &&
                            string.Equals(
                                x.Name,
                                property.Type.ShortCSharpTypeWithoutNullability,
                                StringComparison.Ordinal));
        }
        if (anyOfData is { Properties.Length: > 0 })
        {
            return anyOfData.Value.Properties
                .Select(static x => x.Name)
                .ToImmutableArray()
                .AsEquatableArray();
        }

        var count = property.Type.AnyOfCount + property.Type.OneOfCount + property.Type.AllOfCount;
        return Enumerable.Range(1, count)
            .Select(static x => $"Value{x}")
            .ToImmutableArray()
            .AsEquatableArray();
    }

    private static AnyOfData? FindUnionData(
        SchemaContext? requestContext,
        TypeData type)
    {
        if (requestContext == null)
        {
            return null;
        }

        var pending = new Stack<SchemaContext>();
        var visited = new HashSet<SchemaContext>();
        pending.Push(requestContext);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (!visited.Add(current))
            {
                continue;
            }

            if (current.AnyOfData is { Properties.Length: > 0 } currentData &&
                current.TypeData.CSharpTypeWithoutNullability == type.CSharpTypeWithoutNullability)
            {
                return currentData;
            }

            if (current.ResolvedReference != null)
            {
                pending.Push(current.ResolvedReference);
            }

            for (var i = current.Children.Count - 1; i >= 0; i--)
            {
                pending.Push(current.Children[i]);
            }
        }

        return null;
    }

    private static SchemaContext? FindPropertyContext(
        SchemaContext? requestContext,
        PropertyData property)
    {
        if (requestContext == null)
        {
            return null;
        }

        var pending = new Stack<SchemaContext>();
        var visited = new HashSet<SchemaContext>();
        pending.Push(requestContext);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (!visited.Add(current))
            {
                continue;
            }

            if (current is { IsProperty: true, PropertyData: not null } &&
                (current.PropertyData.Value.Id == property.Id ||
                 current.PropertyData.Value.Name == property.Name))
            {
                return current;
            }

            if (current.ResolvedReference != null)
            {
                pending.Push(current.ResolvedReference);
            }

            for (var i = current.Children.Count - 1; i >= 0; i--)
            {
                pending.Push(current.Children[i]);
            }
        }

        return null;
    }

    private static IList<SchemaContext>? GetPropertySource(SchemaContext context)
    {
        return context.IsDerivedClass
            ? context.DerivedClassContext.Children
            : !context.Schema.IsEnum()
                ? context.Children
                : null;
    }

    private static TypeData CreateSequentialCollectionType(TypeData itemType, Settings settings)
    {
        return (TypeData.Default with
        {
            CSharpTypeRaw = $"global::System.Collections.Generic.IList<{itemType.CSharpTypeWithoutNullability}>",
            IsArray = true,
            Namespace = "System.Collections.Generic",
            GeneratedNamespace = settings.Namespace,
            SubTypes = ImmutableArray.Create(itemType.Box()).AsEquatableArray(),
        }).WithCSharpComputedValues();
    }

    private static void ApplyIdempotencyHeaders(
        OperationContext operation,
        List<MethodParameter> parameters)
    {
        PromoteKnownIdempotencyHeaderParameters(parameters, operation.Settings);

        var isExplicitlyIdempotent = OpenApiExtensions.IsIdempotentOperation(operation.Operation.Extensions);
        var isCoveredByGlobalFlag = operation.Settings.GenerateIdempotencyHelpers &&
                                    IsIdempotencyEligibleByMethod(operation.OperationType);

        if (!isExplicitlyIdempotent && !isCoveredByGlobalFlag)
        {
            return;
        }

        var configuredHeaders = operation.DocumentIdempotencyHeaders;
        if (configuredHeaders.Count == 0)
        {
            var headerName = string.IsNullOrWhiteSpace(operation.Settings.IdempotencyHeaderName)
                ? "Idempotency-Key"
                : operation.Settings.IdempotencyHeaderName;
            configuredHeaders = [new IdempotencyHeader(headerName, "idempotencyKey")];
        }

        foreach (var header in configuredHeaders)
        {
            var existingIndex = parameters.FindIndex(x =>
                x.Location == ParameterLocation.Header &&
                string.Equals(x.Id, header.HeaderName, StringComparison.OrdinalIgnoreCase));

            if (existingIndex >= 0)
            {
                parameters[existingIndex] = PromoteToIdempotencyHeader(parameters[existingIndex], operation.Settings, header.ParameterName);
                continue;
            }

            parameters.Add(CreateSyntheticIdempotencyHeader(operation.Settings, header));
        }
    }

    private static bool IsIdempotencyEligibleByMethod(System.Net.Http.HttpMethod method)
    {
        // POST is the primary target (Stripe convention). PUT/PATCH/DELETE are state-changing
        // verbs that can also benefit from idempotency keys when the API supports them.
        return method == System.Net.Http.HttpMethod.Post ||
               method == System.Net.Http.HttpMethod.Put ||
               string.Equals(method.Method, "PATCH", StringComparison.OrdinalIgnoreCase) ||
               method == System.Net.Http.HttpMethod.Delete;
    }

    private static void PromoteKnownIdempotencyHeaderParameters(
        List<MethodParameter> parameters,
        Settings settings)
    {
        for (var i = 0; i < parameters.Count; i++)
        {
            var parameter = parameters[i];
            if (parameter.Location != ParameterLocation.Header ||
                parameter.IsIdempotencyHeader ||
                !IsStringParameter(parameter) ||
                !IsKnownIdempotencyHeaderName(parameter.Id))
            {
                continue;
            }

            parameters[i] = PromoteToIdempotencyHeader(parameter, settings, parameter.Name);
        }
    }

    private static MethodParameter PromoteToIdempotencyHeader(
        MethodParameter parameter,
        Settings settings,
        string parameterName)
    {
        var type = MakeNullableStringType(parameter.Type, settings);
        var summary = string.IsNullOrWhiteSpace(parameter.Summary)
            ? "Optional idempotency key. When omitted, the SDK generates one for this request."
            : parameter.Summary;

        return (parameter with
        {
            Name = NormalizeIdempotencyParameterName(parameterName, settings),
            Type = type,
            IsRequired = false,
            DefaultValue = null,
            Summary = summary,
            Description = string.IsNullOrWhiteSpace(parameter.Description)
                ? summary
                : parameter.Description,
            IsIdempotencyHeader = true,
        }).WithCSharpParameterNames().WithCSharpComputedValues();
    }

    private static MethodParameter CreateSyntheticIdempotencyHeader(
        Settings settings,
        IdempotencyHeader header)
    {
        var normalizedName = NormalizeIdempotencyParameterName(header.ParameterName, settings);
        var summary = "Optional idempotency key. When omitted, the SDK generates one for this request.";

        return (MethodParameter.Default with
        {
            Id = header.HeaderName,
            Name = normalizedName,
            Type = MakeNullableStringType(TypeData.Default, settings),
            IsRequired = false,
            Location = ParameterLocation.Header,
            Settings = settings.ToEmitterSettings(),
            Summary = summary,
            Description = summary,
            IsIdempotencyHeader = true,
        }).WithCSharpParameterNames().WithCSharpComputedValues();
    }

    private static TypeData MakeNullableStringType(TypeData type, Settings settings)
    {
        var rawType = string.IsNullOrWhiteSpace(type.CSharpTypeWithoutNullability)
            ? "string"
            : type.CSharpTypeWithoutNullability;

        return (type with
        {
            CSharpTypeRaw = rawType,
            CSharpTypeNullability = true,
            Namespace = string.IsNullOrWhiteSpace(type.Namespace)
                ? "System"
                : type.Namespace,
            GeneratedNamespace = string.IsNullOrWhiteSpace(type.GeneratedNamespace)
                ? settings.Namespace
                : type.GeneratedNamespace,
        }).WithCSharpComputedValues();
    }

    private static bool IsStringParameter(MethodParameter parameter)
    {
        return string.Equals(parameter.Type.CSharpTypeWithoutNullability, "string", StringComparison.Ordinal);
    }

    private static bool IsKnownIdempotencyHeaderName(string headerName)
    {
        var normalized = NormalizeHeaderName(headerName);
        return normalized.Contains("idempotencykey", StringComparison.Ordinal);
    }

    private static string NormalizeHeaderName(string value)
    {
        return new string(value
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());
    }

    private static string NormalizeIdempotencyParameterName(string value, Settings settings)
    {
        var name = value.ToPropertyName();
        name = CSharpPropertyNameGenerator.HandleWordSeparators(name);
        return CSharpPropertyNameGenerator.SanitizeName(
            name,
            settings.ClsCompliantEnumPrefix,
            true,
            settings.IdentifierCharacterSet);
    }

    private static string GetCodeSamplesRemarks(OpenApiOperation operation)
    {
        if (!(operation.Extensions ?? new Dictionary<string, IOpenApiExtension>())
            .TryGetValue("x-codeSamples", out var extension))
        {
            return string.Empty;
        }

        var jsonNode = OpenApiExtensions.TryGetExtensionJsonNode(extension);
        if (jsonNode is not JsonArray samplesArray || samplesArray.Count == 0)
        {
            return string.Empty;
        }

        var objectSamples = samplesArray.OfType<JsonObject>().ToArray();
        if (objectSamples.Length == 0)
        {
            return string.Empty;
        }

        JsonObject bestSample =
            objectSamples.FirstOrDefault(static sample => HasSampleLang(sample, "csharp") || HasSampleLang(sample, "c#")) ??
            objectSamples.FirstOrDefault(static sample => HasSampleLang(sample, "curl")) ??
            objectSamples[0];

        var source = string.Empty;
        if (bestSample.TryGetPropertyValue("source", out var sourceNode) &&
            sourceNode is JsonValue sourceValue &&
            sourceValue.TryGetValue<string>(out var sourceStr))
        {
            source = sourceStr;
        }

        if (string.IsNullOrWhiteSpace(source))
        {
            return string.Empty;
        }

        return source.ClearForXml();
    }

    private static bool HasSampleLang(JsonObject sample, string expectedLang)
    {
        if (sample.TryGetPropertyValue("lang", out var langNode) &&
            langNode is JsonValue langValue &&
            langValue.TryGetValue<string>(out var langStr))
        {
            return string.Equals(langStr, expectedLang, StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }
}
