using System.Collections.Immutable;
using AutoSDK.Extensions;

namespace AutoSDK.Models;

public record struct EndPoint(
    string Id,
    string ClassName,
    string NotAsyncMethodName,
    string MethodName,
    string CliCommandClassName,
    string FileNameWithoutExtension,
    string InterfaceFileNameWithoutExtension,
    Tag Tag,
    string BaseUrl,
    StreamFormat StreamFormat,
    string Path,
    string RequestMediaType,
    EquatableArray<MethodParameter> Parameters,
    EndPointResponse SuccessResponse,
    EquatableArray<EndPointResponse> ErrorResponses,
    EquatableArray<Authorization> Authorizations,
    EquatableArray<AuthorizationRequirementSet> AuthorizationRequirements,
    EquatableArray<MethodParameter> QueryParameters,
    System.Net.Http.HttpMethod HttpMethod,
    ContentType ContentType,
    string Summary,
    string Description,
    string BaseUrlSummary,
    string CliAction,
    string CliCommandName,
    Settings Settings,
    Settings GlobalSettings,
    bool IsDeprecated,
    string DeprecationMessage,
    string ExperimentalStage,
    TypeData RequestType,
    TypeData RequestInitializationType,
    bool? ForcedRequestStreamValue,
    string StreamTerminator,
    string Remarks,
    bool GenerateResponseWrapper,
    EquatableArray<PollingOperation> PollingOperations,
    EquatableArray<ServerOption> Servers = default,
    bool HasServerOverride = false,
    bool UsesServerSelectionSupport = false,
    bool ClientUsesServerSelectionSupport = false,
    bool HasLocationHeaderOnSuccess = false,
    LocationWaitCompanion LocationWaitCompanion = default,
    PageableMetadata PageableMetadata = default,
    bool HasCallScopedSecurity = false,
    string AcceptMediaType = "",
    string PaginationItemsPropertyId = "",
    string PaginationNextUrlPropertyPath = ""
)
{
    public EquatableArray<EndPointResponse> SuccessResponses { get; set; }

    /// <summary>
    /// Whether the JSON success response declares exactly one base64
    /// (<c>format: byte</c>) payload whose location is provable from the
    /// schema, so a sink variant can decode it into a caller-provided
    /// buffer writer. See <see cref="Base64ResponsePath"/>.
    /// </summary>
    public bool HasBase64ResponsePayload { get; set; }

    /// <summary>
    /// Path segments to the declared base64 payload, encoded so the array
    /// stays equatable: <c>"A"</c> matches any array element or map value,
    /// any other segment is <c>"P"</c> followed by the exact property name.
    /// Empty when the response body itself is the payload. Meaningful only
    /// when <see cref="HasBase64ResponsePayload"/> is true.
    /// </summary>
    public EquatableArray<string> Base64ResponsePath { get; set; }

    /// <summary>
    /// Whether the JSON request body declares exactly one base64
    /// (<c>format: byte</c>) payload as a direct, required property of the
    /// request model, so an overload can take that payload as caller-owned
    /// <c>ReadOnlyMemory&lt;byte&gt;</c> and splice it into the serialized
    /// body without materializing a payload array or the whole base64
    /// string. See <see cref="Base64RequestPropertyId"/>.
    /// </summary>
    public bool HasBase64RequestPayload { get; set; }

    /// <summary>
    /// The schema property name of the declared base64 request payload.
    /// Meaningful only when <see cref="HasBase64RequestPayload"/> is true.
    /// </summary>
    public string Base64RequestPropertyId { get; set; } = string.Empty;

    public bool HasHeterogeneousSuccessResponses => !SuccessResponses.IsEmpty;

    public string JsonSerializerContextOverride { get; set; } = string.Empty;

    public bool Stream => StreamFormat != StreamFormat.None;
    public bool RawStream => StreamFormat == StreamFormat.Binary;
    public bool EnumerableStream => Stream && !RawStream;
    public bool IsMultipartFormData => RequestMediaType.IsMimeType("multipart/form-data");
    public bool HasLocationWaitCompanion => !string.IsNullOrEmpty(LocationWaitCompanion.SiblingMethodName);
    public bool HasPageableHelper => PageableMetadata.Style != PageableStyle.None;
}

public enum PageableStyle
{
    None,
    Offset,
    Cursor,
    NextUrl,
}

public record struct PageableMetadata(
    PageableStyle Style,
    string PageParameterName,
    string ItemsPropertyName,
    TypeData ItemType,
    string NextCursorPropertyName = "",
    string HasMorePropertyName = "",
    bool HasMorePropertyIsNullable = false,
    string LinksPropertyName = "")
{
    public static PageableMetadata Empty => new(
        Style: PageableStyle.None,
        PageParameterName: string.Empty,
        ItemsPropertyName: string.Empty,
        ItemType: TypeData.Default,
        NextCursorPropertyName: string.Empty,
        HasMorePropertyName: string.Empty,
        HasMorePropertyIsNullable: false);
}

public record struct LocationWaitCompanion(
    string SiblingMethodName,
    string SiblingPollingMethodName,
    string SiblingPath,
    string SiblingIdParameterName,
    TypeData SiblingReturnType)
{
    public static LocationWaitCompanion Empty => new(
        SiblingMethodName: string.Empty,
        SiblingPollingMethodName: string.Empty,
        SiblingPath: string.Empty,
        SiblingIdParameterName: string.Empty,
        SiblingReturnType: TypeData.Default);
}
