//HintName: G.IFilesClient.DownloadFile.g.cs
#nullable enable

namespace G
{
    public partial interface IFilesClient
    {
        /// <summary>
        /// Download file<br/>
        /// Download a specific file by its ID.<br/>
        /// Args:<br/>
        ///     file_id: The ID of the file to download.<br/>
        /// Returns:<br/>
        ///     FileStreamResponse: The response containing the file to be downloaded.
        /// </summary>
        /// <param name="fileId">
        /// The ID of the file to download
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> DownloadFileAsync(
            global::System.Guid fileId,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download file<br/>
        /// Download a specific file by its ID.<br/>
        /// Args:<br/>
        ///     file_id: The ID of the file to download.<br/>
        /// Returns:<br/>
        ///     FileStreamResponse: The response containing the file to be downloaded.
        /// </summary>
        /// <param name="fileId">
        /// The ID of the file to download
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> DownloadFileAsStreamAsync(
            global::System.Guid fileId,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download file<br/>
        /// Download a specific file by its ID.<br/>
        /// Args:<br/>
        ///     file_id: The ID of the file to download.<br/>
        /// Returns:<br/>
        ///     FileStreamResponse: The response containing the file to be downloaded.
        /// </summary>
        /// <param name="fileId">
        /// The ID of the file to download
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::System.IO.Stream>> DownloadFileAsStreamAsResponseAsync(
            global::System.Guid fileId,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download file<br/>
        /// Download a specific file by its ID.<br/>
        /// Args:<br/>
        ///     file_id: The ID of the file to download.<br/>
        /// Returns:<br/>
        ///     FileStreamResponse: The response containing the file to be downloaded.
        /// </summary>
        /// <param name="fileId">
        /// The ID of the file to download
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> DownloadFileWriteToAsync(
            global::System.Guid fileId,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download file<br/>
        /// Download a specific file by its ID.<br/>
        /// Args:<br/>
        ///     file_id: The ID of the file to download.<br/>
        /// Returns:<br/>
        ///     FileStreamResponse: The response containing the file to be downloaded.
        /// </summary>
        /// <param name="fileId">
        /// The ID of the file to download
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<byte[]>> DownloadFileAsResponseAsync(
            global::System.Guid fileId,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}