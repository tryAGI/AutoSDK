using System.Collections.Immutable;
using AutoSDK.Extensions;
using AutoSDK.Helpers;
using AutoSDK.Models;
using AutoSDK.Serialization.Json;
using AutoSDK.TypeMapping;
using Microsoft.OpenApi;

namespace AutoSDK.Generation;

public static partial class Sources
{
    private static bool RequiresDeprecatedTypeWarningSuppression(EndPoint endPoint)
    {
        if (TypeUsesDeprecatedMembers(endPoint.RequestType) ||
            TypeUsesDeprecatedMembers(endPoint.SuccessResponse.Type))
        {
            return true;
        }

        for (var i = 0; i < endPoint.Parameters.Length; i++)
        {
            if (TypeUsesDeprecatedMembers(endPoint.Parameters[i].Type))
            {
                return true;
            }
        }

        for (var i = 0; i < endPoint.ErrorResponses.Length; i++)
        {
            if (TypeUsesDeprecatedMembers(endPoint.ErrorResponses[i].Type))
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<MethodParameter> GetIdempotencyParameters(EndPoint endPoint)
    {
        return endPoint.Parameters.Where(static x => x.IsIdempotencyHeader);
    }

    private static void AppendPrepareHookParameters(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool passReferenceableByReference,
        string? requestTypeOverride = null)
    {
        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter.Location is null)
            {
                continue;
            }

            builder.Append($@",
            {(passReferenceableByReference && parameter.Type.IsReferenceable ? "ref " : string.Empty)}{parameter.Type.CSharpType} {parameter.ParameterName}");
        }

        if (!string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType))
        {
            builder.Append($@",
            {requestTypeOverride ?? endPoint.RequestType.CSharpTypeWithoutNullability} request");
        }
    }

    public static string GenerateEndPoint(
        EndPoint endPoint,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(endPoint.Path))
        {
            return string.Empty;
        }

        var contentType = endPoint.ContentType switch
        {
            ContentType.String => "string",
            ContentType.Stream => "global::System.IO.Stream",
            _ => "byte[]",
        };
        var generateScopedServerArray =
            endPoint.ClientUsesServerSelectionSupport ||
            endPoint.UsesServerSelectionSupport && endPoint.HasServerOverride && endPoint.Servers.Length > 0;

        using var builder = new NormalizedPooledStringBuilder(8192);
        builder.Append($@"
#nullable enable{(
    endPoint.Parameters.Any(x => x is { IsDeprecated: true, Location: not null }) ||
    endPoint.IsMultipartFormData && endPoint.Parameters.Any(x => x.IsDeprecated) ||
    RequiresDeprecatedTypeWarningSuppression(endPoint) ? @"

#pragma warning disable CS0618 // Type or member is obsolete" : "")}

namespace {endPoint.Settings.Namespace}
{{
    public partial class {endPoint.ClassName}
    {{
{(generateScopedServerArray ? $@"
        private static readonly global::{endPoint.Settings.Namespace}.AutoSDKServer[] s_{endPoint.NotAsyncMethodName}Servers = new global::{endPoint.Settings.Namespace}.AutoSDKServer[]
        {{{GenerateServerDeclarations(endPoint.Servers, endPoint.Settings.Namespace, 12)}
        }};" : TrimmedLine)}
");
        if (endPoint.HasHeterogeneousSuccessResponses)
        {
            builder.Append(GenerateSuccessResult(endPoint));
        }
        if (!endPoint.AuthorizationRequirements.IsEmpty)
        {
            builder.Append('\n');
            AppendSecurityRequirementsField(builder, endPoint);
        }
        else
        {
            builder.Append(TrimmedLine);
        }
        if (ShouldGenerateBase64SinkMethod(endPoint))
        {
            builder.Append($@"
        private static readonly string?[] s_{endPoint.NotAsyncMethodName}Base64Path = new string?[]
        {{{GenerateBase64PathLiteral(endPoint)}
        }};
");
        }
        builder.Append($@"
        partial void Prepare{endPoint.NotAsyncMethodName}Arguments(
            global::System.Net.Http.HttpClient httpClient");
        AppendPrepareHookParameters(builder, endPoint, passReferenceableByReference: true);
        builder.Append($@");
        partial void Prepare{endPoint.NotAsyncMethodName}Request(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage");
        AppendPrepareHookParameters(builder, endPoint, passReferenceableByReference: false);
        builder.Append($@");");
        if (ShouldGenerateReadOnlyMemoryRequestMethod(endPoint))
        {
            builder.Append($@"
        partial void Prepare{endPoint.NotAsyncMethodName}Arguments(
            global::System.Net.Http.HttpClient httpClient");
            AppendPrepareHookParameters(
                builder,
                endPoint,
                passReferenceableByReference: true,
                requestTypeOverride: "global::System.ReadOnlyMemory<byte>");
            builder.Append($@");
        partial void Prepare{endPoint.NotAsyncMethodName}Request(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage");
            AppendPrepareHookParameters(
                builder,
                endPoint,
                passReferenceableByReference: false,
                requestTypeOverride: "global::System.ReadOnlyMemory<byte>");
            builder.Append($@");");
        }
        builder.Append($@"
        partial void Process{endPoint.NotAsyncMethodName}Response(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);
{(string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType) || endPoint.Stream ? TrimmedLine : $@"
        partial void Process{endPoint.NotAsyncMethodName}ResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref {contentType} content);")}

");
        AppendMethodVariants(builder, endPoint);
        builder.Append('\n');
        AppendPollingMethods(builder, endPoint);
        builder.Append($@"
{GenerateLocationWaitCompanion(endPoint)}
{GenerateAutoPagingCompanion(endPoint)}
");
        AppendExtensionMethod(builder, endPoint);
        builder.Append('\n');
        AppendMultipartStreamMethods(builder, endPoint);
        builder.Append('\n');
        AppendMemoryRequestMethods(builder, endPoint);
        builder.Append(@"
    }
}");
        return builder.ToString();
    }

    public static string GenerateEndPointInterface(
        EndPoint endPoint,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(endPoint.Path))
        {
            return string.Empty;
        }

        using var builder = new NormalizedPooledStringBuilder(4096);
        builder.Append($@"#nullable enable{(RequiresDeprecatedTypeWarningSuppression(endPoint) ? @"

#pragma warning disable CS0618 // Type or member is obsolete" : "")}

namespace {endPoint.Settings.Namespace}
{{
    public partial interface I{endPoint.ClassName}
    {{
");
        AppendMethodVariants(builder, endPoint, isInterface: true);
        builder.Append('\n');
        AppendPollingMethods(builder, endPoint, isInterface: true);
        builder.Append($@"
{GenerateLocationWaitCompanion(endPoint, isInterface: true)}
{GenerateAutoPagingCompanion(endPoint, isInterface: true)}
");
        AppendExtensionMethod(builder, endPoint, isInterface: true);
        builder.Append('\n');
        AppendMultipartStreamMethods(builder, endPoint, isInterface: true);
        builder.Append('\n');
        AppendMemoryRequestMethods(builder, endPoint, isInterface: true);
        builder.Append(@"
    }
}");
        return builder.ToString();
    }

    public static string GetHttpMethod(System.Net.Http.HttpMethod operationType)
    {
        operationType = operationType ?? throw new ArgumentNullException(nameof(operationType));

        return operationType.Method.ToUpperInvariant() switch
        {
            "GET" => "global::System.Net.Http.HttpMethod.Get",
            "POST" => "global::System.Net.Http.HttpMethod.Post",
            "PUT" => "global::System.Net.Http.HttpMethod.Put",
            "DELETE" => "global::System.Net.Http.HttpMethod.Delete",
            "HEAD" => "global::System.Net.Http.HttpMethod.Head",
            "OPTIONS" => "global::System.Net.Http.HttpMethod.Options",
            "TRACE" => "global::System.Net.Http.HttpMethod.Trace",
            "PATCH" => "new global::System.Net.Http.HttpMethod(\"PATCH\")",
            _ => $"new global::System.Net.Http.HttpMethod(\"{operationType.Method}\")",
        };
    }

    private static bool IsRequestStreamParameter(MethodParameter parameter)
    {
        return parameter.Location == null &&
               string.Equals(parameter.Id, "stream", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsBinaryArrayParameter(MethodParameter parameter)
    {
        return parameter.Type.IsArray &&
               !parameter.Type.SubTypes.IsEmpty &&
               parameter.Type.SubTypes[0].Unbox<TypeData>().IsBinary;
    }

    /// <summary>
    /// Which caller-owned-memory request surface a generated method variant
    /// carries. <see cref="None"/> is the ordinary model/byte[] surface;
    /// every other kind sends borrowed memory without copying it into an
    /// array, with a fresh <c>HttpContent</c> per attempt so retries resend
    /// the same memory. Only standard .NET types appear on the generated
    /// surface: <c>ReadOnlyMemory&lt;byte&gt;</c> and
    /// <c>ReadOnlySequence&lt;byte&gt;</c>.
    /// </summary>
    private enum MemoryRequestKind
    {
        None,
        Raw,
        Base64Json,
        MultipartMemory,
        MultipartSequence,
    }

    /// <summary>How a multipart binary part's content is constructed.</summary>
    private enum MultipartBinaryContentKind
    {
        ByteArray,
        Stream,
        Memory,
        Sequence,
    }

    private static bool IsFlattenedMemoryRequest(MemoryRequestKind kind)
    {
        return kind is MemoryRequestKind.Base64Json or
            MemoryRequestKind.MultipartMemory or
            MemoryRequestKind.MultipartSequence;
    }

    private static bool IsMultipartBinaryParameter(MethodParameter parameter)
    {
        return parameter.Location == null &&
               !parameter.IsMultiPartFormDataFilename &&
               (parameter.Type.IsBinary || IsBinaryArrayParameter(parameter));
    }

    private static bool ShouldGenerateMultipartStreamMethods(EndPoint endPoint)
    {
        if (!endPoint.IsMultipartFormData ||
            string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) ||
            !endPoint.Parameters.Any(IsMultipartBinaryParameter))
        {
            return false;
        }

        // Suppress the Stream-overload pair when *every* multipart binary parameter
        // is optional. Otherwise callers that omit the file parameter (and rely on
        // an alternative input like sourceUrl) hit CS0121 because the byte[] and
        // Stream overloads become equally applicable. See #312.
        return endPoint.Parameters.Any(static p =>
            IsMultipartBinaryParameter(p) && p.IsRequired && !p.HasSchemaDefault);
    }

    /// <summary>
    /// A multipart binary part can be sent from caller-owned
    /// <c>ReadOnlyMemory&lt;byte&gt;</c> or
    /// <c>ReadOnlySequence&lt;byte&gt;</c> instead of a <c>byte[]</c> copy
    /// or a stream: the part content writes the borrowed memory itself,
    /// its length is known up front, and a fresh content instance per
    /// attempt resends the same memory on retries (which is also what
    /// makes these variants retryable, unlike the stream pair). The same
    /// ambiguity suppression as the stream pair applies: when every binary
    /// part is optional, a call omitting it would be equally applicable to
    /// the byte[], stream, memory, and sequence overloads.
    /// </summary>
    public static bool ShouldGenerateMultipartMemoryMethods(EndPoint endPoint)
    {
        return ShouldGenerateMultipartStreamMethods(endPoint);
    }

    private static TypeData CreateMultipartStreamParameterType(
        string csharpType,
        bool nullable)
    {
        var nullableType = nullable ? $"{csharpType}?" : csharpType;
        return TypeData.Default with
        {
            CSharpTypeRaw = csharpType,
            CSharpTypeNullability = nullable,
            Namespace = string.Empty,
            GeneratedNamespace = string.Empty,
            CSharpTypeWithoutNullability = csharpType,
            CSharpTypeWithNullability = $"{csharpType}?",
            ShortCSharpTypeWithoutNullability = csharpType,
            ShortCSharpTypeWithNullability = $"{csharpType}?",
            CSharpTypeWithNullabilityForValueTypes = nullableType,
            CSharpTypeWithNullabilityForNonValueTypes = $"{csharpType}?",
            CSharpType = nullableType,
            IsReferenceable = true,
        };
    }

    private static MethodParameter ToMultipartStreamParameter(MethodParameter parameter)
    {
        if (parameter.Type.IsBinary)
        {
            return parameter with
            {
                Type = CreateMultipartStreamParameterType(
                    "global::System.IO.Stream",
                    nullable: parameter.Type.CSharpTypeNullability),
                Summary = string.IsNullOrWhiteSpace(parameter.Summary)
                    ? $"The stream to send as the multipart '{parameter.Id}' file part."
                    : parameter.Summary,
            };
        }

        if (IsBinaryArrayParameter(parameter))
        {
            return parameter with
            {
                Type = CreateMultipartStreamParameterType(
                    "global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream>",
                    nullable: parameter.Type.CSharpTypeNullability),
                Summary = string.IsNullOrWhiteSpace(parameter.Summary)
                    ? $"The streams to send as multipart '{parameter.Id}' file parts."
                    : parameter.Summary,
            };
        }

        return parameter;
    }

    private static MethodParameter CreateMultipartStreamFileNamesParameter(MethodParameter binaryArrayParameter)
    {
        var parameterName = binaryArrayParameter.ParameterName + "FileNames";
        return MethodParameter.Default with
        {
            Id = binaryArrayParameter.Id + "FileNames",
            Name = binaryArrayParameter.Name + "FileNames",
            ParameterName = parameterName,
            ArgumentName = parameterName,
            Type = CreateMultipartStreamParameterType(
                "global::System.Collections.Generic.IReadOnlyList<string>",
                nullable: true),
            IsRequired = false,
            Location = null,
            Settings = binaryArrayParameter.Settings,
            Summary = $"Optional file names to use for the multipart '{binaryArrayParameter.Id}' file parts.",
            ParameterDefaultValue = "default",
            DisableDeprecationWarningIfRequired = " ",
        };
    }

    private static string NormalizeMultipartStreamParameterSummary(string summary)
    {
        if (string.IsNullOrWhiteSpace(summary))
        {
            return string.Empty;
        }

        return string.Join(
            "\n",
            summary
                .NormalizeLineEndings()
                .Split(['\n'], StringSplitOptions.None)
                .Select(static x => x.Trim())
                .Where(static x => x.Length > 0));
    }

    private static IEnumerable<MethodParameter> GetMultipartStreamMethodParameters(EndPoint endPoint)
    {
        foreach (var parameter in GetExtensionMethodParameters(endPoint))
        {
            var streamParameter = ToMultipartStreamParameter(parameter);
            streamParameter = streamParameter with
            {
                Summary = NormalizeMultipartStreamParameterSummary(streamParameter.Summary),
            };
            yield return streamParameter;

            if (IsBinaryArrayParameter(parameter))
            {
                yield return CreateMultipartStreamFileNamesParameter(parameter);
            }
        }
    }

    private static MethodParameter ToMultipartMemoryParameter(
        MethodParameter parameter,
        bool sequence)
    {
        var payloadType = sequence
            ? "global::System.Buffers.ReadOnlySequence<byte>"
            : "global::System.ReadOnlyMemory<byte>";
        var payloadName = sequence ? "sequence" : "memory";
        if (parameter.Type.IsBinary)
        {
            return parameter with
            {
                Type = CreateMultipartStreamParameterType(
                    payloadType,
                    nullable: parameter.Type.CSharpTypeNullability || !parameter.IsRequired),
                Summary = $"The {payloadName} to send as the multipart '{parameter.Id}' file part without copying it into an array. " +
                          "Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.",
            };
        }

        if (IsBinaryArrayParameter(parameter))
        {
            return parameter with
            {
                Type = CreateMultipartStreamParameterType(
                    $"global::System.Collections.Generic.IReadOnlyList<{payloadType}>",
                    nullable: parameter.Type.CSharpTypeNullability),
                Summary = $"The {payloadName} parts to send as multipart '{parameter.Id}' file parts without copying them into arrays. " +
                          "Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.",
            };
        }

        return parameter;
    }

    private static IEnumerable<MethodParameter> GetMultipartMemoryMethodParameters(
        EndPoint endPoint,
        bool sequence)
    {
        foreach (var parameter in GetExtensionMethodParameters(endPoint))
        {
            var memoryParameter = ToMultipartMemoryParameter(parameter, sequence);
            memoryParameter = memoryParameter with
            {
                Summary = NormalizeMultipartStreamParameterSummary(memoryParameter.Summary),
            };
            yield return memoryParameter;

            if (IsBinaryArrayParameter(parameter))
            {
                yield return CreateMultipartStreamFileNamesParameter(parameter);
            }
        }
    }

    private static IEnumerable<MethodParameter> GetBase64JsonMethodParameters(EndPoint endPoint)
    {
        var leaf = GetBase64RequestLeafParameter(endPoint);
        foreach (var parameter in GetExtensionMethodParameters(endPoint))
        {
            if (leaf is { } leafParameter &&
                parameter.Location is null &&
                parameter.Id == leafParameter.Id)
            {
                yield return parameter with
                {
                    Type = CreateMultipartStreamParameterType(
                        "global::System.ReadOnlyMemory<byte>",
                        nullable: parameter.Type.CSharpTypeNullability),
                    Summary = $"The payload bytes, sent as the base64 value of '{parameter.Id}' without copying them into an array or materializing the base64 string. " +
                              "Keep the memory valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained. " +
                              "The prepare hooks receive the request model with this property empty; mutations they make to the other properties are reflected in the sent body.",
                };
                continue;
            }

            yield return parameter with
            {
                Summary = NormalizeMultipartStreamParameterSummary(parameter.Summary),
            };
        }
    }

    private static string GenerateMultipartStreamParameterDeclarations(
        IReadOnlyCollection<MethodParameter> parameters,
        string? destinationParameterName = null)
    {
        var destination = destinationParameterName is null
            ? string.Empty
            : $@"
            global::System.Buffers.IBufferWriter<byte> {destinationParameterName},";
        return $@"{parameters.Where(static x => x.IsRequired && !x.HasSchemaDefault).Select(x => $@"
{x.DisableDeprecationWarningIfRequired}
            {x.Type.CSharpType} {x.ParameterName},
{x.DisableDeprecationWarningIfRequired}".TrimEnd()).Inject()}{destination}
{parameters.Where(static x => !x.IsRequired || x.HasSchemaDefault).Select(x => $@"
{x.DisableDeprecationWarningIfRequired}
            {x.Type.CSharpType} {x.ParameterName} = {x.ParameterDefaultValue},
{x.DisableDeprecationWarningIfRequired}".TrimEnd()).Inject()}";
    }

    private static string GenerateFlattenedRequestInitialization(
        EndPoint endPoint,
        MemoryRequestKind memoryKind,
        bool multipartStreamRequest)
    {
        // Only the stream pair null-checks its binary parameters: a memory
        // or sequence payload cannot be null unless declared nullable, and
        // a nullable one sends an empty part, exactly like a null byte[].
        var nullChecks = !multipartStreamRequest
            ? string.Empty
            : endPoint.Parameters
                .Where(x => IsMultipartBinaryParameter(x) && x.IsRequired && !x.Type.CSharpTypeNullability)
                .Select(x => $@"
            {x.ParameterName} = {x.ParameterName} ?? throw new global::System.ArgumentNullException(nameof({x.ParameterName}));")
                .Inject();

        var leaf = memoryKind == MemoryRequestKind.Base64Json
            ? GetBase64RequestLeafParameter(endPoint)
            : null;

        return $@"
{nullChecks}
{GenerateRequestInitialization(
    endPoint,
    "request",
    x => (multipartStreamRequest || IsFlattenedMemoryRequest(memoryKind)) &&
         IsMultipartBinaryParameter(x)
        ? x.Type.IsBinary
            ? "global::System.Array.Empty<byte>()"
            : "new global::System.Collections.Generic.List<byte[]>()"
        : leaf is { } leafParameter && x.Location is null && x.Id == leafParameter.Id
            ? x.Type.CSharpTypeNullability
                ? $"{x.ParameterName} is null ? null : global::System.Array.Empty<byte>()"
                : "global::System.Array.Empty<byte>()"
        : IsRequestStreamParameter(x) && endPoint.ForcedRequestStreamValue is bool forcedRequestStreamValue
            ? forcedRequestStreamValue ? "true" : "false"
        : x.ParameterName)}";
    }

    private static void AppendMultipartStreamMethods(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool isInterface = false)
    {
        if (!ShouldGenerateMultipartStreamMethods(endPoint))
        {
            builder.Append(TrimmedLine);
            return;
        }

        endPoint = RenameFlattenedRequestParameter(endPoint);

        builder.Append('\n');
        AppendMethodVariants(builder, endPoint, isInterface, multipartStreamRequest: true);
    }

    /// <summary>
    /// A flattened overload initializes a request model named 'request'.
    /// Keep the wire/property name intact and disambiguate only its C#
    /// argument when a body property is itself named 'request'.
    /// </summary>
    private static EndPoint RenameFlattenedRequestParameter(EndPoint endPoint)
    {
        if (!endPoint.Parameters.Any(static parameter =>
                parameter.Location is null && parameter.ParameterName == "request"))
        {
            return endPoint;
        }

        var parameterName = "requestPart";
        while (endPoint.Parameters.Any(parameter => parameter.ParameterName == parameterName))
        {
            parameterName += "_";
        }

        return endPoint with
        {
            Parameters = endPoint.Parameters.Select(parameter =>
                parameter.Location is null && parameter.ParameterName == "request"
                    ? parameter with { ParameterName = parameterName, ArgumentName = parameterName }
                    : parameter).ToImmutableArray(),
        };
    }

    /// <summary>
    /// The additive memory-upload variants that take flattened parameters:
    /// base64-in-JSON and multipart memory/sequence, each followed by its
    /// combined WriteTo variant when the operation also has a response
    /// sink. Like the raw <c>ReadOnlyMemory&lt;byte&gt;</c> overload, these
    /// have no AsResponse sibling; the surface stays one overload per
    /// input kind plus the combined sink variant.
    /// </summary>
    private static void AppendMemoryRequestMethods(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool isInterface = false)
    {
        var kinds = new List<MemoryRequestKind>();
        if (ShouldGenerateBase64JsonRequestMethod(endPoint))
        {
            kinds.Add(MemoryRequestKind.Base64Json);
        }
        else if (ShouldGenerateMultipartMemoryMethods(endPoint))
        {
            kinds.Add(MemoryRequestKind.MultipartMemory);
            kinds.Add(MemoryRequestKind.MultipartSequence);
        }

        if (kinds.Count == 0)
        {
            builder.Append(TrimmedLine);
            return;
        }

        endPoint = RenameFlattenedRequestParameter(endPoint);
        foreach (var kind in kinds)
        {
            builder.Append('\n');
            AppendMethodCore(builder, endPoint, isInterface, memoryKind: kind);
            if (ShouldGenerateBase64SinkMethod(endPoint))
            {
                builder.Append('\n');
                AppendMethodCore(
                    builder,
                    endPoint,
                    isInterface,
                    base64SinkResponse: true,
                    memoryKind: kind);
            }
            else if (ShouldGenerateStreamResponseMethod(endPoint))
            {
                builder.Append('\n');
                AppendMethodCore(
                    builder,
                    endPoint,
                    isInterface,
                    binarySinkResponse: true,
                    memoryKind: kind);
            }
        }
    }

    private static string GetRequestPropertyName(MethodParameter parameter)
    {
        return parameter.Name.StartsWith("request", StringComparison.Ordinal)
            ? parameter.Name.Replace("request", string.Empty)
            : parameter.Name;
    }

    private static string GetPinnedRequestPropertyValue(
        EndPoint endPoint,
        MethodParameter parameter,
        string sourceRequestExpression)
    {
        if (IsRequestStreamParameter(parameter) && endPoint.ForcedRequestStreamValue is bool forcedRequestStreamValue)
        {
            return forcedRequestStreamValue ? "true" : "false";
        }

        return $"{sourceRequestExpression}.{GetRequestPropertyName(parameter)}";
    }

    private static TypeData? GetTransparentWrappedRequestType(EndPoint endPoint)
    {
        var requestParameters = endPoint.Parameters
            .Where(static x => x.Location == null)
            .ToArray();
        var initializationTypeName = endPoint.RequestInitializationType.CSharpTypeWithoutNullability;
        var requestTypeName = endPoint.RequestType.CSharpTypeWithoutNullability;
        if (requestParameters.Length == 0 ||
            endPoint.RequestInitializationType == TypeData.Default ||
            string.IsNullOrWhiteSpace(initializationTypeName) ||
            string.Equals(initializationTypeName, requestTypeName, StringComparison.Ordinal))
        {
            return null;
        }

        return endPoint.RequestInitializationType;
    }

    private static string GenerateRequestAssignments(
        EndPoint endPoint,
        Func<MethodParameter, string> valueFactory)
    {
        return endPoint.Parameters
            .Where(x => x.Location == null && (x.IsRequired || !x.IsDeprecated))
            .Select(x => $@"
{(x.IsDeprecated ? "#pragma warning disable CS0618 // Type or member is obsolete" : TrimmedLine)}
                {GetRequestPropertyName(x)} = {valueFactory(x)},
{(x.IsDeprecated ? "#pragma warning restore CS0618 // Type or member is obsolete" : TrimmedLine)}".TrimEnd())
            .Inject();
    }

    private static string GenerateRequestInitialization(
        EndPoint endPoint,
        string targetVariableName,
        Func<MethodParameter, string> valueFactory,
        bool declareVariable = true)
    {
        var targetPrefix = declareVariable ? $"var {targetVariableName}" : targetVariableName;
        var assignments = GenerateRequestAssignments(endPoint, valueFactory);
        var wrappedRequestType = GetTransparentWrappedRequestType(endPoint);
        if (wrappedRequestType is not TypeData nestedRequestType)
        {
            return @$"
            {targetPrefix} = new {endPoint.RequestType.CSharpTypeWithoutNullability}
            {{
{assignments}
            }};".TrimStart('\r', '\n');
        }

        return @$"
            {targetPrefix} = new {endPoint.RequestType.CSharpTypeWithoutNullability}(
                new {nestedRequestType.CSharpTypeWithoutNullability}
                {{
{assignments}
                }});".TrimStart('\r', '\n');
    }

    private static string GeneratePinnedRequestCopy(EndPoint endPoint, string sourceRequestExpression)
    {
        if (endPoint.ForcedRequestStreamValue is null)
        {
            return TrimmedLine;
        }

        var requestParameters = endPoint.Parameters
            .Where(static x => x.Location == null)
            .ToArray();
        if (!requestParameters.Any(IsRequestStreamParameter))
        {
            return TrimmedLine;
        }

        var wrappedRequestType = GetTransparentWrappedRequestType(endPoint);
        var requestSourceExpression = wrappedRequestType is null
            ? sourceRequestExpression
            : $"(({wrappedRequestType.Value.CSharpTypeWithoutNullability}?)({sourceRequestExpression}))!";

        return GenerateRequestInitialization(
            endPoint,
            "request",
            x => GetPinnedRequestPropertyValue(endPoint, x, requestSourceExpression),
            declareVariable: false)
            .RemoveBlankLinesWhereOnlyWhitespaces();
    }

    private static IEnumerable<MethodParameter> GetExtensionMethodParameters(EndPoint endPoint)
    {
        return endPoint.Parameters
            .Where(static x => x is { IsDeprecated: false } or { IsRequired: true } or { IsDeprecated: true, Location: not null })
            .Where(x => !(endPoint.ForcedRequestStreamValue is not null && IsRequestStreamParameter(x)));
    }

    private static bool ShouldGenerateResponseWrapperMethod(EndPoint endPoint)
    {
        return endPoint.GenerateResponseWrapper && !endPoint.EnumerableStream;
    }

    public static bool ShouldGenerateResponseStreamSupport(EndPoint endPoint)
    {
        return endPoint.HasHeterogeneousSuccessResponses || endPoint.RawStream || ShouldGenerateStreamResponseMethod(endPoint);
    }

    private static bool ShouldGenerateStreamResponseMethod(EndPoint endPoint)
    {
        return !endPoint.RawStream &&
               !endPoint.EnumerableStream &&
               endPoint.ContentType == ContentType.ByteArray &&
               endPoint.SuccessResponse.Type.IsBinary &&
               endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability == "byte[]";
    }

    /// <summary>
    /// The JSON success response declares exactly one base64 payload whose
    /// location is provable from the schema (see
    /// <c>Base64ResponsePathDetector</c>), so a sink variant can decode it
    /// incrementally into a caller-provided buffer writer instead of
    /// materializing the response model and its payload array. For a body
    /// that is itself <c>format: byte</c> this replaces the raw-bytes sink
    /// variant, which would have written the JSON string token verbatim.
    /// </summary>
    public static bool ShouldGenerateBase64SinkMethod(EndPoint endPoint)
    {
        return endPoint.HasBase64ResponsePayload &&
               !endPoint.Stream &&
               !endPoint.HasHeterogeneousSuccessResponses;
    }

    /// <summary>
    /// The request body is raw binary bytes, so an overload taking
    /// <c>ReadOnlyMemory&lt;byte&gt;</c> can send caller-owned memory
    /// without copying it into a <c>ByteArrayContent</c> (or an array at
    /// all). Multipart binary parts keep their stream overloads; a base64
    /// JSON string body is not raw bytes and is excluded by the media type.
    /// </summary>
    public static bool ShouldGenerateReadOnlyMemoryRequestMethod(EndPoint endPoint)
    {
        return !endPoint.IsMultipartFormData &&
               endPoint.RequestType.CSharpTypeWithoutNullability == "byte[]" &&
               (endPoint.RequestType.IsBinary ||
                endPoint.RequestMediaType == "application/octet-stream");
    }

    /// <summary>
    /// The JSON request body declares exactly one base64 payload as a
    /// direct, required property of the request model (detected with the
    /// same discipline as the response sink: properties, items,
    /// additionalProperties, allOf, and nullable unions are walked, and
    /// two or more leaves, a real union, a discriminator, a cycle, or
    /// excess depth declare nothing), so an overload can take that payload
    /// as <c>ReadOnlyMemory&lt;byte&gt;</c> in place of the
    /// <c>byte[]</c> property and splice it into the serialized body
    /// without materializing a payload array or the whole base64 string.
    /// The boundary is deliberate: a payload nested below a direct
    /// property, inside an array or map, or in an optional or nullable
    /// property generates nothing — an optional/nullable payload
    /// parameter would make calls omitting it ambiguous with the
    /// flattened byte[] overload, and a nested one cannot be replaced
    /// without cloning the model graph.
    /// The rest of the body is serialized exactly as the model overload
    /// serializes it, so converters, naming, and null handling for every
    /// other field are unchanged; only the payload slot is streamed.
    /// </summary>
    public static bool ShouldGenerateBase64JsonRequestMethod(EndPoint endPoint)
    {
        return endPoint.HasBase64RequestPayload &&
               !endPoint.IsMultipartFormData &&
               endPoint.RequestMediaType.IsJsonMimeType() &&
               !endPoint.RequestMediaType.IsSequentialJsonMimeType() &&
               !string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) &&
               !endPoint.RequestType.IsArray &&
               !endPoint.RequestType.IsEnum &&
               !endPoint.RequestType.IsBase64 &&
               !endPoint.RequestType.IsBinary &&
               !endPoint.RequestType.IsAnyOfLike &&
               !endPoint.RequestType.IsBaseClass &&
               endPoint.RequestType.CSharpTypeWithoutNullability is not "string" &&
               GetTransparentWrappedRequestType(endPoint) is null &&
               GetBase64RequestLeafParameter(endPoint) is not null;
    }

    private static MethodParameter? GetBase64RequestLeafParameter(EndPoint endPoint)
    {
        if (!endPoint.HasBase64RequestPayload)
        {
            return null;
        }

        foreach (var parameter in endPoint.Parameters)
        {
            if (parameter.Location is null &&
                parameter.Id == endPoint.Base64RequestPropertyId &&
                parameter.IsRequired &&
                !parameter.HasSchemaDefault &&
                !parameter.IsDeprecated &&
                !parameter.IsMultiPartFormDataFilename &&
                parameter.Type.IsBase64 &&
                parameter.Type.CSharpTypeWithoutNullability == "byte[]")
            {
                return parameter;
            }
        }

        return null;
    }

    private static string GenerateBase64PathLiteral(EndPoint endPoint)
    {
        var builder = new global::System.Text.StringBuilder();
        for (var i = 0; i < endPoint.Base64ResponsePath.Length; i++)
        {
            var segment = endPoint.Base64ResponsePath[i];
            builder.Append("\n            ");
            builder.Append(segment == "A"
                ? "null,"
                : segment.Substring(1).ToCSharpStringLiteral() + ",");
        }

        return builder.ToString();
    }

    private static string GetDestinationParameterName(EndPoint endPoint)
    {
        var name = "destination";
        while (endPoint.Parameters.Any(x => x.ParameterName == name))
        {
            name += "Buffer";
        }

        return name;
    }

    private static bool SupportsRequestRetry(
        EndPoint endPoint,
        MemoryRequestKind memoryKind = MemoryRequestKind.None,
        bool multipartStreamRequest = false)
    {
        // A multipart body built from borrowed memory or a sequence is
        // resendable exactly like a JSON or raw body: every attempt
        // rebuilds the content over the same memory. The stream pair and
        // the model overload keep the historical no-retry rule, because a
        // consumed stream cannot be resent.
        var resendableMultipart = memoryKind is MemoryRequestKind.MultipartMemory or
            MemoryRequestKind.MultipartSequence;
        return (!endPoint.IsMultipartFormData || resendableMultipart) &&
               !multipartStreamRequest &&
               !endPoint.RequestMediaType.IsSequentialJsonMimeType() &&
               !endPoint.Parameters.Any(IsRequestStreamParameter);
    }

    private static string GetResponseWrapperMethodName(EndPoint endPoint)
    {
        return $"{endPoint.NotAsyncMethodName}AsResponseAsync";
    }

    private static string GetStreamResponseMethodName(EndPoint endPoint)
    {
        return $"{endPoint.NotAsyncMethodName}AsStreamAsync";
    }

    private static string GetPollingMethodName(
        EndPoint endPoint,
        PollingOperation pollingOperation)
    {
        return $"{endPoint.NotAsyncMethodName}{pollingOperation.Name.ToPropertyName()}Async";
    }

    private static string GetLocationWaitCompanionMethodName(EndPoint endPoint)
    {
        return $"{endPoint.NotAsyncMethodName}WaitAsync";
    }

    private static string GetAutoPagingCompanionMethodName(EndPoint endPoint)
    {
        return $"{endPoint.NotAsyncMethodName}AutoPagingAsync";
    }

    private static string GenerateAutoPagingCompanion(
        EndPoint endPoint,
        bool isInterface = false)
    {
        if (!endPoint.HasPageableHelper)
        {
            return TrimmedLine;
        }

        var metadata = endPoint.PageableMetadata;
        var methodName = GetAutoPagingCompanionMethodName(endPoint);
        var itemType = metadata.ItemType.CSharpTypeWithoutNullability;
        var responseType = endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability;
        var namespacePrefix = $"global::{endPoint.Settings.Namespace}";

        if (metadata.Style == PageableStyle.NextUrl)
        {
            return GenerateNextUrlAutoPagingCompanion(endPoint, isInterface);
        }

        if (metadata.Style != PageableStyle.Offset &&
            metadata.Style != PageableStyle.Cursor)
        {
            return TrimmedLine;
        }

        var fixedParameters = endPoint.Parameters
            .Where(x => x.Location != null &&
                        !string.Equals(x.ParameterName, metadata.PageParameterName, StringComparison.Ordinal))
            .ToArray();
        var fixedRequiredParameters = fixedParameters
            .Where(static x => x.IsRequired && !x.HasSchemaDefault)
            .ToArray();
        var fixedOptionalParameters = fixedParameters
            .Where(static x => !x.IsRequired || x.HasSchemaDefault)
            .ToArray();
        var pageParameter = endPoint.Parameters
            .First(x => x.Location != null &&
                        string.Equals(x.ParameterName, metadata.PageParameterName, StringComparison.Ordinal));
        var hasRequestBody = !string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType);

        var fixedRequiredDecls = fixedRequiredParameters.Select(x => $@"
            {x.Type.CSharpType} {x.ParameterName},").Inject();
        var fixedOptionalDecls = fixedOptionalParameters.Select(x => $@"
            {x.Type.CSharpType} {x.ParameterName} = {x.ParameterDefaultValue},").Inject();
        var requestBodyDecl = hasRequestBody
            ? $@"
            {endPoint.RequestType.CSharpTypeWithoutNullability} request,"
            : TrimmedLine;

        var pagedArgPlaceholder = metadata.Style == PageableStyle.Offset
            ? "__page"
            : "__cursor";
        var underlyingArgs = new List<string>();
        foreach (var p in endPoint.Parameters.Where(static x => x.Location != null))
        {
            underlyingArgs.Add(string.Equals(p.ParameterName, metadata.PageParameterName, StringComparison.Ordinal)
                ? $"{p.ParameterName}: {pagedArgPlaceholder}"
                : $"{p.ParameterName}: {p.ParameterName}");
        }

        if (hasRequestBody)
        {
            underlyingArgs.Add("request: request");
        }

        underlyingArgs.Add("cancellationToken: __ct");
        var underlyingArgList = string.Join(",\n                    ", underlyingArgs);

        var initialParamType = metadata.Style == PageableStyle.Offset ? "int?" : "string?";
        var initialParamDoc = metadata.Style == PageableStyle.Offset
            ? "Initial page number to start enumerating from. Defaults to 1."
            : "Initial cursor to start enumerating from. Defaults to null (first page).";

        var offsetHasMoreExpression = metadata.HasMorePropertyIsNullable
            ? $"(__response.{metadata.HasMorePropertyName} ?? false)"
            : $"__response.{metadata.HasMorePropertyName}";
        var offsetHasMoreLine = !string.IsNullOrEmpty(metadata.HasMorePropertyName)
            ? $@"
                hasMore: static __response => __response is not null && {offsetHasMoreExpression},"
            : string.Empty;

        var pagerCall = metadata.Style == PageableStyle.Offset
            ? $@"            return {namespacePrefix}.AutoSDKPager.OffsetAsync<{responseType}, {itemType}>(
                fetchPage: (__page, __ct) => {endPoint.MethodName}(
                    {underlyingArgList}),
                extractItems: static __response => __response is null
                    ? null
                    : (global::System.Collections.Generic.IEnumerable<{itemType}>?)__response.{metadata.ItemsPropertyName},{offsetHasMoreLine}
                initialPage: {pageParameter.ParameterName} ?? 1,
                cancellationToken: cancellationToken);"
            : $@"            return {namespacePrefix}.AutoSDKPager.CursorAsync<{responseType}, {itemType}>(
                fetchPage: (__cursor, __ct) => {endPoint.MethodName}(
                    {underlyingArgList}),
                extractItems: static __response => __response is null
                    ? null
                    : (global::System.Collections.Generic.IEnumerable<{itemType}>?)__response.{metadata.ItemsPropertyName},
                extractNextCursor: static __response => __response is null ? null : __response.{metadata.NextCursorPropertyName},
                initialCursor: {pageParameter.ParameterName},
                cancellationToken: cancellationToken);";

        var body = isInterface
            ? ";"
            : $@"
        {{
{pagerCall}
        }}";

        return NormalizedString.Create($@"
        {$"Wraps {endPoint.MethodName} as an IAsyncEnumerable<{itemType}> that auto-pages over the response.".ClearForXml().ToXmlDocumentationSummary(level: 8)}
{fixedParameters.Select(x => $@"
        {x.Summary.ToXmlDocumentationForParam(x.ParameterName, level: 8)}").Inject()}{(hasRequestBody ? @"
        /// <param name=""request""></param>" : TrimmedLine)}
        /// <param name=""{pageParameter.ParameterName}"">{initialParamDoc}</param>
        /// <param name=""cancellationToken""></param>
        {(isInterface ? "" : "public ")}global::System.Collections.Generic.IAsyncEnumerable<{itemType}> {methodName}(
{fixedRequiredDecls}{requestBodyDecl}{fixedOptionalDecls}
            {initialParamType} {pageParameter.ParameterName} = null,
            global::System.Threading.CancellationToken cancellationToken = default){body}
");
    }

    private static string GenerateNextUrlAutoPagingCompanion(EndPoint endPoint, bool isInterface)
    {
        var metadata = endPoint.PageableMetadata;
        var itemType = metadata.ItemType.CSharpTypeWithoutNullability;
        var responseType = endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability;
        var namespacePrefix = $"global::{endPoint.Settings.Namespace}";
        var methodName = GetAutoPagingCompanionMethodName(endPoint);
        var parameters = endPoint.Parameters.Where(static x => x.Location != null).ToArray();
        var required = parameters.Where(static x => x.IsRequired && !x.HasSchemaDefault).ToArray();
        var optional = parameters.Where(static x => !x.IsRequired || x.HasSchemaDefault).ToArray();
        var hasRequestBody = !string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType);
        var requiredDecls = required.Select(x => $@"
            {x.Type.CSharpType} {x.ParameterName},").Inject();
        var optionalDecls = optional.Select(x => $@"
            {x.Type.CSharpType} {x.ParameterName} = {x.ParameterDefaultValue},").Inject();
        var requestBodyDecl = hasRequestBody
            ? $@"
            {endPoint.RequestType.CSharpTypeWithoutNullability} request,"
            : TrimmedLine;
        var underlyingArgs = parameters.Select(x => $"{x.ParameterName}: {x.ParameterName}").ToList();
        if (hasRequestBody)
        {
            underlyingArgs.Add("request: request");
        }
        underlyingArgs.Add($"requestOptions: {namespacePrefix}.AutoSDKPager.CreatePageRequestOptions(requestOptions, __nextUrl)");
        underlyingArgs.Add("cancellationToken: __ct");
        var underlyingArgList = string.Join(",\n                    ", underlyingArgs);
        var nextUrlExpression = string.IsNullOrEmpty(metadata.LinksPropertyName)
            ? $"__response.{metadata.NextCursorPropertyName}"
            : $"__response.{metadata.LinksPropertyName}?.{metadata.NextCursorPropertyName}";
        var pagerCall = $@"            return {namespacePrefix}.AutoSDKPager.NextUrlAsync<{responseType}, {itemType}>(
                fetchPage: (__nextUrl, __ct) => {endPoint.MethodName}(
                    {underlyingArgList}),
                extractItems: static __response => __response is null
                    ? null
                    : (global::System.Collections.Generic.IEnumerable<{itemType}>?)__response.{metadata.ItemsPropertyName},
                extractNextUrl: static __response => __response is null ? null : {nextUrlExpression},
                baseAddress: {namespacePrefix}.AutoSDKPager.GetPaginationBaseAddress(HttpClient.BaseAddress, ""{EscapeCSharpStringLiteral(endPoint.BaseUrl)}""),
                cancellationToken: cancellationToken);";
        var body = isInterface ? ";" : $@"
        {{
{pagerCall}
        }}";
        return NormalizedString.Create($@"
        {$"Wraps {endPoint.MethodName} as an IAsyncEnumerable<{itemType}> that follows the response's next-page URL.".ClearForXml().ToXmlDocumentationSummary(level: 8)}
{parameters.Select(x => $@"
        {x.Summary.ToXmlDocumentationForParam(x.ParameterName, level: 8)}").Inject()}{(hasRequestBody ? @"
        /// <param name=""request""></param>" : TrimmedLine)}
        /// <param name=""requestOptions"">Options forwarded to every page request.</param>
        /// <param name=""cancellationToken""></param>
        {(isInterface ? "" : "public ")}global::System.Collections.Generic.IAsyncEnumerable<{itemType}> {methodName}(
{requiredDecls}{requestBodyDecl}{optionalDecls}
            {namespacePrefix}.AutoSDKRequestOptions? requestOptions = null,
            global::System.Threading.CancellationToken cancellationToken = default){body}
");
    }

    private static string GenerateLocationWaitCompanion(
        EndPoint endPoint,
        bool isInterface = false)
    {
        if (!endPoint.HasLocationWaitCompanion)
        {
            return TrimmedLine;
        }

        var companion = endPoint.LocationWaitCompanion;
        var methodName = GetLocationWaitCompanionMethodName(endPoint);
        var hasReturnBody = !string.IsNullOrWhiteSpace(companion.SiblingReturnType.CSharpType);
        var returnTaskType = hasReturnBody
            ? $"global::System.Threading.Tasks.Task<{companion.SiblingReturnType.CSharpTypeWithoutNullability}>"
            : "global::System.Threading.Tasks.Task";
        var namespacePrefix = $"global::{endPoint.Settings.Namespace}";
        var responseWrapperMethod = GetResponseWrapperMethodName(endPoint);

        var parameterDocumentation = endPoint.Parameters
            .Where(static x => x.Location != null)
            .Select(x => $@"
        {x.Summary.ToXmlDocumentationForParam(x.ParameterName, level: 8)}")
            .Inject();

        var requiredParameters = endPoint.Parameters
            .Where(static x => x is { Location: not null, IsRequired: true } && !x.HasSchemaDefault)
            .Select(x => $@"
            {x.Type.CSharpType} {x.ParameterName},")
            .Inject();

        var optionalParameters = endPoint.Parameters
            .Where(static x => x is { Location: not null } && (!x.IsRequired || x.HasSchemaDefault))
            .Select(x => $@"
            {x.Type.CSharpType} {x.ParameterName} = {x.ParameterDefaultValue},")
            .Inject();

        var hasRequestBody = !string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType);
        var requestBodyParameter = hasRequestBody
            ? $@"
            {endPoint.RequestType.CSharpTypeWithoutNullability} request,"
            : TrimmedLine;

        var body = isInterface
            ? ";"
            : $@"
        {{
            var __createdResponse = await {responseWrapperMethod}(
{GenerateMethodInvocationArguments(endPoint)}
            ).ConfigureAwait(false);

            global::System.Collections.Generic.IEnumerable<string>? __locationValues = null;
            _ = __createdResponse.Headers != null &&
                __createdResponse.Headers.TryGetValue(""Location"", out __locationValues);
            var __resourceId = {namespacePrefix}.AutoSDKPollingSupport.ExtractIdFromLocationHeader(__locationValues);
            if (string.IsNullOrEmpty(__resourceId))
            {{
                throw new {namespacePrefix}.AutoSDKPollingException(
                    message: $""Expected a Location header on the response from '{endPoint.MethodName}', but none was found."",
                    response: __createdResponse);
            }}

            return await {companion.SiblingPollingMethodName}(
                {companion.SiblingIdParameterName}: __resourceId,
                pollingOptions: pollingOptions,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }}";

        return NormalizedString.Create($@"
        {$"Calls {endPoint.MethodName}, extracts the resource id from the response Location header, and polls the sibling {companion.SiblingMethodName} until it reaches a terminal status.".ToXmlDocumentationSummary(level: 8)}
{parameterDocumentation}{(hasRequestBody ? @"
        /// <param name=""request""></param>" : TrimmedLine)}
        /// <param name=""pollingOptions"">Overrides the generated polling delay, interval, and attempt limit for the sibling helper.</param>
        /// <param name=""requestOptions"">Per-request overrides applied to both the create call and each poll attempt.</param>
        /// <param name=""cancellationToken"">The token to cancel the workflow with.</param>
        /// <exception cref=""global::{endPoint.Settings.Namespace}.AutoSDKPollingException""></exception>
        {(isInterface ? "" : "public async ")}{returnTaskType} {methodName}(
{requiredParameters}{requestBodyParameter}{optionalParameters}
            global::{endPoint.Settings.Namespace}.AutoSDKPollingOptions? pollingOptions = default,
            global::{endPoint.Settings.Namespace}.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default){body}
");
    }

    private static bool SupportsPollingOperation(
        EndPoint endPoint,
        PollingOperation pollingOperation)
    {
        if (string.IsNullOrWhiteSpace(pollingOperation.Name) ||
            pollingOperation.SuccessCriteria.IsEmpty ||
            endPoint.RawStream ||
            endPoint.EnumerableStream)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType))
        {
            return true;
        }

        return !pollingOperation.SuccessCriteria.Any(static x => x.ContextType == PollingCriterionContextType.ResponseBody) &&
               !pollingOperation.FailureCriteria.Any(static x => x.ContextType == PollingCriterionContextType.ResponseBody);
    }

    private static void AppendPollingMethods(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool isInterface = false)
    {
        var methodCount = 0;
        for (var index = 0; index < endPoint.PollingOperations.Length; index++)
        {
            if (SupportsPollingOperation(endPoint, endPoint.PollingOperations[index]))
            {
                methodCount++;
            }
        }

        if (methodCount == 0)
        {
            builder.Append(TrimmedLine);
            return;
        }

        var methodIndex = 0;
        for (var index = 0; index < endPoint.PollingOperations.Length; index++)
        {
            var pollingOperation = endPoint.PollingOperations[index];
            if (!SupportsPollingOperation(endPoint, pollingOperation))
            {
                continue;
            }

            var method = GeneratePollingMethod(endPoint, pollingOperation, isInterface);
            var start = 0;
            if (methodIndex == 0)
            {
                while (start < method.Length && method[start] is '\r' or '\n')
                {
                    start++;
                }
            }

            var end = method.Length;
            if (methodIndex == methodCount - 1)
            {
                while (end > start && method[end - 1] is '\r' or '\n')
                {
                    end--;
                }
            }

            builder.Append(method, start, end - start);
            methodIndex++;
        }
    }

    private static string GeneratePollingMethod(
        EndPoint endPoint,
        PollingOperation pollingOperation,
        bool isInterface = false)
    {
        var methodName = GetPollingMethodName(endPoint, pollingOperation);
        var hasBody = !string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType);
        var bodyReturnType = hasBody
            ? $"global::System.Threading.Tasks.Task<{endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability}>"
            : "global::System.Threading.Tasks.Task";
        var successExpression = GeneratePollingCriteriaExpression(endPoint, pollingOperation.SuccessCriteria, "__pollingResponse");
        var failureExpression = GeneratePollingCriteriaExpression(endPoint, pollingOperation.FailureCriteria, "__pollingResponse");
        var body = isInterface
            ? ";"
            : $@"
        {{
{GenerateOperationJsonSerializerContext(endPoint)}
            var __pollingOptions = global::{endPoint.Settings.Namespace}.AutoSDKPollingSupport.ResolvePollingOptions(
                pollingOptions: pollingOptions,
                defaultInitialDelay: global::System.TimeSpan.FromSeconds({pollingOperation.DelaySeconds}),
                defaultInterval: global::System.TimeSpan.FromSeconds({pollingOperation.IntervalSeconds}),
                defaultMaxAttempts: {pollingOperation.LimitCount});
            global::{endPoint.Settings.Namespace}.AutoSDKHttpResponse? __lastResponse = null;

            if (__pollingOptions.InitialDelay > global::System.TimeSpan.Zero)
            {{
                await global::{endPoint.Settings.Namespace}.AutoSDKPollingSupport.DelayAsync(
                    delay: __pollingOptions.InitialDelay,
                    cancellationToken: cancellationToken).ConfigureAwait(false);
            }}

            for (var __pollAttempt = 1; __pollAttempt <= __pollingOptions.MaxAttempts; __pollAttempt++)
            {{
                var __pollingResponse = await {GetResponseWrapperMethodName(endPoint)}(
{GenerateMethodInvocationArguments(endPoint)}
                ).ConfigureAwait(false);
                __lastResponse = __pollingResponse;

{(!pollingOperation.FailureCriteria.IsEmpty ? $@"                if ({failureExpression})
                {{
                    throw new global::{endPoint.Settings.Namespace}.AutoSDKPollingException(
                        message: $""Polling helper '{methodName}' matched a configured failure criterion on attempt {{__pollAttempt}}."",
                        response: __pollingResponse);
                }}
" : TrimmedLine)}
                if ({successExpression})
                {{
{(hasBody ? "                    return __pollingResponse.Body;" : "                    return;")}
                }}

                if (__pollAttempt == __pollingOptions.MaxAttempts)
                {{
                    break;
                }}

                await global::{endPoint.Settings.Namespace}.AutoSDKPollingSupport.DelayAsync(
                    delay: __pollingOptions.Interval,
                    cancellationToken: cancellationToken).ConfigureAwait(false);
            }}

            throw new global::{endPoint.Settings.Namespace}.AutoSDKPollingException(
                message: $""Polling helper '{methodName}' did not satisfy its success criteria after {{__pollingOptions.MaxAttempts}} attempts."",
                response: __lastResponse);
        }}";

        return NormalizedString.Create($@"
        {"Polls the endpoint until the configured polling criteria are satisfied.".ToXmlDocumentationSummary(level: 8)}
{endPoint.Parameters.Where(x => x.Location != null).Select(x => $@"
        {x.Summary.ToXmlDocumentationForParam(x.ParameterName, level: 8)}").Inject()}
{(string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) ? TrimmedLine : @"
        /// <param name=""request""></param>")}
        /// <param name=""pollingOptions"">Overrides the generated polling delay, interval, and attempt limit.</param>
        /// <param name=""requestOptions"">Per-request overrides applied to each poll attempt.</param>
        /// <param name=""cancellationToken"">The token to cancel the polling operation with</param>
        /// <exception cref=""global::{endPoint.Settings.Namespace}.AutoSDKPollingException""></exception>
        {(isInterface ? "" : "public async ")}{bodyReturnType} {methodName}(
{endPoint.Parameters.Where(x => x is { Location: not null, IsRequired: true } && !x.HasSchemaDefault).Select(x => $@"
            {x.Type.CSharpType} {x.ParameterName},").Inject()}
{(string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) ? TrimmedLine : $@"
            {endPoint.RequestType.CSharpTypeWithoutNullability} request,")}
{endPoint.Parameters.Where(x => x is { Location: not null } && (!x.IsRequired || x.HasSchemaDefault)).Select(x => $@"
            {x.Type.CSharpType} {x.ParameterName} = {x.ParameterDefaultValue},").Inject()}
            global::{endPoint.Settings.Namespace}.AutoSDKPollingOptions? pollingOptions = default,
            global::{endPoint.Settings.Namespace}.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default){body}
");
    }

    private static string GeneratePollingCriteriaExpression(
        EndPoint endPoint,
        EquatableArray<PollingCriterion> criteria,
        string responseVariableName)
    {
        return criteria.IsEmpty
            ? "false"
            : string.Join(
                " && ",
                criteria.Select(x => GeneratePollingCriterionExpression(endPoint, x, responseVariableName)));
    }

    private static string GeneratePollingCriterionExpression(
        EndPoint endPoint,
        PollingCriterion criterion,
        string responseVariableName)
    {
        var contextArgument = endPoint.Settings.JsonSerializerType == global::AutoSDK.Serialization.Json.JsonSerializerType.SystemTextJson &&
                              !string.IsNullOrWhiteSpace(endPoint.Settings.JsonSerializerContext)
            ? ",\n                    jsonSerializerContext: JsonSerializerContext"
            : string.Empty;
        return criterion switch
        {
            { Type: PollingCriterionType.Simple, ContextType: PollingCriterionContextType.StatusCode } => $@"global::{endPoint.Settings.Namespace}.AutoSDKPollingSupport.MatchesStatusCode(
                    statusCode: {responseVariableName}.StatusCode,
                    @operator: {criterion.Operator.ToCSharpStringLiteral()},
                    expectedValue: {criterion.ExpectedValue.ToCSharpStringLiteral()})",
            { Type: PollingCriterionType.Regex, ContextType: PollingCriterionContextType.StatusCode } => $@"global::{endPoint.Settings.Namespace}.AutoSDKPollingSupport.MatchesRegexValue(
                    value: global::{endPoint.Settings.Namespace}.AutoSDKPollingSupport.GetStatusCodeValue({responseVariableName}.StatusCode),
                    pattern: {criterion.Pattern.ToCSharpStringLiteral()})",
            { Type: PollingCriterionType.Simple, ContextType: PollingCriterionContextType.ResponseBody } => $@"global::{endPoint.Settings.Namespace}.AutoSDKPollingSupport.MatchesSimpleCondition(
                    body: {responseVariableName}{(string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType) ? string.Empty : ".Body")},
                    jsonPointer: {criterion.JsonPointer.ToCSharpStringLiteral()},
                    @operator: {criterion.Operator.ToCSharpStringLiteral()},
                    expectedValue: {criterion.ExpectedValue.ToCSharpStringLiteral()}{contextArgument})",
            { Type: PollingCriterionType.Regex, ContextType: PollingCriterionContextType.ResponseBody } => $@"global::{endPoint.Settings.Namespace}.AutoSDKPollingSupport.MatchesRegexCondition(
                    body: {responseVariableName}{(string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType) ? string.Empty : ".Body")},
                    jsonPointer: {criterion.JsonPointer.ToCSharpStringLiteral()},
                    pattern: {criterion.Pattern.ToCSharpStringLiteral()}{contextArgument})",
            _ => "false",
        };
    }

    private static string GetSendExpression(
        EndPoint endPoint,
        string requestVariableName,
        string cancellationTokenVariableName,
        bool forceResponseHeadersRead = false)
    {
        var hasOAuth2Authorization = endPoint.Authorizations.Any(static x => x.Type is SecuritySchemeType.OAuth2);
        var fallbackCompletionOption = $"global::System.Net.Http.HttpCompletionOption.{(forceResponseHeadersRead || endPoint.Stream
            ? nameof(HttpCompletionOption.ResponseHeadersRead)
            : nameof(HttpCompletionOption.ResponseContentRead))}";
        var completionOption = $"global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: {fallbackCompletionOption})";

        return hasOAuth2Authorization
            ? $@"{OAuth2TypeReference(endPoint.Settings, "AutoSDKOAuth2Helpers")}.SendAsync(
                httpClient: HttpClient,
                request: {requestVariableName},
                completionOption: {completionOption},
                authorizations: __authorizations,
                oAuth2Coordinator: AutoSDKOAuth2State,
                cancellationToken: {cancellationTokenVariableName})"
            : $@"HttpClient.SendAsync(
                request: {requestVariableName},
                completionOption: {completionOption},
                cancellationToken: {cancellationTokenVariableName})";
    }

    internal readonly struct HookInvocationContext
    {
        internal HookInvocationContext(
            string @namespace,
            string operationIdExpression,
            string methodNameExpression,
            string pathTemplateExpression,
            string httpMethodExpression)
        {
            Namespace = @namespace;
            OperationIdExpression = operationIdExpression;
            MethodNameExpression = methodNameExpression;
            PathTemplateExpression = pathTemplateExpression;
            HttpMethodExpression = httpMethodExpression;
        }

        internal string Namespace { get; }
        internal string OperationIdExpression { get; }
        internal string MethodNameExpression { get; }
        internal string PathTemplateExpression { get; }
        internal string HttpMethodExpression { get; }
    }

    internal readonly struct HookInvocation
    {
        internal HookInvocation(
            HookInvocationContext context,
            string helperMethodName,
            string requestVariableName,
            string responseExpression,
            string exceptionExpression,
            string attemptExpression,
            string maxAttemptsExpression,
            string willRetryExpression,
            string cancellationTokenVariableName,
            string retryDelayExpression,
            string retryReasonExpression)
        {
            Context = context;
            HelperMethodName = helperMethodName;
            RequestVariableName = requestVariableName;
            ResponseExpression = responseExpression;
            ExceptionExpression = exceptionExpression;
            AttemptExpression = attemptExpression;
            MaxAttemptsExpression = maxAttemptsExpression;
            WillRetryExpression = willRetryExpression;
            CancellationTokenVariableName = cancellationTokenVariableName;
            RetryDelayExpression = retryDelayExpression;
            RetryReasonExpression = retryReasonExpression;
        }

        internal HookInvocationContext Context { get; }
        internal string HelperMethodName { get; }
        internal string RequestVariableName { get; }
        internal string ResponseExpression { get; }
        internal string ExceptionExpression { get; }
        internal string AttemptExpression { get; }
        internal string MaxAttemptsExpression { get; }
        internal string WillRetryExpression { get; }
        internal string CancellationTokenVariableName { get; }
        internal string RetryDelayExpression { get; }
        internal string RetryReasonExpression { get; }

        internal void AppendTo(PooledStringBuilder builder)
        {
            builder.Append($@"await global::{Context.Namespace}.AutoSDKRequestOptionsSupport.{HelperMethodName}Async(
                            clientOptions: Options,
                            context: global::{Context.Namespace}.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: {Context.OperationIdExpression},
                                methodName: {Context.MethodNameExpression},
                                pathTemplate: {Context.PathTemplateExpression},
                                httpMethod: {Context.HttpMethodExpression},
                                baseUri: BaseUri,
                                request: {RequestVariableName} ?? throw new global::System.InvalidOperationException(""The HTTP request was not created before invoking a request hook.""),
                                response: {ResponseExpression},
                                exception: {ExceptionExpression},
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: {AttemptExpression},
                                maxAttempts: {MaxAttemptsExpression},
                                willRetry: {WillRetryExpression},
                                retryDelay: {RetryDelayExpression},
                                retryReason: {RetryReasonExpression},
                                cancellationToken: {CancellationTokenVariableName})).ConfigureAwait(false);");
        }
    }

    private static HookInvocation GenerateHookInvocation(
        HookInvocationContext context,
        string helperMethodName,
        string requestVariableName,
        string responseExpression,
        string exceptionExpression,
        string attemptExpression,
        string maxAttemptsExpression,
        string willRetryExpression,
        string cancellationTokenVariableName,
        string retryDelayExpression = "null",
        string retryReasonExpression = "global::System.String.Empty")
    {
        return new HookInvocation(
            context,
            helperMethodName,
            requestVariableName,
            responseExpression,
            exceptionExpression,
            attemptExpression,
            maxAttemptsExpression,
            willRetryExpression,
            cancellationTokenVariableName,
            retryDelayExpression,
            retryReasonExpression);
    }

    private static string GetSuccessResponseBodyType(EndPoint endPoint)
    {
        if (string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType))
        {
            return string.Empty;
        }

        return endPoint.RawStream
            ? "global::System.IO.Stream"
            : endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability;
    }

    private static string GetResponseWrapperType(EndPoint endPoint)
    {
        var bodyType = GetSuccessResponseBodyType(endPoint);
        return string.IsNullOrWhiteSpace(bodyType)
            ? $"global::{endPoint.Settings.Namespace}.AutoSDKHttpResponse"
            : $"global::{endPoint.Settings.Namespace}.AutoSDKHttpResponse<{bodyType}>";
    }

    private static string GeneratePrepareRequestParameterArgument(MethodParameter parameter)
    {
        // The generated method signature already carries the parameter's nullable contract.
        return parameter.ParameterName;
    }

    private static void AppendMethodInvocationArguments(
        PooledStringBuilder builder,
        EndPoint endPoint)
    {
        var hasArguments = false;

        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter is { Location: not null, IsRequired: true } && !parameter.HasSchemaDefault)
            {
                if (hasArguments)
                {
                    builder.Append('\n');
                }
                builder.Append($"                {parameter.ParameterName}: {parameter.ParameterName},");
                hasArguments = true;
            }
        }

        if (!string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType))
        {
            builder.Append(hasArguments ? "\n\n" : "\n");
            builder.Append("                request: request,");
            hasArguments = true;
        }

        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter.Location is not null && (!parameter.IsRequired || parameter.HasSchemaDefault))
            {
                if (hasArguments)
                {
                    builder.Append('\n');
                }
                builder.Append($"                {parameter.ParameterName}: {parameter.ParameterName},");
                hasArguments = true;
            }
        }

        if (hasArguments)
        {
            builder.Append('\n');
        }
        builder.Append(@"                requestOptions: requestOptions,
                cancellationToken: cancellationToken");
    }

    private static void AppendLocationMethodInvocationArguments(
        PooledStringBuilder builder,
        EndPoint endPoint)
    {
        var hasArguments = false;
        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter.Location is null)
            {
                continue;
            }
            if (hasArguments)
            {
                builder.Append('\n');
            }
            builder.Append($"                {parameter.ParameterName}: {parameter.ParameterName},");
            hasArguments = true;
        }
        if (!hasArguments)
        {
            builder.Append(TrimmedLine);
        }
    }

    private static string GenerateMethodInvocationArguments(EndPoint endPoint)
    {
        using var builder = new PooledStringBuilder(Math.Max(256, endPoint.Parameters.Length * 96));
        AppendMethodInvocationArguments(builder, endPoint);
        return builder.ToString();
    }

    private static void AppendMethodParameterDeclarations(
        PooledStringBuilder builder,
        EndPoint endPoint,
        string? requestTypeOverride = null,
        string? destinationParameterName = null)
    {
        var hasParameters = false;
        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter is { Location: not null, IsRequired: true } && !parameter.HasSchemaDefault)
            {
                if (hasParameters)
                {
                    builder.Append('\n');
                }
                builder.Append($"            {parameter.Type.CSharpType} {parameter.ParameterName},");
                hasParameters = true;
            }
        }

        if (!string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType))
        {
            builder.Append(hasParameters ? "\n\n" : "\n");
            builder.Append($"            {requestTypeOverride ?? endPoint.RequestType.CSharpTypeWithoutNullability} request,");
            hasParameters = true;
        }

        if (destinationParameterName is not null)
        {
            builder.Append(hasParameters ? "\n" : "\n");
            builder.Append($"            global::System.Buffers.IBufferWriter<byte> {destinationParameterName},");
            hasParameters = true;
        }

        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter.Location is not null && (!parameter.IsRequired || parameter.HasSchemaDefault))
            {
                if (hasParameters)
                {
                    builder.Append('\n');
                }
                builder.Append($"            {parameter.Type.CSharpType} {parameter.ParameterName} = {parameter.ParameterDefaultValue},");
                hasParameters = true;
            }
        }

        if (!hasParameters)
        {
            builder.Append(TrimmedLine);
        }
    }

    public static string GenerateMethod(
        EndPoint endPoint,
        bool isInterface = false,
        bool returnResponseWrapper = false,
        bool returnStreamResponse = false,
        bool multipartStreamRequest = false)
    {
        using var builder = new NormalizedPooledStringBuilder(8192);
        AppendMethodCore(
            builder,
            endPoint,
            isInterface,
            returnResponseWrapper,
            returnStreamResponse,
            multipartStreamRequest);
        return builder.ToString();
    }

    private static void AppendMethodVariants(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool isInterface = false,
        bool multipartStreamRequest = false)
    {
        AppendMethodCore(
            builder,
            endPoint,
            isInterface,
            multipartStreamRequest: multipartStreamRequest);
        builder.Append('\n');
        if (ShouldGenerateStreamResponseMethod(endPoint))
        {
            AppendMethodCore(
                builder,
                endPoint,
                isInterface,
                returnStreamResponse: true,
                multipartStreamRequest: multipartStreamRequest);
            builder.Append('\n');
            AppendMethodCore(
                builder,
                endPoint,
                isInterface,
                returnResponseWrapper: true,
                returnStreamResponse: true,
                multipartStreamRequest: multipartStreamRequest);
            if (!multipartStreamRequest)
            {
                builder.Append('\n');
                if (ShouldGenerateBase64SinkMethod(endPoint))
                {
                    AppendMethodCore(
                        builder,
                        endPoint,
                        isInterface,
                        base64SinkResponse: true);
                }
                else
                {
                    AppendBufferWriterMethod(builder, endPoint, isInterface);
                }
            }
        }
        else if (!multipartStreamRequest && ShouldGenerateBase64SinkMethod(endPoint))
        {
            AppendMethodCore(
                builder,
                endPoint,
                isInterface,
                base64SinkResponse: true);
        }
        else
        {
            builder.Append(TrimmedLine);
        }

        builder.Append('\n');
        if (ShouldGenerateResponseWrapperMethod(endPoint))
        {
            AppendMethodCore(
                builder,
                endPoint,
                isInterface,
                returnResponseWrapper: true,
                multipartStreamRequest: multipartStreamRequest);
        }
        else
        {
            builder.Append(TrimmedLine);
        }

        if (!multipartStreamRequest && ShouldGenerateReadOnlyMemoryRequestMethod(endPoint))
        {
            builder.Append('\n');
            AppendMethodCore(
                builder,
                endPoint,
                isInterface,
                memoryKind: MemoryRequestKind.Raw);
            // Combined variant: borrowed-memory upload in, buffer-writer
            // sink out, when the operation also has a WriteTo response.
            if (ShouldGenerateBase64SinkMethod(endPoint))
            {
                builder.Append('\n');
                AppendMethodCore(
                    builder,
                    endPoint,
                    isInterface,
                    base64SinkResponse: true,
                    memoryKind: MemoryRequestKind.Raw);
            }
            else if (ShouldGenerateStreamResponseMethod(endPoint))
            {
                builder.Append('\n');
                AppendMethodCore(
                    builder,
                    endPoint,
                    isInterface,
                    binarySinkResponse: true,
                    memoryKind: MemoryRequestKind.Raw);
            }
        }
    }


    private static void AppendBufferWriterMethod(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool isInterface = false)
    {
        // Additive sink variant of the AsStream method for binary (byte[]) success
        // responses: the body is copied chunk-wise into the caller-provided
        // IBufferWriter<byte> (a standard .NET contract, so a centralized rented
        // buffer in the consumer plugs in directly) instead of materializing a
        // payload byte[]. Returns the number of bytes written.
        var methodName = $"{endPoint.NotAsyncMethodName}WriteToAsync";
        builder.Append($"        {endPoint.Summary.ToXmlDocumentationSummary(level: 8)}");
        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter.Location is null)
            {
                continue;
            }
            builder.Append('\n');
            builder.Append($"        {parameter.Summary.ToXmlDocumentationForParam(parameter.ParameterName, level: 8)}");
        }
        if (!string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType))
        {
            builder.Append(@"
        /// <param name=""request""></param>");
        }
        builder.Append($@"
        /// <param name=""destination"">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name=""requestOptions"">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name=""cancellationToken"">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name=""destination""/>.</returns>
        /// <exception cref=""global::{endPoint.Settings.Namespace}.ApiException""></exception>
        {GenerateEndPointAttributes(endPoint)}
        {(isInterface ? "" : "public async ")}global::System.Threading.Tasks.Task<long> {methodName}(
");
        var hasParameters = false;
        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter is { Location: not null, IsRequired: true } && !parameter.HasSchemaDefault)
            {
                if (hasParameters)
                {
                    builder.Append('\n');
                }
                builder.Append($"            {parameter.Type.CSharpType} {parameter.ParameterName},");
                hasParameters = true;
            }
        }
        if (!string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType))
        {
            builder.Append(hasParameters ? "\n\n" : "\n");
            builder.Append($"            {endPoint.RequestType.CSharpTypeWithoutNullability} request,");
            hasParameters = true;
        }
        builder.Append(hasParameters ? "\n" : "\n");
        builder.Append("            global::System.Buffers.IBufferWriter<byte> destination,");
        for (var index = 0; index < endPoint.Parameters.Length; index++)
        {
            var parameter = endPoint.Parameters[index];
            if (parameter.Location is not null && (!parameter.IsRequired || parameter.HasSchemaDefault))
            {
                builder.Append('\n');
                builder.Append($"            {parameter.Type.CSharpType} {parameter.ParameterName} = {parameter.ParameterDefaultValue},");
            }
        }
        builder.Append($@"
            global::{endPoint.Settings.Namespace}.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default){(isInterface ? ";" : string.Empty)}");
        if (isInterface)
        {
            return;
        }
        builder.Append($@"
        {{
            destination = destination ?? throw new global::System.ArgumentNullException(nameof(destination));

            using var __stream = await {GetStreamResponseMethodName(endPoint)}(
");
        AppendMethodInvocationArguments(builder, endPoint);
        builder.Append(@"
            ).ConfigureAwait(false);

            long __written = 0;
            while (true)
            {
                var __memory = destination.GetMemory(8192);
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
                var __read = await __stream.ReadAsync(__memory, cancellationToken).ConfigureAwait(false);
#else
                var __rented = global::System.Buffers.ArrayPool<byte>.Shared.Rent(__memory.Length);
                int __read;
                try
                {
                    __read = await __stream.ReadAsync(__rented, 0, __memory.Length, cancellationToken).ConfigureAwait(false);
                    if (__read > 0)
                    {
                        new global::System.ReadOnlySpan<byte>(__rented, 0, __read).CopyTo(__memory.Span);
                    }
                }
                finally
                {
                    global::System.Buffers.ArrayPool<byte>.Shared.Return(__rented);
                }
#endif
                if (__read == 0)
                {
                    break;
                }

                destination.Advance(__read);
                __written += __read;
            }

            return __written;
        }");
    }

    private static string GenerateOperationJsonSerializerContext(EndPoint endPoint)
    {
        return string.IsNullOrWhiteSpace(endPoint.JsonSerializerContextOverride)
            ? TrimmedLine
            : $@"            var JsonSerializerContext = JsonSerializerContextProvider?.Value ??
                global::{endPoint.JsonSerializerContextOverride}.Default;";
    }

    private static void AppendMethodCore(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool isInterface = false,
        bool returnResponseWrapper = false,
        bool returnStreamResponse = false,
        bool multipartStreamRequest = false,
        bool base64SinkResponse = false,
        bool binarySinkResponse = false,
        MemoryRequestKind memoryKind = MemoryRequestKind.None)
    {
        var useMultipartStreamRequest = multipartStreamRequest && ShouldGenerateMultipartStreamMethods(endPoint);
        if (multipartStreamRequest && !useMultipartStreamRequest)
        {
            builder.Append(TrimmedLine);
            return;
        }

        var sinkResponse = base64SinkResponse || binarySinkResponse;
        var useFlattenedParameters = useMultipartStreamRequest || IsFlattenedMemoryRequest(memoryKind);
        var delegatesToResponseWrapper =
            !useFlattenedParameters &&
            !returnStreamResponse &&
            !returnResponseWrapper &&
            !sinkResponse &&
            memoryKind == MemoryRequestKind.None &&
            ShouldGenerateResponseWrapperMethod(endPoint);
        var requiresImplementationBody = !isInterface && !delegatesToResponseWrapper;
        var sendExpression = !requiresImplementationBody
            ? string.Empty
            : GetSendExpression(
                endPoint,
                "__httpRequest",
                "__effectiveCancellationToken",
                forceResponseHeadersRead: returnStreamResponse || sinkResponse || endPoint.HasHeterogeneousSuccessResponses);
        var methodReturnsResponseStream = endPoint.RawStream || returnStreamResponse;
        var transfersResponseOwnership = methodReturnsResponseStream || endPoint.HasHeterogeneousSuccessResponses;
        var taskType = sinkResponse
            ? "global::System.Threading.Tasks.Task<long>"
            : returnResponseWrapper
            ? returnStreamResponse
                ? $"global::System.Threading.Tasks.Task<global::{endPoint.Settings.Namespace}.AutoSDKHttpResponse<global::System.IO.Stream>>"
                : $"global::System.Threading.Tasks.Task<{GetResponseWrapperType(endPoint)}>"
            : methodReturnsResponseStream
            ? "global::System.Threading.Tasks.Task<global::System.IO.Stream>"
            : endPoint.EnumerableStream
            ? string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType)
                ? throw new InvalidOperationException($"Streamed responses must have a response type. OperationId: {endPoint.Id}.")
                : $"global::System.Collections.Generic.IAsyncEnumerable<{endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability}>"
            : string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType)
                ? "global::System.Threading.Tasks.Task"
                : $"global::System.Threading.Tasks.Task<{endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability}>";
        var methodName = sinkResponse
            ? $"{endPoint.NotAsyncMethodName}WriteToAsync"
            : returnStreamResponse
            ? returnResponseWrapper
                ? $"{endPoint.NotAsyncMethodName}AsStreamAsResponseAsync"
                : GetStreamResponseMethodName(endPoint)
            : returnResponseWrapper
            ? GetResponseWrapperMethodName(endPoint)
            : endPoint.MethodName;
        var cancellationTokenAttribute = endPoint.EnumerableStream && !isInterface
            ? "[global::System.Runtime.CompilerServices.EnumeratorCancellation] "
            : string.Empty;
        var flattenedParameters = useMultipartStreamRequest
            ? GetMultipartStreamMethodParameters(endPoint).ToArray()
            : memoryKind switch
            {
                MemoryRequestKind.MultipartMemory => GetMultipartMemoryMethodParameters(endPoint, sequence: false).ToArray(),
                MemoryRequestKind.MultipartSequence => GetMultipartMemoryMethodParameters(endPoint, sequence: true).ToArray(),
                MemoryRequestKind.Base64Json => GetBase64JsonMethodParameters(endPoint).ToArray(),
                _ => Array.Empty<MethodParameter>(),
            };
        builder.Append($"        {endPoint.Summary.ToXmlDocumentationSummary(level: 8)}");
        if (useFlattenedParameters)
        {
            for (var index = 0; index < flattenedParameters.Length; index++)
            {
                var parameter = flattenedParameters[index];
                builder.Append('\n');
                builder.Append($"        {parameter.Summary.ToXmlDocumentationForParam(parameter.ParameterName, level: 8)}");
            }
        }
        else
        {
            for (var index = 0; index < endPoint.Parameters.Length; index++)
            {
                var parameter = endPoint.Parameters[index];
                if (parameter.Location is null)
                {
                    continue;
                }
                builder.Append('\n');
                builder.Append($"        {parameter.Summary.ToXmlDocumentationForParam(parameter.ParameterName, level: 8)}");
            }
        }
        if (!useFlattenedParameters && !string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType))
        {
            builder.Append(memoryKind == MemoryRequestKind.Raw
                ? @"
        /// <param name=""request"">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>"
                : @"
        /// <param name=""request""></param>");
        }
        if (base64SinkResponse)
        {
            builder.Append($@"
        /// <param name=""{GetDestinationParameterName(endPoint)}"">The buffer writer the declared base64 payload is decoded into incrementally, without materializing the response model or a payload array. Array payloads concatenate in document order; a missing or null payload writes nothing. If the call fails after some payload was decoded, the destination may already contain a partial payload.</param>
        /// <returns>The number of payload bytes written to <paramref name=""{GetDestinationParameterName(endPoint)}""/>.</returns>");
        }
        if (binarySinkResponse)
        {
            builder.Append($@"
        /// <param name=""{GetDestinationParameterName(endPoint)}"">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name=""{GetDestinationParameterName(endPoint)}""/>.</returns>");
        }
        if (returnStreamResponse && returnResponseWrapper)
        {
            builder.Append(@"
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>");
        }
        builder.Append($@"
        /// <param name=""requestOptions"">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name=""cancellationToken"">The token to cancel the operation with</param>
        /// <exception cref=""global::{endPoint.Settings.Namespace}.ApiException""></exception>{(string.IsNullOrWhiteSpace(endPoint.Remarks) ? "" : $@"
        {endPoint.Remarks.ToXmlDocumentationRemarks(level: 8)}")}
        {GenerateEndPointAttributes(endPoint)}
        {(isInterface ? "" : "public async ")}{taskType} {methodName}(
");
        if (useFlattenedParameters)
        {
            builder.Append(GenerateMultipartStreamParameterDeclarations(
                flattenedParameters,
                destinationParameterName: sinkResponse
                    ? GetDestinationParameterName(endPoint)
                    : null));
        }
        else
        {
            AppendMethodParameterDeclarations(
                builder,
                endPoint,
                requestTypeOverride: memoryKind == MemoryRequestKind.Raw
                    ? "global::System.ReadOnlyMemory<byte>"
                    : null,
                destinationParameterName: sinkResponse
                    ? GetDestinationParameterName(endPoint)
                    : null);
        }
        builder.Append($@"
            global::{endPoint.Settings.Namespace}.AutoSDKRequestOptions? requestOptions = default,
            {cancellationTokenAttribute}global::System.Threading.CancellationToken cancellationToken = default){(isInterface ? ";" : string.Empty)}");

        if (isInterface)
        {
            return;
        }

        if (delegatesToResponseWrapper)
        {
            if (string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType))
            {
                builder.Append($@"
        {{
            await {GetResponseWrapperMethodName(endPoint)}(
");
                AppendMethodInvocationArguments(builder, endPoint);
                builder.Append(@"
            ).ConfigureAwait(false);
        }");
            }
            else
            {
                builder.Append($@"
        {{
            var __response = await {GetResponseWrapperMethodName(endPoint)}(
");
                AppendMethodInvocationArguments(builder, endPoint);
                builder.Append(@"
            ).ConfigureAwait(false);

            return __response.Body;
        }");
            }
            return;
        }

        var hookContext = new HookInvocationContext(
            endPoint.Settings.Namespace,
            endPoint.Id.ToCSharpStringLiteral(),
            endPoint.MethodName.ToCSharpStringLiteral(),
            endPoint.Path.ToCSharpStringLiteral(),
            endPoint.HttpMethod.Method.ToCSharpStringLiteral());
        var beforeRequestHook = GenerateHookInvocation(
            hookContext,
            helperMethodName: "OnBeforeRequest",
            requestVariableName: "__httpRequest",
            responseExpression: "null",
            exceptionExpression: "null",
            attemptExpression: "__attempt",
            maxAttemptsExpression: "__maxAttempts",
            willRetryExpression: "false",
            cancellationTokenVariableName: "__effectiveCancellationToken");
        var afterSuccessHook = GenerateHookInvocation(
            hookContext,
            helperMethodName: "OnAfterSuccess",
            requestVariableName: "__httpRequest",
            responseExpression: "__response",
            exceptionExpression: "null",
            attemptExpression: "__attemptNumber",
            maxAttemptsExpression: "__maxAttempts",
            willRetryExpression: "false",
            cancellationTokenVariableName: "__effectiveCancellationToken");
        var afterRetryableStatusHook = GenerateHookInvocation(
            hookContext,
            helperMethodName: "OnAfterError",
            requestVariableName: "__httpRequest",
            responseExpression: "__response",
            exceptionExpression: "null",
            attemptExpression: "__attempt",
            maxAttemptsExpression: "__maxAttempts",
            willRetryExpression: "true",
            cancellationTokenVariableName: "__effectiveCancellationToken",
            retryDelayExpression: "__retryDelay",
            retryReasonExpression: "\"status:\" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture)");
        var afterErrorStatusHook = GenerateHookInvocation(
            hookContext,
            helperMethodName: "OnAfterError",
            requestVariableName: "__httpRequest",
            responseExpression: "__response",
            exceptionExpression: "null",
            attemptExpression: "__attemptNumber",
            maxAttemptsExpression: "__maxAttempts",
            willRetryExpression: "false",
            cancellationTokenVariableName: "__effectiveCancellationToken");
        var afterExceptionHook = GenerateHookInvocation(
            hookContext,
            helperMethodName: "OnAfterError",
            requestVariableName: "__httpRequest",
            responseExpression: "null",
            exceptionExpression: "__exception",
            attemptExpression: "__attempt",
            maxAttemptsExpression: "__maxAttempts",
            willRetryExpression: "__willRetry",
            cancellationTokenVariableName: "__effectiveCancellationToken",
            retryDelayExpression: "__willRetry ? __retryDelay : (global::System.TimeSpan?)null",
            retryReasonExpression: "\"exception\"");

        builder.Append(@$"
        {{
{GenerateOperationJsonSerializerContext(endPoint)}
{(useFlattenedParameters
    ? GenerateFlattenedRequestInitialization(endPoint, memoryKind, useMultipartStreamRequest)
    : memoryKind == MemoryRequestKind.Raw ||
      string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) ||
      endPoint.RequestType.IsAnyOfLike ||
      endPoint.RequestType.IsValueType ? TrimmedLine : $@"{TrimmedLine}
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));
")}
{(sinkResponse ? $@"
            {GetDestinationParameterName(endPoint)} = {GetDestinationParameterName(endPoint)} ?? throw new global::System.ArgumentNullException(nameof({GetDestinationParameterName(endPoint)}));
" : TrimmedLine)}
{(useFlattenedParameters || memoryKind == MemoryRequestKind.Raw || string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) || endPoint.RequestType.IsAnyOfLike ? TrimmedLine : GeneratePinnedRequestCopy(endPoint, "request"))}
            PrepareArguments(
                client: HttpClient);
            Prepare{endPoint.NotAsyncMethodName}Arguments(
                httpClient: HttpClient{endPoint.Parameters
                    .Where(x => x.Location != null)
                    .Select(x => $@",
                {x.ParameterName}: {(x.Type.IsReferenceable ? "ref " : "")}{x.ParameterName}").Inject(emptyValue: "")}{(string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) ? "" : @",
                request: request")});
{(memoryKind == MemoryRequestKind.Base64Json ? GenerateBase64JsonSplice(endPoint) : TrimmedLine)}
{(!endPoint.AuthorizationRequirements.IsEmpty ? $@"

            var __authorizations = global::{endPoint.GlobalSettings.Namespace}.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_{endPoint.NotAsyncMethodName}SecurityRequirements,
                operationName: ""{endPoint.MethodName}"");" : TrimmedLine)}

{(endPoint.Settings.UsesNewtonsoftJson() ? endPoint.Parameters
    .Where(x => x is { Location: not null, Type.IsEnum: true, Type.IsAnyOfLike: false, Type.EnumValues.Length: > 0 })
    .Select(x => $@"
            var {x.ArgumentName} = {x.ParameterName} switch
            {{
{x.Type.Properties.Zip(x.Type.EnumValues, (property, value) => (Property: property, Value: value))
    .Select(y => string.IsNullOrWhiteSpace(y.Property) ? @"
                null => string.Empty," : $@"
                {x.Type.CSharpTypeWithoutNullability}.{y.Property} => ""{y.Value}"",").Inject()}
                _ => throw new global::System.NotImplementedException(""Enum value not implemented.""),
            }};").Inject() : TrimmedLine)}
            using var __timeoutCancellationTokenSource = global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: {(SupportsRequestRetry(endPoint, memoryKind, useMultipartStreamRequest) ? "true" : "false")});

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {{
{GeneratePathAndQueryCore(endPoint, authorizationVariableName: endPoint.AuthorizationRequirements.IsEmpty ? "Authorizations" : "__authorizations", indentationLevel: 4)}
{(endPoint.PageableMetadata.Style == PageableStyle.NextUrl ? $@"
                var __pageUrl = global::{endPoint.Settings.Namespace}.AutoSDKPager.ResolvePageUrl(
                    __path,
                    requestOptions,
                    global::{endPoint.Settings.Namespace}.AutoSDKPager.GetPaginationBaseAddress(HttpClient.BaseAddress, ""{EscapeCSharpStringLiteral(endPoint.BaseUrl)}""));
                if (__pageUrl is not null)
                {{
                    __path = __pageUrl;
                }}
                else
                {{" : TrimmedLine)}
                __path = global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
{(endPoint.PageableMetadata.Style == PageableStyle.NextUrl ? @"                }" : TrimmedLine)}
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: {GetHttpMethod(endPoint.HttpMethod)},
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
{           // Use HTTP/3.0 or HTTP/2.0 if available
            // https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-http3#httpclient-settings
    TrimmedLine}
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif
{(string.IsNullOrWhiteSpace(endPoint.AcceptMediaType) ? TrimmedLine : $@"
                __httpRequest.Headers.TryAddWithoutValidation(
                    ""Accept"",
                    ""{EscapeCSharpStringLiteral(endPoint.AcceptMediaType.NormalizeMimeType())}"");")}
{(RequiresCookieCollection(endPoint) ? @"
                var __cookies = new global::System.Collections.Generic.List<string>();" : TrimmedLine)}
{(endPoint.Authorizations.Any(x => x is
    { Type: SecuritySchemeType.ApiKey, In: ParameterLocation.Header } or
    { Type: SecuritySchemeType.ApiKey, In: ParameterLocation.Cookie } or
    { Type: SecuritySchemeType.Http } or
    { Type: SecuritySchemeType.OAuth2 } or
    { Type: SecuritySchemeType.OpenIdConnect }) ? @$"
            foreach (var __authorization in {(endPoint.AuthorizationRequirements.IsEmpty ? "Authorizations" : "__authorizations")})
            {{
                if (__authorization.Type == ""{SecuritySchemeType.Http:G}"" ||
                    __authorization.Type == ""{SecuritySchemeType.OAuth2:G}"" ||
                    __authorization.Type == ""{SecuritySchemeType.OpenIdConnect:G}"")
                {{
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }}
                else if (__authorization.Type == ""{SecuritySchemeType.ApiKey:G}"" &&
                         __authorization.Location == ""{ParameterLocation.Header:G}"")
                {{
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }}{(HasCookieAuthorizations(endPoint) ? @$"
                else if (__authorization.Type == ""{SecuritySchemeType.ApiKey:G}"" &&
                         __authorization.Location == ""{ParameterLocation.Cookie:G}"")
                {{
                    var __cookieValue = global::System.Uri.EscapeDataString(__authorization.Value);
                    __cookies.Add($""{{__authorization.Name}}={{__cookieValue}}"");
                }}" : TrimmedLine)}
            }}" : TrimmedLine)}
{(endPoint.Parameters.Any(x => x is { Location: ParameterLocation.Header }) ? "" : TrimmedLine)}
{endPoint.Parameters
    .Where(x => x is { Location: ParameterLocation.Header, IsRequired: true, IsIdempotencyHeader: false })
    .Select(x => $@"
                __httpRequest.Headers.TryAddWithoutValidation(""{x.Id}"", {GenerateHeaderValueExpression(x, required: true)});").Inject()}
{endPoint.Parameters
    .Where(x => x is { Location: ParameterLocation.Header, IsRequired: false, IsIdempotencyHeader: false })
    .Select(x => $@"
            if ({x.ParameterName} != default)
            {{
                __httpRequest.Headers.TryAddWithoutValidation(""{x.Id}"", {GenerateHeaderValueExpression(x, required: false)});
            }}").Inject()}
{GenerateIdempotencyHeaderHandling(endPoint)}
{(endPoint.Parameters.Any(x => x is { Location: ParameterLocation.Header }) ? "" : TrimmedLine)}
{GenerateCookieParameterHandling(endPoint).AddIndent(4)}
{GenerateCookieHeaderHandling(endPoint).AddIndent(4)}
 
{GenerateRequestDataCore(endPoint, multipartStreamRequest: useMultipartStreamRequest, indentationLevel: 4, memoryKind: memoryKind)}
                global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                Prepare{endPoint.NotAsyncMethodName}Request(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest{endPoint.Parameters
                    .Where(x => x.Location != null)
                    .Select(x => $@",
                    {x.ParameterName}: {GeneratePrepareRequestParameterArgument(x)}").Inject(emptyValue: "")}{(string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) ? "" : @",
                    request: request")});
{(endPoint.HasCallScopedSecurity ? $@"
                global::{endPoint.Settings.Namespace}.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);
" : "")}
                return __httpRequest;
            }}

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {{
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {{
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    {beforeRequestHook}
                    try
                    {{
                        __response = await {sendExpression}.ConfigureAwait(false);
                    }}
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {{
                        var __retryDelay = global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        {afterExceptionHook}
                        if (!__willRetry)
                        {{
                            throw;
                        }}

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }}

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {{
                        try
                        {{
                            await global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }}
                        catch
                        {{
                            __response.Dispose();
                            __response = null;
                            throw;
                        }}
                    }}

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {{
                        var __retryDelay = global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        {afterRetryableStatusHook}
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::{endPoint.Settings.Namespace}.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }}

                    break;
                }}

                if (__response == null)
                {{
                    throw new global::System.InvalidOperationException(""No response received."");
                }}
{(transfersResponseOwnership ? @"
                try
                {" : @"
                using (__response)
                {")}

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                Process{endPoint.NotAsyncMethodName}Response(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {{
                    {afterSuccessHook}
                }}
                else
                {{
                    {afterErrorStatusHook}
                }}");
        builder.Append('\n');
        AppendResponseCore(
            builder,
            endPoint,
            wrapSuccessResponse: returnResponseWrapper,
            returnStreamResponse: returnStreamResponse,
            cancellationTokenVariableName: "__effectiveCancellationToken",
            readResponseAsStringExpression: "__effectiveReadResponseAsString",
            indentationLevel: 4,
            base64SinkResponse: base64SinkResponse,
            binarySinkResponse: binarySinkResponse);
        builder.Append($@"
{(transfersResponseOwnership ? @"
                }
                catch
                {
                    __response.Dispose();
                    throw;
                }" : @"
                }")}
            }}
            finally
            {{
                __httpRequest?.Dispose();
            }}
        }}");
    }

    public static string SerializePropertyAsString(
        MethodParameter property)
    {
        var name = property.Location != null
            ? property.ParameterName
            : "request." + property.Name;
        if (property.Type.IsArray)
        {
            var subType = property.Type.SubTypes.First();
            var subTypeData = subType.Unbox<TypeData>();
            var arrayExpression = property.Type.CSharpTypeNullability
                ? name + "!"
                : name;
            return $"$\"[{{string.Join(\",\", global::System.Linq.Enumerable.Select({arrayExpression}, x => {GenerateSerializedArrayItemValueExpression(subTypeData, "x", property.Settings)}))}}]\"";
        }

        return GenerateSerializedValueExpression(
            type: property.Type,
            expression: name,
            isNullableLike: IsNullableLike(property.Type),
            settings: property.Settings);
    }

    private static string GenerateSerializedArrayItemValueExpression(
        TypeData type,
        string expression,
        EmitterSettings settings)
    {
        return GenerateSerializedValueExpression(
            type,
            expression,
            isNullableLike: false,
            settings);
    }

    private static string GenerateMultipartParameterContent(
        EndPoint endPoint,
        MethodParameter parameter,
        MultipartBinaryContentKind contentKind)
    {
        var flattenedBinary = contentKind != MultipartBinaryContentKind.ByteArray &&
                              IsMultipartBinaryParameter(parameter);
        var valueExpression = flattenedBinary
            ? parameter.ParameterName
            : $"request.{parameter.Name}";
        var add = (parameter.Type.AnyOfCount > 0 || parameter.Type.OneOfCount > 0) &&
                  !parameter.Type.SubTypes.IsEmpty
            ? GenerateMultipartUnionContent(parameter, valueExpression)
            : GenerateMultipartTypedContent(
                endPoint,
                parameter,
                parameter.Type,
                valueExpression,
                suffix: string.Empty,
                contentKind: flattenedBinary ? contentKind : MultipartBinaryContentKind.ByteArray,
                isTopLevelParameter: true);

        if (parameter.IsRequired)
        {
            return add + "\n";
        }

        // A nullable ReadOnlyMemory/ReadOnlySequence part has no !=
        // operator against default; omission is null.
        var optionalCondition = flattenedBinary &&
                                contentKind is MultipartBinaryContentKind.Memory or MultipartBinaryContentKind.Sequence &&
                                parameter.Type.IsBinary
            ? $"{valueExpression} is not null"
            : $"{valueExpression} != {parameter.ParameterDefaultValue}";
        return $@"
            if ({optionalCondition})
            {{
{add.AddIndent(1)}
            }}
";
    }

    private static bool RequiresMultipartUnionExpansion(TypeData type)
    {
        return (type.AnyOfCount > 0 || type.OneOfCount > 0) &&
               type.SubTypes.Any(static subType =>
               {
                   var value = subType.Unbox<TypeData>();
                   return value.IsBinary || value.IsArray;
               });
    }

    private static string GenerateMultipartUnionContent(
        MethodParameter parameter,
        string valueExpression)
    {
        var unionExpression = parameter.Type.CSharpTypeNullability
            ? $"({valueExpression}).GetValueOrDefault()"
            : valueExpression;
        var variants = parameter.Type.SubTypes
            .Select(static x => x.Unbox<TypeData>())
            .ToArray();

        return variants.Select((variant, index) =>
        {
            var variantNumber = index + 1;
            var variantName = index < parameter.UnionVariantNames.Length &&
                              !string.IsNullOrWhiteSpace(parameter.UnionVariantNames[index])
                ? parameter.UnionVariantNames[index]
                : $"Value{variantNumber}";
            var localName = $"__value{parameter.Name}{variantNumber}";
            var content = GenerateMultipartTypedContent(
                endPoint: default,
                parameter,
                variant,
                localName,
                suffix: variantNumber.ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                contentKind: MultipartBinaryContentKind.ByteArray,
                isTopLevelParameter: false);

            return $@"
            {(index == 0 ? "if" : "else if")} ({unionExpression}.TryPick{variantName}(out var {localName}))
            {{
{content.AddIndent(1)}
            }}";
        }).Inject();
    }

    private static string GenerateMultipartTypedContent(
        EndPoint endPoint,
        MethodParameter parameter,
        TypeData type,
        string valueExpression,
        string suffix,
        MultipartBinaryContentKind contentKind,
        bool isTopLevelParameter)
    {
        if (type.IsArray && !type.SubTypes.IsEmpty)
        {
            return GenerateMultipartArrayContent(
                endPoint,
                parameter,
                type.SubTypes[0].Unbox<TypeData>(),
                valueExpression,
                suffix,
                contentKind,
                isTopLevelParameter);
        }

        if (type.IsBinary)
        {
            string? suppliedFileNameExpression = null;
            if (isTopLevelParameter)
            {
                var filenamePropertyName = endPoint.Parameters
                    .Where(p => string.Equals(p.Name, parameter.Name + "name", StringComparison.OrdinalIgnoreCase))
                    .Select(static p => p.Name)
                    .FirstOrDefault() ?? (parameter.Name + "name");
                suppliedFileNameExpression = $"request.{filenamePropertyName}";
            }

            return GenerateMultipartBinaryPart(
                endPoint,
                parameter,
                valueExpression,
                suffix,
                contentKind,
                suppliedFileNameExpression,
                valueIsNullable: type.CSharpTypeNullability);
        }

        return GenerateMultipartStringPart(
            parameter,
            type,
            valueExpression,
            suffix,
            isNullableLike: IsNullableLike(type));
    }

    private static string GenerateMultipartArrayContent(
        EndPoint endPoint,
        MethodParameter parameter,
        TypeData itemType,
        string valueExpression,
        string suffix,
        MultipartBinaryContentKind contentKind,
        bool isTopLevelParameter)
    {
        var indexName = $"__i{parameter.Name}{suffix}";
        var collectionExpression = $"({valueExpression}!)";
        var itemExpression = $"{collectionExpression}[{indexName}]";
        string itemContent;
        if (itemType.IsBinary)
        {
            var suppliedFileNameExpression = contentKind != MultipartBinaryContentKind.ByteArray && isTopLevelParameter
                ? $"{parameter.ParameterName}FileNames != null && " +
                  $"{indexName} < {parameter.ParameterName}FileNames.Count && " +
                  $"{parameter.ParameterName}FileNames[{indexName}] != null " +
                  $"? {parameter.ParameterName}FileNames[{indexName}] : null"
                : null;
            itemContent = GenerateMultipartBinaryPart(
                endPoint,
                parameter,
                itemExpression,
                suffix + "Item",
                contentKind,
                suppliedFileNameExpression,
                defaultFileNameExpression: $"$\"file{{{indexName}}}.bin\"",
                valueIsNullable: false);
        }
        else
        {
            itemContent = GenerateMultipartStringPart(
                parameter,
                itemType,
                itemExpression,
                suffix + "Item",
                isNullableLike: !itemType.IsValueType && IsNullableLike(itemType));
        }

        return $@"
            for (var {indexName} = 0; {indexName} < {collectionExpression}.Count; {indexName}++)
            {{
{itemContent.AddIndent(1)}
            }}";
    }

    private static string GenerateMultipartBinaryPart(
        EndPoint endPoint,
        MethodParameter parameter,
        string valueExpression,
        string suffix,
        MultipartBinaryContentKind contentKind,
        string? suppliedFileNameExpression,
        string defaultFileNameExpression = "\"file.bin\"",
        bool valueIsNullable = true)
    {
        var contentName = $"__content{parameter.Name}{suffix}";
        var fileNameName = $"__fileName{parameter.Name}{suffix}";
        var fileNameExpression = string.IsNullOrWhiteSpace(suppliedFileNameExpression)
            ? defaultFileNameExpression
            : $"({suppliedFileNameExpression}) ?? {defaultFileNameExpression}";
        var contentConstructor = contentKind switch
        {
            MultipartBinaryContentKind.Stream =>
                $"new global::System.Net.Http.StreamContent({valueExpression})",
            MultipartBinaryContentKind.Memory => valueIsNullable
                ? $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlyMemoryContent({valueExpression} ?? global::System.ReadOnlyMemory<byte>.Empty)"
                : $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlyMemoryContent({valueExpression})",
            MultipartBinaryContentKind.Sequence => valueIsNullable
                ? $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlySequenceContent({valueExpression} ?? global::System.Buffers.ReadOnlySequence<byte>.Empty)"
                : $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlySequenceContent({valueExpression})",
            _ => $"new global::System.Net.Http.ByteArrayContent({valueExpression} ?? global::System.Array.Empty<byte>())",
        };
        var partName = $"\"{parameter.Id}\"".ToCSharpStringLiteral();

        return $@"
            var {fileNameName} = {fileNameExpression};
            var {contentName} = {contentConstructor};
{GenerateMultipartBinaryContentTypeAssignment(contentName, fileNameName, parameter.ContentType)}
            __httpRequestContent.Add(
                content: {contentName},
                name: {partName},
                fileName: $""\""{{{fileNameName}}}\"""");
            if ({contentName}.Headers.ContentDisposition != null)
            {{
                {contentName}.Headers.ContentDisposition.FileNameStar = null;
            }}";
    }

    private static string GenerateMultipartStringPart(
        MethodParameter parameter,
        TypeData type,
        string valueExpression,
        string suffix,
        bool isNullableLike)
    {
        var contentName = $"__content{parameter.Name}{suffix}";
        var serializedValueExpression = !type.IsValueType &&
                                        type.CSharpTypeWithoutNullability != "string"
            ? $"({valueExpression}!)"
            : valueExpression;
        var jsonSerializedValueExpression = type.IsValueType && isNullableLike
            ? $"({valueExpression}).GetValueOrDefault()"
            : serializedValueExpression;
        var serializedValue = type.AllOfCount > 0
            ? GenerateMultipartJsonSerializeExpression(jsonSerializedValueExpression, parameter.Settings)
            : GenerateSerializedValueExpression(
                type,
                serializedValueExpression,
                isNullableLike,
                parameter.Settings);
        var contentType = !string.IsNullOrWhiteSpace(parameter.ContentType)
            ? parameter.ContentType
            : !type.IsEnum && type.Properties.Length > 0
                ? "application/json"
                : null;
        // A free-form object (`object`, a dictionary) has no dedicated serializer and would be sent as its
        // ToString() - a type name - while the part claims to be JSON. Serialize it by its runtime type instead.
        if (contentType is { Length: > 0 } partMediaType && IsJsonMediaType(partMediaType) && UsesToStringSerialization(type))
        {
            serializedValue = GenerateMultipartJsonSerializeExpression(serializedValueExpression, parameter.Settings);
        }
        var contentTypeAssignment = string.IsNullOrWhiteSpace(contentType)
            ? TrimmedLine
            : $@"            {contentName}.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue({contentType!.ToCSharpStringLiteral()});";
        var partName = $"\"{parameter.Id}\"".ToCSharpStringLiteral();

        return NormalizedString.Create($@"
            var {contentName} = new global::System.Net.Http.StringContent({serializedValue});
{contentTypeAssignment}
            __httpRequestContent.Add(
                content: {contentName},
                name: {partName});");
    }

    /// <summary>
    /// True when <see cref="GenerateSerializedValueExpression(TypeData, string, bool, EmitterSettings)"/> has no
    /// serializer for the type and falls back to <c>ToString()</c>.
    /// </summary>
    private static bool UsesToStringSerialization(TypeData type) =>
        type.CSharpTypeWithoutNullability != "string" &&
        !type.IsEnum &&
        !type.IsAnyOfLike &&
        !type.IsDate &&
        !type.IsDateTime &&
        type.CSharpTypeWithoutNullability != "bool" &&
        !IsInvariantCultureFormattable(type) &&
        type.Properties.Length == 0;

    private static string GenerateMultipartJsonSerializeExpression(
        string valueExpression,
        EmitterSettings settings)
    {
        if (!settings.UsesSystemTextJson())
        {
            return $"global::Newtonsoft.Json.JsonConvert.SerializeObject({valueExpression}, JsonSerializerOptions)";
        }

        return settings.HasJsonSerializerContext()
            ? settings.UseCachedJsonMetadata
                ? $"global::System.Text.Json.JsonSerializer.Serialize({valueExpression}, JsonSerializerContext.Options.GetTypeInfo({valueExpression}.GetType()))"
                : $"global::System.Text.Json.JsonSerializer.Serialize({valueExpression}, {valueExpression}.GetType(), JsonSerializerContext)"
            : $"global::System.Text.Json.JsonSerializer.Serialize({valueExpression}, JsonSerializerOptions)";
    }

    private static string GenerateMultipartBinaryContentTypeAssignment(
        string contentVariableName,
        string? fileNameExpression,
        string? explicitContentType = null)
    {
        if (!string.IsNullOrWhiteSpace(explicitContentType))
        {
            return $@"            {contentVariableName}.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue({explicitContentType!.ToCSharpStringLiteral()});";
        }

        if (string.IsNullOrWhiteSpace(fileNameExpression))
        {
            return $@"            {contentVariableName}.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(""application/octet-stream"");";
        }

        return $@"            {contentVariableName}.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                {fileNameExpression} is null
                    ? ""application/octet-stream""
                    : (global::System.IO.Path.GetExtension({fileNameExpression}) ?? string.Empty).ToLowerInvariant() switch
                    {{
                        "".aac"" => ""audio/aac"",
                        "".flac"" => ""audio/flac"",
                        "".gif"" => ""image/gif"",
                        "".jpeg"" => ""image/jpeg"",
                        "".jpg"" => ""image/jpeg"",
                        "".json"" => ""application/json"",
                        "".m4a"" => ""audio/mp4"",
                        "".mp3"" => ""audio/mpeg"",
                        "".mp4"" => ""video/mp4"",
                        "".mpeg"" => ""audio/mpeg"",
                        "".mpga"" => ""audio/mpeg"",
                        "".oga"" => ""audio/ogg"",
                        "".ogg"" => ""audio/ogg"",
                        "".opus"" => ""audio/ogg"",
                        "".pdf"" => ""application/pdf"",
                        "".png"" => ""image/png"",
                        "".txt"" => ""text/plain"",
                        "".wav"" => ""audio/wav"",
                        "".weba"" => ""audio/webm"",
                        "".webm"" => ""video/webm"",
                        "".webp"" => ""image/webp"",
                        _ => ""application/octet-stream"",
                    }});";
    }

    private static string GenerateCookieParameterHandling(
        EndPoint endPoint)
    {
        var cookieParameters = endPoint.Parameters
            .Where(x => x.Location == ParameterLocation.Cookie)
            .ToArray();
        if (cookieParameters.Length == 0)
        {
            return TrimmedLine;
        }

        var builder = new System.Text.StringBuilder();
        foreach (var parameter in cookieParameters)
        {
            builder.AppendLine(GenerateCookieParameterHandling(parameter, endPoint.Settings));
        }

        return builder.ToString().RemoveBlankLinesWhereOnlyWhitespaces();
    }

    private static bool RequiresCookieCollection(EndPoint endPoint)
    {
        return endPoint.Parameters.Any(x => x.Location == ParameterLocation.Cookie) ||
               HasCookieAuthorizations(endPoint);
    }

    private static bool HasCookieAuthorizations(EndPoint endPoint)
    {
        return endPoint.Authorizations.Any(x => x is { Type: SecuritySchemeType.ApiKey, In: ParameterLocation.Cookie });
    }

    private static string GenerateCookieHeaderHandling(EndPoint endPoint)
    {
        return RequiresCookieCollection(endPoint)
            ? @"if (__cookies.Count > 0)
            {
                __httpRequest.Headers.TryAddWithoutValidation(""Cookie"", string.Join(""; "", __cookies));
            }"
            : TrimmedLine;
    }

    private static string GenerateCookieParameterHandling(
        MethodParameter parameter,
        Settings settings)
    {
        if (parameter.Properties.Length > 0)
        {
            var builder = new System.Text.StringBuilder();
            foreach (var property in parameter.Properties)
            {
                builder.AppendLine(GeneratePropertySegmentAppendStatements(
                    collectionName: "__cookies",
                    segmentName: property.Id,
                    accessExpression: GetParameterPropertyAccessExpression(parameter, property),
                    type: property.Type,
                    isNullableLike: IsParameterPropertyNullableLike(parameter, property),
                    urlEncode: false,
                    localNamePrefix: $"{parameter.ParameterName}_{property.Name}",
                    settings: settings));
            }

            return builder.ToString().RemoveBlankLinesWhereOnlyWhitespaces();
        }

        return GenerateSegmentAppendStatements(
            collectionName: "__cookies",
            segmentName: parameter.Id,
            accessExpression: parameter.ParameterName,
            type: parameter.Type,
            isNullableLike: IsNullableLike(parameter.Type),
            urlEncode: false,
            localNamePrefix: parameter.ParameterName,
            settings: settings);
    }

    private static string GenerateIdempotencyHeaderHandling(EndPoint endPoint)
    {
        var parameters = GetIdempotencyParameters(endPoint).ToArray();
        if (parameters.Length == 0)
        {
            return TrimmedLine;
        }

        return parameters
            .Select(x => $@"
            var __{x.ParameterName} = global::System.String.IsNullOrWhiteSpace({x.ParameterName})
                ? CreateIdempotencyKey()
                : {x.ParameterName};
            __httpRequest.Headers.TryAddWithoutValidation(""{x.Id}"", __{x.ParameterName});")
            .Inject()
            .RemoveBlankLinesWhereOnlyWhitespaces();
    }

    private static string GenerateQueryStringParameterHandling(
        EndPoint endPoint)
    {
        var queryStringParameters = endPoint.Parameters
            .Where(x => x.Location == ParameterLocation.QueryString)
            .ToArray();
        if (queryStringParameters.Length == 0)
        {
            return TrimmedLine;
        }

        var builder = new System.Text.StringBuilder();
        foreach (var parameter in queryStringParameters)
        {
            builder.AppendLine(GenerateQueryStringParameterHandling(endPoint, parameter));
        }

        return builder.ToString().RemoveBlankLinesWhereOnlyWhitespaces();
    }

    private static string GenerateQueryStringParameterHandling(
        EndPoint endPoint,
        MethodParameter parameter)
    {
        if (string.Equals(parameter.ContentType, "application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase) &&
            parameter.Properties.Length > 0)
        {
            var segmentsVariableName = $"__queryStringSegments_{parameter.ParameterName}";
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("            var " + segmentsVariableName + " = new global::System.Collections.Generic.List<string>();");
            foreach (var property in parameter.Properties)
            {
                builder.AppendLine(GeneratePropertySegmentAppendStatements(
                    collectionName: segmentsVariableName,
                    segmentName: property.Id,
                    accessExpression: GetParameterPropertyAccessExpression(parameter, property),
                    type: property.Type,
                    isNullableLike: IsParameterPropertyNullableLike(parameter, property),
                    urlEncode: true,
                    localNamePrefix: $"{parameter.ParameterName}_{property.Name}",
                    settings: endPoint.Settings));
            }

            builder.AppendLine(
                "            if (" + segmentsVariableName + @".Count > 0)
            {
                __pathBuilder = __pathBuilder.AddRawQueryString(string.Join(""&"", " + segmentsVariableName + @"));
            }");

            return builder.ToString().RemoveBlankLinesWhereOnlyWhitespaces();
        }

        var serializedValueExpression = GenerateStandaloneQueryStringValueExpression(endPoint, parameter);
        var code = $@"            var __queryStringValue_{parameter.ParameterName} = {serializedValueExpression};
            if (!string.IsNullOrWhiteSpace(__queryStringValue_{parameter.ParameterName}))
            {{
                __pathBuilder = __pathBuilder.AddRawQueryString(__queryStringValue_{parameter.ParameterName});
            }}";

        if (!IsNullableLike(parameter.Type))
        {
            return code.RemoveBlankLinesWhereOnlyWhitespaces();
        }

        return $@"            if ({parameter.ParameterName} is not null)
            {{
{code.AddIndent(1)}
            }}".RemoveBlankLinesWhereOnlyWhitespaces();
    }

    private static string GenerateStandaloneQueryStringValueExpression(
        EndPoint endPoint,
        MethodParameter parameter)
    {
        if (parameter.Type.CSharpTypeWithoutNullability == "string")
        {
            return string.Equals(parameter.ContentType, "application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase)
                ? parameter.ParameterName
                : $"global::System.Uri.EscapeDataString({parameter.ParameterName})";
        }

        if (string.Equals(parameter.ContentType, "application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
        {
            return GenerateSerializedValueExpression(
                type: parameter.Type,
                expression: parameter.ParameterName,
                isNullableLike: IsNullableLike(parameter.Type),
                settings: endPoint.Settings);
        }

        return $"global::System.Uri.EscapeDataString({GenerateJsonSerializeExpression(endPoint, parameter)})";
    }

    private static string GenerateJsonSerializeExpression(
        EndPoint endPoint,
        MethodParameter parameter)
    {
        return GenerateJsonSerializeExpression(
            type: parameter.Type,
            valueExpression: parameter.ParameterName,
            settings: endPoint.Settings);
    }

    private static string GenerateJsonSerializeExpression(
        TypeData type,
        string valueExpression,
        Settings settings)
    {
        return GenerateJsonSerializeExpression(
            type,
            valueExpression,
            settings.ToEmitterSettings());
    }

    private static string GenerateJsonSerializeExpression(
        TypeData type,
        string valueExpression,
        EmitterSettings settings)
    {
        if (!settings.UsesSystemTextJson())
        {
            return type.UsesGeneratedJsonHelpers
                ? $"{valueExpression}.ToJson(JsonSerializerOptions)"
                : $"global::Newtonsoft.Json.JsonConvert.SerializeObject({valueExpression}, JsonSerializerOptions)";
        }

        if (type.UsesGeneratedJsonHelpers)
        {
            return settings.HasJsonSerializerContext()
                ? $"{valueExpression}.ToJson(JsonSerializerContext)"
                : $"{valueExpression}.ToJson(JsonSerializerOptions)";
        }

        return settings.HasJsonSerializerContext()
            ? settings.UseCachedJsonMetadata
                ? $"global::System.Text.Json.JsonSerializer.Serialize({valueExpression}, JsonSerializerContext.Options.GetTypeInfo({valueExpression}.GetType()))"
                : $"global::System.Text.Json.JsonSerializer.Serialize({valueExpression}, {valueExpression}.GetType(), JsonSerializerContext)"
            : $"global::System.Text.Json.JsonSerializer.Serialize({valueExpression}, JsonSerializerOptions)";
    }

    private static string GeneratePropertySegmentAppendStatements(
        string collectionName,
        string segmentName,
        string accessExpression,
        TypeData type,
        bool isNullableLike,
        bool urlEncode,
        string localNamePrefix,
        Settings settings)
    {
        return GenerateSegmentAppendStatements(
            collectionName: collectionName,
            segmentName: segmentName,
            accessExpression: accessExpression,
            type: type,
            isNullableLike: isNullableLike,
            urlEncode: urlEncode,
            localNamePrefix: localNamePrefix,
            settings: settings);
    }

    private static string GenerateSegmentAppendStatements(
        string collectionName,
        string segmentName,
        string accessExpression,
        TypeData type,
        bool isNullableLike,
        bool urlEncode,
        string localNamePrefix,
        Settings settings)
    {
        if (type.IsArray &&
            !type.SubTypes.IsEmpty)
        {
            var itemType = type.SubTypes[0].Unbox<TypeData>();
            var collectionVariableName = $"__{localNamePrefix}";
            var itemVariableName = $"{collectionVariableName}_item";
            var appendExpression = CreateSegmentAppendExpression(
                collectionName: collectionName,
                segmentName: segmentName,
                valueExpression: GenerateSerializedValueExpression(
                    type: itemType,
                    expression: itemVariableName,
                    isNullableLike: IsNullableLike(itemType),
                    settings: settings),
                urlEncode: urlEncode);

            var body = $@"foreach (var {itemVariableName} in {collectionVariableName})
                {{
                    {appendExpression};
                }}";
            if (!isNullableLike)
            {
                return $@"            var {collectionVariableName} = {accessExpression};
            {body}".RemoveBlankLinesWhereOnlyWhitespaces();
            }

            return $@"            var {collectionVariableName} = {accessExpression};
            if ({collectionVariableName} is not null)
            {{
{body.AddIndent(1)}
            }}".RemoveBlankLinesWhereOnlyWhitespaces();
        }

        var localVariableName = $"__{localNamePrefix}";
        var appendValueExpression = GenerateSerializedValueExpression(
            type: type,
            expression: localVariableName,
            isNullableLike: isNullableLike,
            settings: settings);
        var appendStatement = CreateSegmentAppendExpression(
            collectionName: collectionName,
            segmentName: segmentName,
            valueExpression: appendValueExpression,
            urlEncode: urlEncode);
        if (!isNullableLike)
        {
            return $@"            var {localVariableName} = {accessExpression};
            {appendStatement};".RemoveBlankLinesWhereOnlyWhitespaces();
        }

        return $@"            var {localVariableName} = {accessExpression};
            if ({localVariableName} is not null)
            {{
                {appendStatement};
            }}".RemoveBlankLinesWhereOnlyWhitespaces();
    }

    private static string CreateSegmentAppendExpression(
        string collectionName,
        string segmentName,
        string valueExpression,
        bool urlEncode)
    {
        segmentName = segmentName.Replace("\"", "\\\"");

        return urlEncode
            ? $"{collectionName}.Add(\"{segmentName}=\" + global::System.Uri.EscapeDataString({valueExpression}))"
            : $"{collectionName}.Add(\"{segmentName}=\" + ({valueExpression}))";
    }

    private static string GetParameterPropertyAccessExpression(
        MethodParameter parameter,
        PropertyData property)
    {
        return parameter.Type.CSharpTypeNullability
            ? $"{parameter.ParameterName}?.{property.Name}"
            : $"{parameter.ParameterName}.{property.Name}";
    }

    private static bool IsParameterPropertyNullableLike(
        MethodParameter parameter,
        PropertyData property)
    {
        var isLiftedNullable =
            parameter.Type.CSharpTypeNullability &&
            property.Type.IsValueType &&
            !property.Type.CSharpTypeNullability;

        return IsNullableLike(property.Type, isLiftedNullable);
    }

    /// <summary>
    /// Serializes a header parameter value. Collection-typed headers are joined with the
    /// OpenAPI `simple` style delimiter instead of falling back to <c>List&lt;T&gt;.ToString()</c>,
    /// which would otherwise emit the CLR type name as the header value.
    /// </summary>
    private static string GenerateHeaderValueExpression(
        MethodParameter parameter,
        bool required)
    {
        if (parameter.Type.IsArray && !parameter.Type.SubTypes.IsEmpty)
        {
            // The element of a nullable collection is not itself nullable: keeping the schema's
            // nullability here would emit `HasValue` against a non-nullable element type.
            var itemType = (parameter.Type.SubTypes[0].Unbox<TypeData>() with
            {
                CSharpTypeNullability = false,
            }).WithCSharpComputedValues();
            var itemExpression = GenerateSerializedValueExpression(
                itemType,
                "__headerItem",
                isNullableLike: IsNullableLike(itemType),
                parameter.Settings);
            var delimiter = string.IsNullOrEmpty(parameter.Delimiter)
                ? ","
                : parameter.Delimiter;

            return $"string.Join(\"{delimiter}\", global::System.Linq.Enumerable.Select({parameter.ParameterName}, static __headerItem => {itemExpression}))";
        }

        if (parameter.Type.IsEnum && !parameter.Type.IsAnyOfLike)
        {
            return required
                ? $"{parameter.ParameterName}.ToValueString()"
                : $"{parameter.ParameterName}?.ToValueString() ?? string.Empty";
        }

        return $"{parameter.ParameterName}.ToString()";
    }

    private static bool IsNullableLike(
        TypeData type,
        bool liftedNullable = false)
    {
        return !type.IsValueType ||
               type.CSharpTypeNullability ||
               liftedNullable;
    }

    private static string GenerateSerializedValueExpression(
        TypeData type,
        string expression,
        bool isNullableLike,
        Settings settings)
    {
        return GenerateSerializedValueExpression(
            type,
            expression,
            isNullableLike,
            settings.ToEmitterSettings());
    }

    private static string GenerateSerializedValueExpression(
        TypeData type,
        string expression,
        bool isNullableLike,
        EmitterSettings settings)
    {
        if (type.CSharpTypeWithoutNullability == "string")
        {
            return isNullableLike
                ? $"{expression} ?? string.Empty"
                : expression;
        }

        if (type.IsEnum &&
            !type.IsAnyOfLike)
        {
            var enumExpression = GenerateValueTypeValueExpression(type, expression, isNullableLike);
            return WrapNullableValueTypeSerialization(
                type,
                expression,
                isNullableLike,
                $"{enumExpression}.ToValueString()");
        }

        if (type.IsAnyOfLike)
        {
            return $"{expression}.ToString() ?? string.Empty";
        }

        if (type.IsDate)
        {
            var dateExpression = GenerateValueTypeValueExpression(type, expression, isNullableLike);
            return WrapNullableValueTypeSerialization(
                type,
                expression,
                isNullableLike,
                $"{dateExpression}.ToString(\"yyyy-MM-dd\")");
        }

        if (type.IsDateTime)
        {
            var dateTimeExpression = GenerateValueTypeValueExpression(type, expression, isNullableLike);
            return WrapNullableValueTypeSerialization(
                type,
                expression,
                isNullableLike,
                $"{dateTimeExpression}.ToString(\"yyyy-MM-ddTHH:mm:ssZ\")");
        }

        if (type.CSharpTypeWithoutNullability == "bool")
        {
            return $"(global::System.Convert.ToString({expression}, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()";
        }

        if (IsInvariantCultureFormattable(type))
        {
            return $"global::System.Convert.ToString({expression}, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty";
        }

        if (type.Properties.Length > 0)
        {
            return GenerateJsonSerializeExpression(type, expression, settings);
        }

        return $"{expression}.ToString() ?? string.Empty";
    }

    private static string GenerateValueTypeValueExpression(
        TypeData type,
        string expression,
        bool isNullableLike)
    {
        return ShouldGenerateNullableValueTypeAccess(type, isNullableLike)
            ? $"({expression}).GetValueOrDefault()"
            : expression;
    }

    private static string WrapNullableValueTypeSerialization(
        TypeData type,
        string expression,
        bool isNullableLike,
        string serializedExpression)
    {
        return ShouldGenerateNullableValueTypeAccess(type, isNullableLike)
            ? $"({expression}).HasValue ? {serializedExpression} : string.Empty"
            : serializedExpression;
    }

    private static bool ShouldGenerateNullableValueTypeAccess(
        TypeData type,
        bool isNullableLike)
    {
        return isNullableLike &&
               type.IsValueType &&
               type.CSharpType.TrimEnd().EndsWith("?", StringComparison.Ordinal);
    }

    private static bool IsInvariantCultureFormattable(TypeData type)
    {
        return type.CSharpTypeWithoutNullability is
            "byte" or
            "sbyte" or
            "short" or
            "ushort" or
            "int" or
            "uint" or
            "long" or
            "ulong" or
            "float" or
            "double" or
            "decimal";
    }

    public static string GeneratePathAndQuery(
        EndPoint endPoint,
        string authorizationVariableName = "Authorizations")
    {
        return GeneratePathAndQueryCore(endPoint, authorizationVariableName, indentationLevel: 0);
    }

    private static string GeneratePathAndQueryCore(
        EndPoint endPoint,
        string authorizationVariableName,
        int indentationLevel)
    {
        var escapedBaseUrl = EscapeCSharpStringLiteral(endPoint.BaseUrl);
        var useScopedServerResolver =
            endPoint.ClientUsesServerSelectionSupport ||
            endPoint.UsesServerSelectionSupport && endPoint.HasServerOverride && !string.IsNullOrWhiteSpace(endPoint.BaseUrl);
        var baseUriExpression = useScopedServerResolver
            ? $@"ResolveBaseUri(
                servers: s_{endPoint.NotAsyncMethodName}Servers,
                defaultBaseUrl: ""{escapedBaseUrl}"")"
            // Mixed-server clients leave BaseAddress unset; inherited defaults need a per-request fallback too.
            : (endPoint.HasServerOverride || endPoint.UsesServerSelectionSupport) && !string.IsNullOrWhiteSpace(endPoint.BaseUrl)
                ? $@"HttpClient.BaseAddress ?? new global::System.Uri(""{escapedBaseUrl}"", global::System.UriKind.RelativeOrAbsolute)"
                : "HttpClient.BaseAddress";
        using var code = new PooledStringBuilder(1024);
        code.Append(@$"
            var __pathBuilder = new global::{endPoint.GlobalSettings.Namespace}.PathBuilder(
                path: {endPoint.Path},
                baseUri: {baseUriExpression});");
        if (endPoint.Authorizations.Any(x => x is { Type: SecuritySchemeType.ApiKey, In: ParameterLocation.Query }))
        {
            code.Append($@"
            foreach (var __authorization in {authorizationVariableName})
            {{
                if (__authorization.Type == ""{SecuritySchemeType.ApiKey:G}"" &&
                    __authorization.Location == ""{ParameterLocation.Query:G}"")
                {{
                    __pathBuilder = __pathBuilder.AddRequiredParameter(__authorization.Name, __authorization.Value);
                }}
            }}");
        }

        var queryParameters = endPoint.QueryParameters.ToArray();

        if (queryParameters.Length > 0)
        {
            code.Append(@"
            __pathBuilder");
        }

        foreach (var parameter in queryParameters)
        {
            var additionalArguments = parameter.Type.IsArray
                ? $", delimiter: \"{parameter.Delimiter}\", explode: {(parameter.Explode ? "true" : "false")}"
                : string.Empty;
            if (parameter.Type.IsArray && parameter.Type.SubTypes[0].Unbox<TypeData>().CSharpTypeWithoutNullability is not "string")
            {
                additionalArguments = $", selector: static x => {parameter.Selector}" + additionalArguments;
            }
            // Use AddOptionalParameter for nullable types even if required (required + nullable = value can be null)
            if (parameter.IsRequired && !parameter.Type.IsNullable)
            {
                code.Append($@"
                .AddRequiredParameter(""{parameter.Id}"", {parameter.Value}{additionalArguments})");
            }
            else
            {
                code.Append($@"
                .AddOptionalParameter(""{parameter.Id}"", {parameter.Value}{additionalArguments})");
            }
        }

        if (queryParameters.Length > 0)
        {
            code.Append(@"
                ;");
        }

        code.Append('\n');
        code.Append(GenerateQueryStringParameterHandling(endPoint));

        code.Append(@"
            var __path = __pathBuilder.ToString();");

        return NormalizedString.Normalize(code.ToString(), indentationLevel);
    }

    private static string GetSuccessResponseHeadersExpression(EndPoint endPoint)
    {
        return $"global::{endPoint.Settings.Namespace}.AutoSDKHttpResponse.CreateHeaders(__response)";
    }

    private static string GenerateSuccessResponseReturn(
        EndPoint endPoint,
        string bodyExpression,
        bool wrapSuccessResponse)
    {
        if (!wrapSuccessResponse)
        {
            return $"return {bodyExpression};";
        }

        return $@"return new global::{endPoint.Settings.Namespace}.AutoSDKHttpResponse<{GetSuccessResponseBodyType(endPoint)}>(
                        statusCode: __response.StatusCode,
                        headers: {GetSuccessResponseHeadersExpression(endPoint)},
                        requestUri: __response.RequestMessage?.RequestUri,
                        body: {bodyExpression});";
    }

    private static string GenerateSuccessResponseReturnWithoutBody(
        EndPoint endPoint,
        bool wrapSuccessResponse)
    {
        if (!wrapSuccessResponse)
        {
            return TrimmedLine;
        }

        return $@"return new global::{endPoint.Settings.Namespace}.AutoSDKHttpResponse(
                        statusCode: __response.StatusCode,
                        headers: {GetSuccessResponseHeadersExpression(endPoint)},
                        requestUri: __response.RequestMessage?.RequestUri);";
    }

    private static bool IsJsonMediaType(string mediaType)
    {
        return mediaType.IsJsonMimeType() &&
               !mediaType.IsSequentialJsonMimeType();
    }

    private static bool ShouldUseSystemNetHttpJsonForRequest(EndPoint endPoint)
    {
        return endPoint.Settings.GenerateMethodsUsingSystemNetHttpJson &&
               endPoint.Settings.UsesSystemTextJson() &&
               IsJsonMediaType(endPoint.RequestMediaType) &&
               !endPoint.IsMultipartFormData &&
               !endPoint.RequestType.IsBinary &&
               !endPoint.RequestType.IsBase64;
    }

    private static bool ShouldUseSystemNetHttpJsonForSuccessResponse(EndPoint endPoint)
    {
        return endPoint.Settings.GenerateMethodsUsingSystemNetHttpJson &&
               endPoint.Settings.UsesSystemTextJson() &&
               endPoint.ContentType == ContentType.String &&
               endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability is not "string" &&
               IsJsonMediaType(endPoint.SuccessResponse.MimeType) &&
               !endPoint.SuccessResponse.Type.UsesGeneratedJsonHelpers;
    }

    private static string GenerateSystemNetHttpJsonRequestData(
        EndPoint endPoint)
    {
        if (endPoint.Settings.HasJsonSerializerContext())
        {
            return NormalizedString.Create($@"{TrimmedLine}
            var __httpRequestContent = global::{endPoint.Settings.Namespace}.AutoSdkPolyfills.CreateJsonContent(
                inputValue: request,
                inputType: request.GetType(),
                mediaType: ""{endPoint.RequestMediaType}"",
                jsonSerializerContext: JsonSerializerContext);
            __httpRequest.Content = __httpRequestContent;
 ");
        }

        return NormalizedString.Create($@"{TrimmedLine}
            var __httpRequestContent = global::{endPoint.Settings.Namespace}.AutoSdkPolyfills.CreateJsonContent(
                inputValue: request,
                mediaType: ""{endPoint.RequestMediaType}"",
                jsonSerializerOptions: JsonSerializerOptions);
            __httpRequest.Content = __httpRequestContent;
 ");
    }

    private static string GenerateSystemNetHttpJsonReadCall(
        EndPoint endPoint,
        string cancellationTokenVariableName)
    {
        var type = endPoint.SuccessResponse.Type.CSharpTypeWithNullabilityForValueTypes;

        if (endPoint.Settings.HasJsonSerializerContext())
        {
            return $"await global::{endPoint.Settings.Namespace}.AutoSdkPolyfills.ReadFromJsonAsync<{type}>(__response.Content, JsonSerializerContext, {cancellationTokenVariableName}).ConfigureAwait(false)";
        }

        return $"await global::{endPoint.Settings.Namespace}.AutoSdkPolyfills.ReadFromJsonAsync<{type}>(__response.Content, JsonSerializerOptions, {cancellationTokenVariableName}).ConfigureAwait(false)";
    }

    private static string GenerateUnbufferedSuccessResponseHandling(
        EndPoint endPoint,
        bool wrapSuccessResponse,
        string cancellationTokenVariableName)
    {
        var jsonSerializer = endPoint.Settings.JsonSerializerType.GetSerializer(endPoint.Settings.UseSharedJsonMetadata);

        if (string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType))
        {
            var response = GenerateSuccessResponseReturnWithoutBody(endPoint, wrapSuccessResponse);
            return string.IsNullOrWhiteSpace(response)
                ? response
                : $@" 
                    {response}";
        }

        if (endPoint.ContentType == ContentType.String &&
            endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability is not "string")
        {
            if (ShouldUseSystemNetHttpJsonForSuccessResponse(endPoint))
            {
                var readCall = GenerateSystemNetHttpJsonReadCall(endPoint, cancellationTokenVariableName);

                return wrapSuccessResponse
                    ? $@" 
                    var __value = {readCall} ??
                        throw new global::System.InvalidOperationException(""Response deserialization failed."");
                    {GenerateSuccessResponseReturn(endPoint, "__value", wrapSuccessResponse)}"
                    : $@" 
                    return
                        {readCall} ??
                        throw new global::System.InvalidOperationException(""Response deserialization failed."");";
            }

            return wrapSuccessResponse
                ? $@" 
                    using var __content = await __response.Content.ReadAsStreamAsync(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);

                    var __value = {jsonSerializer.GenerateDeserializeFromStreamCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                        throw new global::System.InvalidOperationException(""Response deserialization failed."");
                    {GenerateSuccessResponseReturn(endPoint, "__value", wrapSuccessResponse)}"
                : $@" 
                    using var __content = await __response.Content.ReadAsStreamAsync(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);

                    return
                        {jsonSerializer.GenerateDeserializeFromStreamCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                        throw new global::System.InvalidOperationException(""Response deserialization failed."");";
        }

        return $@" 
                    {endPoint.ContentType switch
        {
            ContentType.Stream => "using ",
            _ => string.Empty,
        }}var __content = await __response.Content.ReadAs{endPoint.ContentType switch
        {
            ContentType.String => "String",
            ContentType.Stream => "Stream",
            _ => "ByteArray",
        }}Async(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);

                    {GenerateSuccessResponseReturn(endPoint, "__content", wrapSuccessResponse)}";
    }

    public static string GenerateResponse(
        EndPoint endPoint,
        bool wrapSuccessResponse = false,
        bool returnStreamResponse = false,
        string cancellationTokenVariableName = "cancellationToken",
        string readResponseAsStringExpression = "ReadResponseAsString")
    {
        using var builder = new PooledStringBuilder(8192);
        AppendResponseCore(
            builder,
            endPoint,
            wrapSuccessResponse,
            returnStreamResponse,
            cancellationTokenVariableName,
            readResponseAsStringExpression,
            indentationLevel: 0);
        return builder.ToString();
    }

    private static void AppendResponseCore(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool wrapSuccessResponse,
        bool returnStreamResponse,
        string cancellationTokenVariableName,
        string readResponseAsStringExpression,
        int indentationLevel,
        bool base64SinkResponse = false,
        bool binarySinkResponse = false)
    {
        var jsonSerializer = endPoint.Settings.JsonSerializerType.GetSerializer(endPoint.Settings.UseSharedJsonMetadata);

        if (endPoint.StreamFormat == StreamFormat.ServerSentEvents)
        {
            // A stream fails the same ways a buffered call does, so it gets the same typed
            // exceptions: without this, every error on a streaming operation arrived as the
            // non-generic ApiException with a raw body, while the buffered sibling of the same
            // operation handed the caller a parsed error object.
            if (AppendErrorResponses(
                    builder,
                    endPoint,
                    jsonSerializer,
                    cancellationTokenVariableName,
                    readResponseAsStringExpression,
                    indentationLevel))
            {
                builder.Append('\n');
            }

            IndentedString.Append(builder, indentationLevel, $@"
            try
            {{
                __response.EnsureSuccessStatusCode();
            }}
            catch (global::System.Net.Http.HttpRequestException __ex)
            {{
                string? __content = null;
                try
                {{
                    __content = await __response.Content.ReadAsStringAsync(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);
                }}
                catch (global::System.Exception)
                {{
                }}

                throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                    statusCode: __response.StatusCode,
                    message: __content is {{ Length: > 0 }} ? __content : __response.ReasonPhrase ?? string.Empty,
                    innerException: __ex,
                    responseBody: __content,
                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                        __response.Headers,
                        h => h.Key,
                        h => h.Value));
            }}

            using var __stream = await __response.Content.ReadAsStreamAsync(
#if NET5_0_OR_GREATER
                {cancellationTokenVariableName}
#endif
            ).ConfigureAwait(false);

            await foreach (var __sseEvent in global::System.Net.ServerSentEvents.SseParser
                .Create(__stream).EnumerateAsync({cancellationTokenVariableName}))
            {{
                var __content = __sseEvent.Data;
{(!string.IsNullOrEmpty(endPoint.StreamTerminator)
    ? $@"                if (__content == ""{endPoint.StreamTerminator.Replace("\"", "\\\"")}"")
                {{
                    yield break;
                }}"
    : TrimmedLine)}

                var __streamedResponse = {jsonSerializer.GenerateDeserializeCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                                       throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                                           statusCode: __response.StatusCode,
                                           message: $""Response deserialization failed for \""{{__content}}\"" "",
                                           innerException: null,
                                           responseBody: __content,
                                           responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                               __response.Headers,
                                               h => h.Key,
                                               h => h.Value));

                yield return __streamedResponse;
            }}
 ");
            return;
        }

        if (endPoint.StreamFormat == StreamFormat.Ndjson)
        {
            var isJsonSequence = endPoint.SuccessResponse.MimeType.IsMimeType("application/json-seq");
            var streamReadLoop = isJsonSequence
                ? $@"
            using var __reader = new global::System.IO.StreamReader(__stream);
            var __contentBuilder = new global::System.Text.StringBuilder();
            var __characterBuffer = new char[1];

            while (!{cancellationTokenVariableName}.IsCancellationRequested)
            {{
                var __read = await __reader.ReadAsync(__characterBuffer, 0, 1).ConfigureAwait(false);
                if (__read == 0)
                {{
                    break;
                }}

                var __character = __characterBuffer[0];
                if (__character == '\u001e')
                {{
                    if (__contentBuilder.Length > 0)
                    {{
                        var __content = __contentBuilder.ToString().Trim();
                        __contentBuilder.Clear();
                        if (global::System.String.IsNullOrWhiteSpace(__content))
                        {{
                            continue;
                        }}

                        var __streamedResponse = {jsonSerializer.GenerateDeserializeCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                                               throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                                                   statusCode: __response.StatusCode,
                                                   message: $""Response deserialization failed for \""{{__content}}\"" "",
                                                   innerException: null,
                                                   responseBody: __content,
                                                   responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                                       __response.Headers,
                                                       h => h.Key,
                                                       h => h.Value));

                        yield return __streamedResponse;
                    }}

                    continue;
                }}

                __contentBuilder.Append(__character);
            }}

            if (__contentBuilder.Length > 0)
            {{
                var __content = __contentBuilder.ToString().Trim();
                if (!global::System.String.IsNullOrWhiteSpace(__content))
                {{
                    var __streamedResponse = {jsonSerializer.GenerateDeserializeCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                                           throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                                               statusCode: __response.StatusCode,
                                               message: $""Response deserialization failed for \""{{__content}}\"" "",
                                               innerException: null,
                                               responseBody: __content,
                                               responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                                   __response.Headers,
                                                   h => h.Key,
                                                   h => h.Value));

                    yield return __streamedResponse;
                }}
            }}"
                : $@"
            using var __reader = new global::System.IO.StreamReader(__stream);

            while (true)
            {{
                {cancellationTokenVariableName}.ThrowIfCancellationRequested();
#if NET8_0_OR_GREATER
                var __content = await __reader.ReadLineAsync({cancellationTokenVariableName}).ConfigureAwait(false);
#else
                var __content = await __reader.ReadLineAsync().ConfigureAwait(false);
#endif
                if (__content is null)
                {{
                    break;
                }}
                if (global::System.String.IsNullOrWhiteSpace(__content))
                {{
                    continue;
                }}

                var __streamedResponse = {jsonSerializer.GenerateDeserializeCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                                       throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                                           statusCode: __response.StatusCode,
                                           message: $""Response deserialization failed for \""{{__content}}\"" "",
                                           innerException: null,
                                           responseBody: __content,
                                           responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                               __response.Headers,
                                               h => h.Key,
                                               h => h.Value));

                yield return __streamedResponse;
            }}";

            IndentedString.Append(builder, indentationLevel, $@"
            try
            {{
                __response.EnsureSuccessStatusCode();
            }}
            catch (global::System.Net.Http.HttpRequestException __ex)
            {{
                string? __content = null;
                try
                {{
                    __content = await __response.Content.ReadAsStringAsync(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);
                }}
                catch (global::System.Exception)
                {{
                }}

                throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                    statusCode: __response.StatusCode,
                    message: __content is {{ Length: > 0 }} ? __content : __response.ReasonPhrase ?? string.Empty,
                    innerException: __ex,
                    responseBody: __content,
                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                        __response.Headers,
                        h => h.Key,
                        h => h.Value));
            }}

            using var __stream = await __response.Content.ReadAsStreamAsync(
#if NET5_0_OR_GREATER
                {cancellationTokenVariableName}
#endif
            ).ConfigureAwait(false);
{streamReadLoop}
 ");
            return;
        }

        if (endPoint.StreamFormat == StreamFormat.AwsEventStream)
        {
            var hasBody = !string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType);
            var deserializeBlock = hasBody
                ? $@"                var __content = __frame.PayloadAsString;
                if (global::System.String.IsNullOrWhiteSpace(__content))
                {{
                    continue;
                }}

                var __streamedResponse = {jsonSerializer.GenerateDeserializeCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                                       throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                                           statusCode: __response.StatusCode,
                                           message: $""Response deserialization failed for \""{{__content}}\"" "",
                                           innerException: null,
                                           responseBody: __content,
                                           responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                               __response.Headers,
                                               h => h.Key,
                                               h => h.Value));

                yield return __streamedResponse;"
                : @"                continue;";

            IndentedString.Append(builder, indentationLevel, $@"
            try
            {{
                __response.EnsureSuccessStatusCode();
            }}
            catch (global::System.Net.Http.HttpRequestException __ex)
            {{
                string? __content = null;
                try
                {{
                    __content = await __response.Content.ReadAsStringAsync(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);
                }}
                catch (global::System.Exception)
                {{
                }}

                throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                    statusCode: __response.StatusCode,
                    message: __content is {{ Length: > 0 }} ? __content : __response.ReasonPhrase ?? string.Empty,
                    innerException: __ex,
                    responseBody: __content,
                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                        __response.Headers,
                        h => h.Key,
                        h => h.Value));
            }}

            using var __stream = await __response.Content.ReadAsStreamAsync(
#if NET5_0_OR_GREATER
                {cancellationTokenVariableName}
#endif
            ).ConfigureAwait(false);

            await foreach (var __frame in global::{endPoint.GlobalSettings.Namespace}.AutoSDKAwsEventStreamReader
                .ReadAsync(__stream, {cancellationTokenVariableName}).ConfigureAwait(false))
            {{
                if (__frame.IsException || __frame.IsError)
                {{
                    throw new global::{endPoint.GlobalSettings.Namespace}.AutoSDKAwsEventStreamException(
                        message: __frame.ErrorMessage
                            ?? __frame.ErrorCode
                            ?? __frame.ExceptionType
                            ?? ""AWS EventStream returned an exception/error frame."",
                        frame: __frame);
                }}

{deserializeBlock}
            }}
 ");
            return;
        }

        var hasErrorResponses = AppendErrorResponses(
            builder,
            endPoint,
            jsonSerializer,
            cancellationTokenVariableName,
            readResponseAsStringExpression,
            indentationLevel);
        if (hasErrorResponses)
        {
            builder.Append('\n');
        }

        if (endPoint.HasHeterogeneousSuccessResponses)
        {
            var handling = GenerateHeterogeneousResponseHandling(
                endPoint, jsonSerializer, cancellationTokenVariableName, wrapSuccessResponse);
            IndentedString.Append(builder, indentationLevel, $"{handling}");
            return;
        }

        if (base64SinkResponse)
        {
            // Error responses above already threw for their statuses; the
            // payload is written only after the success status is confirmed,
            // so the retry loop above can never duplicate destination bytes.
            // ReadResponseAsString is intentionally ignored here: buffering
            // the body as a string is exactly what this variant avoids.
            IndentedString.Append(builder, indentationLevel, $@"
            try
            {{
                __response.EnsureSuccessStatusCode();

                using var __content = await __response.Content.ReadAsStreamAsync(
#if NET5_0_OR_GREATER
                    {cancellationTokenVariableName}
#endif
                ).ConfigureAwait(false);

                return await global::{endPoint.Settings.Namespace}.AutoSDKBase64JsonScanner.WriteToAsync(
                    __content,
                    {GetDestinationParameterName(endPoint)},
                    s_{endPoint.NotAsyncMethodName}Base64Path,
                    {cancellationTokenVariableName}).ConfigureAwait(false);
            }}
            catch (global::System.OperationCanceledException)
            {{
                throw;
            }}
            catch (global::System.IO.InvalidDataException)
            {{
                throw;
            }}
            catch (global::System.Exception __ex)
            {{
                string? __content = null;
                try
                {{
                    __content = await __response.Content.ReadAsStringAsync(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);
                }}
                catch (global::System.Exception)
                {{
                }}

                throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                    statusCode: __response.StatusCode,
                    message: __content is {{ Length: > 0 }} ? __content : __response.ReasonPhrase ?? string.Empty,
                    innerException: __ex,
                    responseBody: __content,
                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                        __response.Headers,
                        h => h.Key,
                        h => h.Value));
            }}
 ");
            return;
        }

        if (binarySinkResponse)
        {
            // Same contract as the base64 sink: error responses above
            // already threw, and the body is copied only after the success
            // status is confirmed, so retries never duplicate destination
            // bytes and an error status writes nothing.
            IndentedString.Append(builder, indentationLevel, @$"
            try
            {{
                __response.EnsureSuccessStatusCode();

                using var __content = await __response.Content.ReadAsStreamAsync(
#if NET5_0_OR_GREATER
                    {cancellationTokenVariableName}
#endif
                ).ConfigureAwait(false);

                return await global::{endPoint.Settings.Namespace}.AutoSDKBufferWriterCopy.WriteToAsync(
                    __content,
                    {GetDestinationParameterName(endPoint)},
                    {cancellationTokenVariableName}).ConfigureAwait(false);
            }}
            catch (global::System.OperationCanceledException)
            {{
                throw;
            }}
            catch (global::System.Exception __ex)
            {{
                string? __content = null;
                try
                {{
                    __content = await __response.Content.ReadAsStringAsync(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);
                }}
                catch (global::System.Exception)
                {{
                }}

                throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                    statusCode: __response.StatusCode,
                    message: __content is {{ Length: > 0 }} ? __content : __response.ReasonPhrase ?? string.Empty,
                    innerException: __ex,
                    responseBody: __content,
                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                        __response.Headers,
                        h => h.Key,
                        h => h.Value));
            }}
 ");
            return;
        }

        if (endPoint.RawStream || returnStreamResponse)
        {
            IndentedString.Append(builder, indentationLevel, @$"
            try
            {{
                __response.EnsureSuccessStatusCode();

                var __content = await __response.Content.ReadAsStreamAsync(
#if NET5_0_OR_GREATER
                    {cancellationTokenVariableName}
#endif
                ).ConfigureAwait(false);

{(wrapSuccessResponse
    ? $@"                return new global::{endPoint.Settings.Namespace}.AutoSDKHttpResponse<global::System.IO.Stream>(
                    statusCode: __response.StatusCode,
                    headers: {GetSuccessResponseHeadersExpression(endPoint)},
                    requestUri: __response.RequestMessage?.RequestUri,
                    body: new global::{endPoint.GlobalSettings.Namespace}.ResponseStream(__response, __content));"
    : $"                return new global::{endPoint.GlobalSettings.Namespace}.ResponseStream(__response, __content);")}
            }}
            catch (global::System.OperationCanceledException)
            {{
                throw;
            }}
            catch (global::System.Exception __ex)
            {{
                string? __content = null;
                try
                {{
                    __content = await __response.Content.ReadAsStringAsync(
#if NET5_0_OR_GREATER
                        {cancellationTokenVariableName}
#endif
                    ).ConfigureAwait(false);
                }}
                catch (global::System.Exception)
                {{
                }}

                throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                    statusCode: __response.StatusCode,
                    message: __content is {{ Length: > 0 }} ? __content : __response.ReasonPhrase ?? string.Empty,
                    innerException: __ex,
                    responseBody: __content,
                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                        __response.Headers,
                        h => h.Key,
                        h => h.Value));
            }}
 ");
            return;
        }

        IndentedString.Append(builder, indentationLevel, @$"
            if ({readResponseAsStringExpression})
            {{
                var __content = await __response.Content.ReadAs{endPoint.ContentType switch
        {
            ContentType.String => "String",
            ContentType.Stream => "Stream",
            _ => "ByteArray",
        }}Async(
#if NET5_0_OR_GREATER
                    {cancellationTokenVariableName}
#endif
                ).ConfigureAwait(false);

{(endPoint.ContentType == ContentType.String ? @" 
                ProcessResponseContent(
                    client: HttpClient,
                    response: __response,
                    content: ref __content);" : TrimmedLine)}
{(!string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType) ? @$" 
                Process{endPoint.NotAsyncMethodName}ResponseContent(
                    httpClient: HttpClient,
                    httpResponseMessage: __response,
                    content: ref __content);" : TrimmedLine)}

                try
                {{
                    __response.EnsureSuccessStatusCode();

{(string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType)
    ? GenerateSuccessResponseReturnWithoutBody(endPoint, wrapSuccessResponse)
    : endPoint is { ContentType: ContentType.String, SuccessResponse.Type.CSharpTypeWithoutNullability: not "string" } ? wrapSuccessResponse ? $@" 
                    var __value = {jsonSerializer.GenerateDeserializeCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                        throw new global::System.InvalidOperationException($""Response deserialization failed for \""{{__content}}\"" "");
                    {GenerateSuccessResponseReturn(endPoint, "__value", wrapSuccessResponse)}" : $@" 
                    return
                        {jsonSerializer.GenerateDeserializeCall("__content", endPoint.SuccessResponse.Type, endPoint.Settings.JsonSerializerContext)} ??
                        throw new global::System.InvalidOperationException($""Response deserialization failed for \""{{__content}}\"" "");" : $@" 
                    {GenerateSuccessResponseReturn(endPoint, "__content", wrapSuccessResponse)}")}
                }}
                catch (global::System.Exception __ex)
                {{
                    throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                        statusCode: __response.StatusCode,
                        message: {(endPoint.ContentType == ContentType.String
                            ? "__content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty"
                            : "__response.ReasonPhrase ?? string.Empty")},
                        innerException: __ex,
                        responseBody: {(endPoint.ContentType == ContentType.String ? "__content" : "null")},
                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                            __response.Headers,
                            h => h.Key,
                            h => h.Value));
                }}
            }}
            else
            {{
                try
                {{
                    __response.EnsureSuccessStatusCode();
{GenerateUnbufferedSuccessResponseHandling(endPoint, wrapSuccessResponse, cancellationTokenVariableName)}
                }}
                catch (global::System.Exception __ex)
                {{
                    string? __content = null;
                    try
                    {{
                        __content = await __response.Content.ReadAsStringAsync(
#if NET5_0_OR_GREATER
                            {cancellationTokenVariableName}
#endif
                        ).ConfigureAwait(false);
                    }}
                    catch (global::System.Exception)
                    {{
                    }}

                    throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                        statusCode: __response.StatusCode,
                        message: __content is {{ Length: > 0 }} ? __content : __response.ReasonPhrase ?? string.Empty,
                        innerException: __ex,
                        responseBody: __content,
                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                            __response.Headers,
                            h => h.Key,
                            h => h.Value));
                }}
            }}
 ");
    }

    private static bool AppendErrorResponses(
        PooledStringBuilder builder,
        EndPoint endPoint,
        IJsonSerializer jsonSerializer,
        string cancellationTokenVariableName,
        string readResponseAsStringExpression,
        int indentationLevel)
    {
        if (!endPoint.Settings.GenerateExceptions)
        {
            return false;
        }

        var hasResponse = false;
        for (var group = 0; group < 3; group++)
        {
            for (var index = 0; index < endPoint.ErrorResponses.Length; index++)
            {
                var response = endPoint.ErrorResponses[index];
                var belongsToGroup = group switch
                {
                    0 => !response.IsPattern && !response.IsDefault,
                    1 => response.IsPattern && !response.IsDefault,
                    _ => response.IsDefault,
                };
                if (!belongsToGroup)
                {
                    continue;
                }

                if (hasResponse)
                {
                    builder.Append('\n');
                }

                AppendErrorResponse(
                    builder,
                    endPoint,
                    response,
                    jsonSerializer,
                    cancellationTokenVariableName,
                    readResponseAsStringExpression,
                    indentationLevel);
                hasResponse = true;
            }
        }

        return hasResponse;
    }

    private static void AppendErrorResponse(
        PooledStringBuilder builder,
        EndPoint endPoint,
        EndPointResponse response,
        IJsonSerializer jsonSerializer,
        string cancellationTokenVariableName,
        string readResponseAsStringExpression,
        int indentationLevel)
    {
        var description = response.Description.Replace('\n', ' ').Replace('\r', ' ');
        if (response.IsDefault)
        {
            IndentedString.Append(builder, indentationLevel, $@"            // {description}
            if (!__response.IsSuccessStatusCode)");
        }
        else if (response.IsPattern)
        {
            IndentedString.Append(builder, indentationLevel, $@"            // {description}
            if ((int)__response.StatusCode >= {response.Min} && (int)__response.StatusCode <= {response.Max})");
        }
        else
        {
            IndentedString.Append(builder, indentationLevel, $@"            // {description}
            if ((int)__response.StatusCode == {response.StatusCode})");
        }

        var hasResponseType = !string.IsNullOrWhiteSpace(response.Type.CSharpTypeWithoutNullability);
        var contentVariableName = $"__content_{response.StatusCode}";
        IndentedString.Append(builder, indentationLevel, $@"
            {{
                string? {contentVariableName} = null;
                global::System.Exception? __exception_{response.StatusCode} = null;
{(hasResponseType ? TrimmedLine + $@"
                {response.Type.CSharpTypeWithoutNullability}? __value_{response.StatusCode} = null;" : TrimmedLine)}
                try
                {{
                    if ({readResponseAsStringExpression})
                    {{
                        {contentVariableName} = await __response.Content.ReadAsStringAsync({cancellationTokenVariableName}).ConfigureAwait(false);
{(hasResponseType ? TrimmedLine + $@"
                        __value_{response.StatusCode} = {contentVariableName} is not {{ Length: > 0 }} ? null : {jsonSerializer.GenerateDeserializeCall(contentVariableName, response.Type, endPoint.Settings.JsonSerializerContext)};" : TrimmedLine)}
                    }}
                    else
                    {{
                        {contentVariableName} = await __response.Content.ReadAsStringAsync({cancellationTokenVariableName}).ConfigureAwait(false);
{(hasResponseType ? $@"
                        __value_{response.StatusCode} = {contentVariableName} is not {{ Length: > 0 }} ? null : {jsonSerializer.GenerateDeserializeCall(contentVariableName, response.Type, endPoint.Settings.JsonSerializerContext)};" : TrimmedLine)}
                    }}
                }}
                catch (global::System.Exception __ex)
                {{
                    __exception_{response.StatusCode} = __ex;
                }}

{(hasResponseType ? $@"
                throw global::{endPoint.GlobalSettings.Namespace}.ApiException<{response.Type.CSharpTypeWithNullabilityForValueTypes}>.Create(
                    statusCode: __response.StatusCode,
                    message: {(contentVariableName + " is { Length: > 0 } ? " + contentVariableName + " : __response.ReasonPhrase ?? string.Empty")},
                    innerException: __exception_{response.StatusCode},
                    responseBody: {contentVariableName},
                    responseObject: __value_{response.StatusCode},
                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                        __response.Headers,
                        h => h.Key,
                        h => h.Value));"
    : $@"
                throw global::{endPoint.GlobalSettings.Namespace}.ApiException.Create(
                    statusCode: __response.StatusCode,
                    message: {(contentVariableName + " is { Length: > 0 } ? " + contentVariableName + " : __response.ReasonPhrase ?? string.Empty")},
                    innerException: __exception_{response.StatusCode},
                    responseBody: {contentVariableName},
                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                        __response.Headers,
                        h => h.Key,
                        h => h.Value));")}
            }}");
    }

    /// <summary>
    /// The generated prologue of a base64-in-JSON memory upload: serialize
    /// the request model once with the sentinel payload standing in for
    /// the borrowed memory, then cut the serialized body around the
    /// sentinel's base64 form. Runs after the PrepareArguments hook, so
    /// hook mutations to the other properties are reflected; the payload
    /// property itself is restored to empty before any attempt is built,
    /// and each attempt splices the same borrowed memory between the same
    /// prefix and suffix. A null payload serializes the model as-is, so
    /// null/omitted handling matches the model overload exactly.
    /// </summary>
    private static string GenerateBase64JsonSplice(EndPoint endPoint)
    {
        var leaf = GetBase64RequestLeafParameter(endPoint)!.Value;
        var jsonSerializer = endPoint.Settings.JsonSerializerType.GetSerializer(endPoint.Settings.UseSharedJsonMetadata);
        var serializeCall = jsonSerializer.GenerateSerializeCall(
            endPoint.RequestType,
            endPoint.Settings.JsonSerializerContext);
        var propertyName = GetRequestPropertyName(leaf);
        var contentNamespace = endPoint.Settings.Namespace;
        var splice = $@"
            byte[]? __base64JsonPrefix = null;
            byte[]? __base64JsonSuffix = null;
            string? __base64JsonBody = null;
            request.{propertyName} = global::{contentNamespace}.AutoSDKBase64JsonContent.SentinelBytes;
            try
            {{
                global::{contentNamespace}.AutoSDKBase64JsonContent.Split(
                    {serializeCall},
                    out __base64JsonPrefix,
                    out __base64JsonSuffix);
            }}
            finally
            {{
                request.{propertyName} = global::System.Array.Empty<byte>();
            }}
";
        if (!leaf.Type.CSharpTypeNullability)
        {
            return splice;
        }

        return $@"
            byte[]? __base64JsonPrefix = null;
            byte[]? __base64JsonSuffix = null;
            string? __base64JsonBody = null;
            if ({leaf.ParameterName} is not null)
            {{
                request.{propertyName} = global::{contentNamespace}.AutoSDKBase64JsonContent.SentinelBytes;
                try
                {{
                    global::{contentNamespace}.AutoSDKBase64JsonContent.Split(
                        {serializeCall},
                        out __base64JsonPrefix,
                        out __base64JsonSuffix);
                }}
                finally
                {{
                    request.{propertyName} = global::System.Array.Empty<byte>();
                }}
            }}
            else
            {{
                __base64JsonBody = {serializeCall};
            }}
";
    }

    public static string GenerateRequestData(
        EndPoint endPoint,
        bool multipartStreamRequest = false)
    {
        return GenerateRequestDataCore(endPoint, multipartStreamRequest, indentationLevel: 0);
    }

    private static string GenerateRequestDataCore(
        EndPoint endPoint,
        bool multipartStreamRequest,
        int indentationLevel,
        MemoryRequestKind memoryKind = MemoryRequestKind.None)
    {
        if (string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType))
        {
            return TrimmedLine;
        }

        var jsonSerializer = endPoint.Settings.JsonSerializerType.GetSerializer(endPoint.Settings.UseSharedJsonMetadata);
        var multipartContentKind = multipartStreamRequest
            ? MultipartBinaryContentKind.Stream
            : memoryKind switch
            {
                MemoryRequestKind.MultipartMemory => MultipartBinaryContentKind.Memory,
                MemoryRequestKind.MultipartSequence => MultipartBinaryContentKind.Sequence,
                _ => MultipartBinaryContentKind.ByteArray,
            };
        if (endPoint.IsMultipartFormData)
        {
            return NormalizedString.Create(indentationLevel, $@"
            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
{endPoint.Parameters
    .Where(static x => x.Location == null && !x.IsMultiPartFormDataFilename)
    .Select(x =>
{
    if (x.Location == null && (RequiresMultipartUnionExpansion(x.Type) ||
        (!x.Type.IsBinary && !x.Type.IsArray && !x.Type.IsEnum &&
         (x.Type.Properties.Length > 0 || !string.IsNullOrWhiteSpace(x.ContentType)))))
    {
        return GenerateMultipartParameterContent(endPoint, x, multipartContentKind);
    }

    var isBinaryArray = IsBinaryArrayParameter(x);
    var filenamePropName = x.Type.IsBinary
        ? endPoint.Parameters
            .Where(p => string.Equals(p.Name, x.Name + "name", StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Name)
            .FirstOrDefault() ?? (x.Name + "name")
        : string.Empty;
    var arrayFileNameParameterName = x.ParameterName + "FileNames";
    var flattenedBinary = multipartContentKind != MultipartBinaryContentKind.ByteArray &&
                          IsMultipartBinaryParameter(x);
    var singleContentExpression = multipartContentKind switch
    {
        MultipartBinaryContentKind.Stream =>
            $"new global::System.Net.Http.StreamContent({x.ParameterName})",
        MultipartBinaryContentKind.Memory => x.Type.CSharpTypeNullability
            ? $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlyMemoryContent({x.ParameterName} ?? global::System.ReadOnlyMemory<byte>.Empty)"
            : $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlyMemoryContent({x.ParameterName})",
        MultipartBinaryContentKind.Sequence => x.Type.CSharpTypeNullability
            ? $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlySequenceContent({x.ParameterName} ?? global::System.Buffers.ReadOnlySequence<byte>.Empty)"
            : $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlySequenceContent({x.ParameterName})",
        _ => $"new global::System.Net.Http.ByteArrayContent(request.{x.Name} ?? global::System.Array.Empty<byte>())",
    };
    var arrayContentExpression = multipartContentKind switch
    {
        MultipartBinaryContentKind.Stream =>
            $"new global::System.Net.Http.StreamContent({x.ParameterName}[__i{x.Name}])",
        MultipartBinaryContentKind.Memory =>
            $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlyMemoryContent({x.ParameterName}[__i{x.Name}])",
        MultipartBinaryContentKind.Sequence =>
            $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlySequenceContent({x.ParameterName}[__i{x.Name}])",
        _ => $"new global::System.Net.Http.ByteArrayContent(request.{x.Name}[__i{x.Name}])",
    };
    var add = x.Type.IsBinary ? @$"
            var __content{x.Name} = {singleContentExpression};
{GenerateMultipartBinaryContentTypeAssignment($"__content{x.Name}", $"request.{filenamePropName}")}
            __httpRequestContent.Add(
                content: __content{x.Name},
                name: ""\""{x.Id}\"""",
                fileName: request.{filenamePropName} != null ? $""\""{{request.{filenamePropName}}}\"""" : string.Empty);
            if (__content{x.Name}.Headers.ContentDisposition != null)
            {{
                __content{x.Name}.Headers.ContentDisposition.FileNameStar = null;
            }}
" : flattenedBinary && isBinaryArray ? @$"
            for (var __i{x.Name} = 0; __i{x.Name} < {x.ParameterName}.Count; __i{x.Name}++)
            {{
                var __fileName{x.Name} = {arrayFileNameParameterName} != null &&
                    __i{x.Name} < {arrayFileNameParameterName}.Count &&
                    {arrayFileNameParameterName}[__i{x.Name}] != null
                    ? {arrayFileNameParameterName}[__i{x.Name}]
                    : $""file{{__i{x.Name}}}.bin"";
                var __content{x.Name} = {arrayContentExpression};
{GenerateMultipartBinaryContentTypeAssignment($"__content{x.Name}", $"__fileName{x.Name}")}
                __httpRequestContent.Add(
                    content: __content{x.Name},
                    name: ""\""{x.Id}\"""",
                    fileName: $""\""{{__fileName{x.Name}}}\"""");
                if (__content{x.Name}.Headers.ContentDisposition != null)
                {{
                    __content{x.Name}.Headers.ContentDisposition.FileNameStar = null;
                }}
            }}
" : isBinaryArray ? @$"
            for (var __i{x.Name} = 0; __i{x.Name} < request.{x.Name}.Count; __i{x.Name}++)
            {{
                var __content{x.Name} = new global::System.Net.Http.ByteArrayContent(request.{x.Name}[__i{x.Name}]);
{GenerateMultipartBinaryContentTypeAssignment($"__content{x.Name}", null)}
                __httpRequestContent.Add(
                    content: __content{x.Name},
                    name: ""\""{x.Id}\"""",
                    fileName: $""\""file{{__i{x.Name}}}.bin\"""");
                if (__content{x.Name}.Headers.ContentDisposition != null)
                {{
                    __content{x.Name}.Headers.ContentDisposition.FileNameStar = null;
                }}
            }}
" : @$"
            __httpRequestContent.Add(
                content: new global::System.Net.Http.StringContent({SerializePropertyAsString(x)}),
                name: ""\""{x.Id}\"""");
";
    if (x.IsRequired)
    {
        return add;
    }

    var optionalValueExpression = flattenedBinary
        ? x.ParameterName
        : x.Location != null ? x.ParameterName : "request." + x.Name;
    var optionalCondition = flattenedBinary &&
                            multipartContentKind is MultipartBinaryContentKind.Memory or MultipartBinaryContentKind.Sequence &&
                            x.Type.IsBinary
        ? $"{optionalValueExpression} is not null"
        : $"{optionalValueExpression} != {x.ParameterDefaultValue}";

    return $@"
            if ({optionalCondition})
            {{
{add.AddIndent(1)}
            }}";
})
    .Inject()}

            __httpRequest.Content = __httpRequestContent;
");
        }

        if (endPoint.RequestType.IsBinary || endPoint.RequestMediaType == "application/octet-stream")
        {
            // A fresh content instance per attempt (this code runs inside
            // the generated __CreateHttpRequest), so retries resend the
            // same caller-owned memory without copying it.
            var contentExpression = memoryKind == MemoryRequestKind.Raw
                ? $"new global::{endPoint.Settings.Namespace}.AutoSDKReadOnlyMemoryContent(request)"
                : "new global::System.Net.Http.ByteArrayContent(request)";
            return NormalizedString.Create(indentationLevel, $@"
            var __httpRequestContent = {contentExpression};
            __httpRequestContent.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(""{EscapeCSharpStringLiteral(endPoint.RequestMediaType.NormalizeMimeType())}"");
            __httpRequest.Content = __httpRequestContent;
 ");
        }

        if (memoryKind == MemoryRequestKind.Base64Json)
        {
            // A fresh content instance per attempt over the same borrowed
            // memory and the same serialized prefix/suffix, so retries
            // resend the identical body without duplicating it. A null
            // payload sends the model serialization as-is.
            var leaf = GetBase64RequestLeafParameter(endPoint)!.Value;
            var payloadExpression = leaf.Type.CSharpTypeNullability
                ? $"{leaf.ParameterName}!.Value"
                : leaf.ParameterName;
            return NormalizedString.Create(indentationLevel, $@"
            var __httpRequestContent = __base64JsonBody is not null
                ? (global::System.Net.Http.HttpContent)new global::System.Net.Http.StringContent(
                    content: __base64JsonBody,
                    encoding: global::System.Text.Encoding.UTF8,
                    mediaType: ""{endPoint.RequestMediaType}"")
                : new global::{endPoint.Settings.Namespace}.AutoSDKBase64JsonContent(
                    {payloadExpression},
                    __base64JsonPrefix!,
                    __base64JsonSuffix!);
            if (__base64JsonBody is null)
            {{
                __httpRequestContent.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(""{endPoint.RequestMediaType}"");
            }}
            __httpRequest.Content = __httpRequestContent;
 ");
        }

        if (endPoint.RequestMediaType.IsMimeType("application/x-www-form-urlencoded"))
        {
            return GenerateFormUrlEncodedRequestData(endPoint).AddIndent(indentationLevel);
        }

        if (MediaTypeCapabilities.GetRequestSupport(endPoint.RequestMediaType) == MediaTypeTransportSupport.Raw &&
            endPoint.RequestType.CSharpTypeWithoutNullability == "string")
        {
            return NormalizedString.Create(indentationLevel, $@"
            var __httpRequestContent = new global::System.Net.Http.StringContent(
                content: request,
                encoding: global::System.Text.Encoding.UTF8,
                mediaType: ""{EscapeCSharpStringLiteral(endPoint.RequestMediaType.NormalizeMimeType())}"");
            __httpRequest.Content = __httpRequestContent;
 ");
        }

        if (endPoint.RequestMediaType.IsSequentialJsonMimeType())
        {
            return GenerateSequentialJsonRequestData(endPoint).AddIndent(indentationLevel);
        }

        if (ShouldUseSystemNetHttpJsonForRequest(endPoint))
        {
            return GenerateSystemNetHttpJsonRequestData(endPoint).AddIndent(indentationLevel);
        }

        var requestContent = endPoint.RequestType.IsBase64
            ? "global::System.Convert.ToBase64String(request)"
            : jsonSerializer.GenerateSerializeCall(endPoint.RequestType, endPoint.Settings.JsonSerializerContext);

        return NormalizedString.Create(indentationLevel, $@"{TrimmedLine}
            var __httpRequestContentBody = {requestContent};
            var __httpRequestContent = new global::System.Net.Http.StringContent(
                content: __httpRequestContentBody,
                encoding: global::System.Text.Encoding.UTF8,
                mediaType: ""{endPoint.RequestMediaType}"");
            __httpRequest.Content = __httpRequestContent;
 ");
    }

    private static string GenerateFormUrlEncodedRequestData(EndPoint endPoint)
    {
        var parameters = endPoint.Parameters
            .Where(static parameter =>
                parameter.Location == null &&
                !parameter.IsMultiPartFormDataFilename)
            .ToArray();
        var builder = new global::System.Text.StringBuilder();
        builder.AppendLine("            var __formValues = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, string>>();");

        foreach (var parameter in parameters)
        {
            var valueExpression = $"request.{parameter.Name}";
            string add;
            if (parameter.Type.IsArray && !parameter.Type.SubTypes.IsEmpty)
            {
                var itemType = parameter.Type.SubTypes[0].Unbox<TypeData>();
                var itemExpression = GenerateSerializedValueExpression(
                    itemType,
                    "__formItem",
                    isNullableLike: IsNullableLike(itemType),
                    parameter.Settings);
                add = $@"            foreach (var __formItem in {valueExpression})
            {{
                __formValues.Add(new global::System.Collections.Generic.KeyValuePair<string, string>(
                    {parameter.Id.ToCSharpStringLiteral()},
                    {itemExpression}));
            }}";
            }
            else
            {
                var serialized = GenerateSerializedValueExpression(
                    parameter.Type,
                    valueExpression,
                    IsNullableLike(parameter.Type),
                    parameter.Settings);
                add = $@"            __formValues.Add(new global::System.Collections.Generic.KeyValuePair<string, string>(
                {parameter.Id.ToCSharpStringLiteral()},
                {serialized}));";
            }

            if (!parameter.IsRequired)
            {
                add = $@"            if ({valueExpression} != {parameter.ParameterDefaultValue})
            {{
{add.AddIndent(1)}
            }}";
            }

            builder.AppendLine(add);
        }

        builder.AppendLine("            var __httpRequestContent = new global::System.Net.Http.FormUrlEncodedContent(__formValues);");
        builder.AppendLine("            __httpRequest.Content = __httpRequestContent;");
        return builder.ToString().RemoveBlankLinesWhereOnlyWhitespaces();
    }

    private static string GenerateSequentialJsonRequestData(
        EndPoint endPoint)
    {
        var isJsonSequence = endPoint.RequestMediaType.IsMimeType("application/json-seq");
        var itemType = endPoint.RequestType.IsArray && !endPoint.RequestType.SubTypes.IsEmpty
            ? endPoint.RequestType.SubTypes[0].Unbox<TypeData>()
            : endPoint.RequestType;
        var serializedItemExpression = GenerateJsonSerializeExpression(
            type: itemType,
            valueExpression: "__requestItem",
            settings: endPoint.Settings);
        var appendDelimiter = isJsonSequence
            ? @"                __httpRequestContentBuilder.Append('\u001e');
                __httpRequestContentBuilder.Append(__requestItemContent);
                __httpRequestContentBuilder.Append('\n');"
            : @"                if (!__httpRequestContentFirst)
                {
                    __httpRequestContentBuilder.Append('\n');
                }

                __httpRequestContentBuilder.Append(__requestItemContent);
                __httpRequestContentFirst = false;";

        if (endPoint.RequestType.IsArray)
        {
            return NormalizedString.Create($@"
            var __httpRequestContentBuilder = new global::System.Text.StringBuilder();
            {(isJsonSequence ? string.Empty : "var __httpRequestContentFirst = true;")}
            foreach (var __requestItem in request)
            {{
                var __requestItemContent = {serializedItemExpression};
{appendDelimiter}
            }}

            var __httpRequestContent = new global::System.Net.Http.StringContent(
                content: __httpRequestContentBuilder.ToString(),
                encoding: global::System.Text.Encoding.UTF8,
                mediaType: ""{endPoint.RequestMediaType}"");
            __httpRequest.Content = __httpRequestContent;
 ");
        }

        var singleItemBodyExpression = isJsonSequence
            ? "\"\\u001e\" + " + GenerateJsonSerializeExpression(
                type: itemType,
                valueExpression: "request",
                settings: endPoint.Settings) + " + \"\\n\""
            : GenerateJsonSerializeExpression(
                type: itemType,
                valueExpression: "request",
                settings: endPoint.Settings);

        return NormalizedString.Create($@"
            var __httpRequestContentBody = {singleItemBodyExpression};
            var __httpRequestContent = new global::System.Net.Http.StringContent(
                content: __httpRequestContentBody,
                encoding: global::System.Text.Encoding.UTF8,
                mediaType: ""{endPoint.RequestMediaType}"");
            __httpRequest.Content = __httpRequestContent;
 ");
    }

    public static string GenerateExtensionMethod(
        EndPoint endPoint, bool isInterface = false)
    {
        using var builder = new NormalizedPooledStringBuilder(1024);
        AppendExtensionMethod(builder, endPoint, isInterface);
        return builder.ToString();
    }

    private static void AppendExtensionMethod(
        PooledStringBuilder builder,
        EndPoint endPoint,
        bool isInterface = false)
    {
        if (string.IsNullOrWhiteSpace(endPoint.RequestType.CSharpType) ||
            endPoint.RequestType.IsArray ||
            endPoint.RequestType.IsEnum ||
            endPoint.RequestType.IsBase64 ||
            endPoint.RequestType.IsBinary ||
            endPoint.RequestType.CSharpTypeWithoutNullability is "string")
        {
            builder.Append(TrimmedLine);
            return;
        }

        // Skip convenience overload for discriminator base classes where all properties
        // were filtered out — the overload would just construct an empty base instance
        // with no way to specify which variant to use
        if (endPoint.RequestType.IsBaseClass &&
            !endPoint.Parameters.Any(x => x.Location == null))
        {
            builder.Append(TrimmedLine);
            return;
        }

        var taskType = endPoint.RawStream
            ? "global::System.Threading.Tasks.Task<global::System.IO.Stream>"
            : endPoint.EnumerableStream
            ? string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType)
                ? throw new InvalidOperationException($"Streamed responses must have a response type. OperationId: {endPoint.Id}.")
                : $"global::System.Collections.Generic.IAsyncEnumerable<{endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability}>"
            : string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType)
                ? "global::System.Threading.Tasks.Task"
                : $"global::System.Threading.Tasks.Task<{endPoint.SuccessResponse.Type.CSharpTypeWithoutNullability}>";
        var cancellationTokenAttribute = endPoint.EnumerableStream && !isInterface
            ? "[global::System.Runtime.CompilerServices.EnumeratorCancellation] "
            : string.Empty;
        var response = endPoint.EnumerableStream
            ? "var __enumerable = "
            : string.IsNullOrWhiteSpace(endPoint.SuccessResponse.Type.CSharpType)
                ? "await "
                : "return await ";
        var configureAwaitResponse = !endPoint.EnumerableStream
            ? ".ConfigureAwait(false)"
            : string.Empty;
        var parameters = GetExtensionMethodParameters(endPoint).ToList();

        builder.Append($@"{TrimmedLine}
        {endPoint.Summary.ToXmlDocumentationSummary(level: 8)}");
        for (var index = 0; index < parameters.Count; index++)
        {
            var parameter = parameters[index];
            builder.Append('\n');
            builder.Append($"        {parameter.Summary.ToXmlDocumentationForParam(parameter.ParameterName, level: 8)}");
        }
        builder.Append($@"
        /// <param name=""requestOptions"">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name=""cancellationToken"">The token to cancel the operation with</param>
        /// <exception cref=""global::System.InvalidOperationException""></exception>
        {GenerateEndPointAttributes(endPoint)}
        {(isInterface ? "" : "public async ")}{taskType} {endPoint.MethodName}(
");
        var hasParameterDeclaration = false;
        for (var index = 0; index < parameters.Count; index++)
        {
            var parameter = parameters[index];
            if (!parameter.IsRequired || parameter.HasSchemaDefault)
            {
                continue;
            }
            AppendExtensionMethodParameterDeclaration(builder, parameter, hasDefaultValue: false, ref hasParameterDeclaration);
        }
        for (var index = 0; index < parameters.Count; index++)
        {
            var parameter = parameters[index];
            if (parameter.IsRequired && !parameter.HasSchemaDefault)
            {
                continue;
            }
            AppendExtensionMethodParameterDeclaration(builder, parameter, hasDefaultValue: true, ref hasParameterDeclaration);
        }
        if (!hasParameterDeclaration)
        {
            builder.Append(TrimmedLine);
        }
        builder.Append($@"
            global::{endPoint.Settings.Namespace}.AutoSDKRequestOptions? requestOptions = default,
            {cancellationTokenAttribute}global::System.Threading.CancellationToken cancellationToken = default)");
        if (isInterface)
        {
            builder.Append(';');
        }
        else
        {
            builder.Append(@"
        {
");
            builder.Append(GenerateRequestInitialization(
                endPoint,
                "__request",
                x => IsRequestStreamParameter(x) && endPoint.ForcedRequestStreamValue is bool forcedRequestStreamValue
                    ? forcedRequestStreamValue ? "true" : "false"
                    : x.ParameterName));
            builder.Append($@"

            {response}{endPoint.MethodName}(
");
            AppendLocationMethodInvocationArguments(builder, endPoint);
            builder.Append($@"
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken){configureAwaitResponse};
");
            if (endPoint.EnumerableStream)
            {
                builder.Append(@"
            
            await foreach (var __response in __enumerable)
            {
                yield return __response;
            }");
            }
            else
            {
                builder.Append(TrimmedLine);
            }
            builder.Append(@"
        }");
        }
        builder.Append(@"
 ");
    }

    private static void AppendExtensionMethodParameterDeclaration(
        PooledStringBuilder builder,
        MethodParameter parameter,
        bool hasDefaultValue,
        ref bool hasParameterDeclaration)
    {
        if (hasParameterDeclaration)
        {
            builder.Append('\n');
        }
        builder.Append(parameter.DisableDeprecationWarningIfRequired);
        builder.Append('\n');
        builder.Append($"            {parameter.Type.CSharpType} {parameter.ParameterName}");
        if (hasDefaultValue)
        {
            builder.Append($" = {parameter.ParameterDefaultValue}");
        }
        builder.Append(',');
        builder.Append('\n');
        builder.Append(parameter.DisableDeprecationWarningIfRequired);
        hasParameterDeclaration = true;
    }

    private static string GenerateEndPointAttributes(EndPoint endPoint)
    {
        return @$" 
{(endPoint.IsDeprecated ? $@" 
        [global::System.Obsolete(""{(!string.IsNullOrWhiteSpace(endPoint.DeprecationMessage) ? endPoint.DeprecationMessage.ClearForCSharp() : "This method marked as deprecated.")}"")]" : TrimmedLine)}
 
{(endPoint.Settings.UseExperimentalAttributes is
      SdkFeatureUsage.Always or
      SdkFeatureUsage.InSupportedTargetFrameworks &&
    !string.IsNullOrWhiteSpace(endPoint.ExperimentalStage)
            ? $@" 
{(endPoint.Settings.UseExperimentalAttributes is SdkFeatureUsage.InSupportedTargetFrameworks ? @" 
#if NET8_0_OR_GREATER" : TrimmedLine)}
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: ""{endPoint.Settings.Namespace.Replace(".", "_").ToUpperInvariant()}_{endPoint.ExperimentalStage.ToUpperInvariant()}_001"")]
{(endPoint.Settings.UseExperimentalAttributes is SdkFeatureUsage.InSupportedTargetFrameworks ? @" 
#endif" : TrimmedLine)}"
            : TrimmedLine)}";
    }
}
