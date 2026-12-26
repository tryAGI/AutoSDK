//HintName: G.IAttachmentsClient.UploadAttachment.g.cs
#nullable enable

namespace G
{
    public partial interface IAttachmentsClient
    {
        /// <summary>
        /// Upload attachment to MinIO<br/>
        /// Upload attachment to MinIO
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="projectName">
        /// If null, the default project is used
        /// </param>
        /// <param name="mimeType"></param>
        /// <param name="entityType"></param>
        /// <param name="entityId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task UploadAttachmentAsync(
            string fileName,
            global::G.UploadAttachmentEntityType entityType,
            global::System.Guid entityId,

            byte[] request,
            string? projectName = default,
            string? mimeType = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload attachment to MinIO<br/>
        /// Upload attachment to MinIO
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="projectName">
        /// If null, the default project is used
        /// </param>
        /// <param name="mimeType"></param>
        /// <param name="entityType"></param>
        /// <param name="entityId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse> UploadAttachmentAsResponseAsync(
            string fileName,
            global::G.UploadAttachmentEntityType entityType,
            global::System.Guid entityId,

            byte[] request,
            string? projectName = default,
            string? mimeType = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload attachment to MinIO<br/>
        /// Upload attachment to MinIO
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="projectName">
        /// If null, the default project is used
        /// </param>
        /// <param name="mimeType"></param>
        /// <param name="entityType"></param>
        /// <param name="entityId"></param>
        /// <param name="request">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task UploadAttachmentAsync(
            string fileName,
            global::G.UploadAttachmentEntityType entityType,
            global::System.Guid entityId,

            global::System.ReadOnlyMemory<byte> request,
            string? projectName = default,
            string? mimeType = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}