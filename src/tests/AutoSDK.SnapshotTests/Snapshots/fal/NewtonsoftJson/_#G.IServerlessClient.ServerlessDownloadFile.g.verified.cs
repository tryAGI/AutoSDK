//HintName: G.IServerlessClient.ServerlessDownloadFile.g.cs
#nullable enable

namespace G
{
    public partial interface IServerlessClient
    {
        /// <summary>
        /// Download file<br/>
        /// Downloads a file by its path. Proxies the underlying storage response.
        /// </summary>
        /// <param name="file">
        /// Path of the file to download<br/>
        /// Example: datasets/images/cat.jpg
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ServerlessDownloadFileAsync(
            string file,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download file<br/>
        /// Downloads a file by its path. Proxies the underlying storage response.
        /// </summary>
        /// <param name="file">
        /// Path of the file to download<br/>
        /// Example: datasets/images/cat.jpg
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ServerlessDownloadFileAsStreamAsync(
            string file,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download file<br/>
        /// Downloads a file by its path. Proxies the underlying storage response.
        /// </summary>
        /// <param name="file">
        /// Path of the file to download<br/>
        /// Example: datasets/images/cat.jpg
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::System.IO.Stream>> ServerlessDownloadFileAsStreamAsResponseAsync(
            string file,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download file<br/>
        /// Downloads a file by its path. Proxies the underlying storage response.
        /// </summary>
        /// <param name="file">
        /// Path of the file to download<br/>
        /// Example: datasets/images/cat.jpg
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ServerlessDownloadFileWriteToAsync(
            string file,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Download file<br/>
        /// Downloads a file by its path. Proxies the underlying storage response.
        /// </summary>
        /// <param name="file">
        /// Path of the file to download<br/>
        /// Example: datasets/images/cat.jpg
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<byte[]>> ServerlessDownloadFileAsResponseAsync(
            string file,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}