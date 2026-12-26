//HintName: G.IApi.FilesGet.g.cs
#nullable enable

namespace G
{
    public partial interface IApi
    {
        /// <summary>
        /// Gets the metadata for the given `File`.
        /// </summary>
        /// <param name="filesId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.File> FilesGetAsync(
            string filesId,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Gets the metadata for the given `File`.
        /// </summary>
        /// <param name="filesId"></param>
        /// <param name="destination">The buffer writer the declared base64 payload is decoded into incrementally, without materializing the response model or a payload array. Array payloads concatenate in document order; a missing or null payload writes nothing. If the call fails after some payload was decoded, the destination may already contain a partial payload.</param>
        /// <returns>The number of payload bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> FilesGetWriteToAsync(
            string filesId,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Gets the metadata for the given `File`.
        /// </summary>
        /// <param name="filesId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.File>> FilesGetAsResponseAsync(
            string filesId,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}