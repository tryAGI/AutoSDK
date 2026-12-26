//HintName: G.IStyleClient.CreateStyle.g.cs
#nullable enable

namespace G
{
    public partial interface IStyleClient
    {
        /// <summary>
        /// Create Style
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.CreateStyleResponse> CreateStyleAsync(

            global::G.CreateStyleRequest request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Style
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.CreateStyleResponse>> CreateStyleAsResponseAsync(

            global::G.CreateStyleRequest request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Style
        /// </summary>
        /// <param name="images"></param>
        /// <param name="style"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::G.CreateStyleResponse> CreateStyleAsync(
            global::System.Collections.Generic.IList<byte[]> images,
            global::G.ImageStyle style,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Style
        /// </summary>
        /// <param name="images">
        /// The streams to send as multipart 'images' file parts.
        /// </param>
        /// <param name="imagesFileNames">
        /// Optional file names to use for the multipart 'images' file parts.
        /// </param>
        /// <param name="style"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.CreateStyleResponse> CreateStyleAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> images,
            global::G.ImageStyle style,
            global::System.Collections.Generic.IReadOnlyList<string>? imagesFileNames = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Style
        /// </summary>
        /// <param name="images">
        /// The streams to send as multipart 'images' file parts.
        /// </param>
        /// <param name="imagesFileNames">
        /// Optional file names to use for the multipart 'images' file parts.
        /// </param>
        /// <param name="style"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.CreateStyleResponse>> CreateStyleAsResponseAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> images,
            global::G.ImageStyle style,
            global::System.Collections.Generic.IReadOnlyList<string>? imagesFileNames = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Style
        /// </summary>
        /// <param name="images">
        /// The memory parts to send as multipart 'images' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagesFileNames">
        /// Optional file names to use for the multipart 'images' file parts.
        /// </param>
        /// <param name="style"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.CreateStyleResponse> CreateStyleAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> images,
            global::G.ImageStyle style,
            global::System.Collections.Generic.IReadOnlyList<string>? imagesFileNames = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Style
        /// </summary>
        /// <param name="images">
        /// The sequence parts to send as multipart 'images' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagesFileNames">
        /// Optional file names to use for the multipart 'images' file parts.
        /// </param>
        /// <param name="style"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.CreateStyleResponse> CreateStyleAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> images,
            global::G.ImageStyle style,
            global::System.Collections.Generic.IReadOnlyList<string>? imagesFileNames = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}