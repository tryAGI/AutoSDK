//HintName: G.IFileScanningClient.UploadFileChunk.g.cs
#nullable enable

namespace G
{
    public partial interface IFileScanningClient
    {
        /// <summary>
        /// Upload a file chunk<br/>
        /// Uploads a chunk of file data to the specified upload session.<br/>
        /// Use the X-Upload-Offset header to indicate the byte offset.
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="xUploadOffset"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task UploadFileChunkAsync(
            global::System.Guid fileId,
            long xUploadOffset,

            byte[] request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload a file chunk<br/>
        /// Uploads a chunk of file data to the specified upload session.<br/>
        /// Use the X-Upload-Offset header to indicate the byte offset.
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="xUploadOffset"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse> UploadFileChunkAsResponseAsync(
            global::System.Guid fileId,
            long xUploadOffset,

            byte[] request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload a file chunk<br/>
        /// Uploads a chunk of file data to the specified upload session.<br/>
        /// Use the X-Upload-Offset header to indicate the byte offset.
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="xUploadOffset"></param>
        /// <param name="request">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task UploadFileChunkAsync(
            global::System.Guid fileId,
            long xUploadOffset,

            global::System.ReadOnlyMemory<byte> request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}