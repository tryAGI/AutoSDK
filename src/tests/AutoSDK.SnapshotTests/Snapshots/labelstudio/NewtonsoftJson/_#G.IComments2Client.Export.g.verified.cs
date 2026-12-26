//HintName: G.IComments2Client.Export.g.cs
#nullable enable

namespace G
{
    public partial interface IComments2Client
    {
        /// <summary>
        /// ✨ Export comments to CSV<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Export comments to CSV file
        /// </summary>
        /// <param name="annotation"></param>
        /// <param name="annotators"></param>
        /// <param name="draft"></param>
        /// <param name="expandCreatedBy">
        /// Default Value: false
        /// </param>
        /// <param name="projects"></param>
        /// <param name="tz"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> ExportAsync(
            int? annotation = default,
            string? annotators = default,
            int? draft = default,
            bool? expandCreatedBy = default,
            string? projects = default,
            string? tz = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// ✨ Export comments to CSV<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Export comments to CSV file
        /// </summary>
        /// <param name="annotation"></param>
        /// <param name="annotators"></param>
        /// <param name="draft"></param>
        /// <param name="expandCreatedBy">
        /// Default Value: false
        /// </param>
        /// <param name="projects"></param>
        /// <param name="tz"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> ExportAsStreamAsync(
            int? annotation = default,
            string? annotators = default,
            int? draft = default,
            bool? expandCreatedBy = default,
            string? projects = default,
            string? tz = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// ✨ Export comments to CSV<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Export comments to CSV file
        /// </summary>
        /// <param name="annotation"></param>
        /// <param name="annotators"></param>
        /// <param name="draft"></param>
        /// <param name="expandCreatedBy">
        /// Default Value: false
        /// </param>
        /// <param name="projects"></param>
        /// <param name="tz"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::System.IO.Stream>> ExportAsStreamAsResponseAsync(
            int? annotation = default,
            string? annotators = default,
            int? draft = default,
            bool? expandCreatedBy = default,
            string? projects = default,
            string? tz = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// ✨ Export comments to CSV<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Export comments to CSV file
        /// </summary>
        /// <param name="annotation"></param>
        /// <param name="annotators"></param>
        /// <param name="draft"></param>
        /// <param name="expandCreatedBy">
        /// Default Value: false
        /// </param>
        /// <param name="projects"></param>
        /// <param name="tz"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ExportWriteToAsync(

            global::System.Buffers.IBufferWriter<byte> destination,
            int? annotation = default,
            string? annotators = default,
            int? draft = default,
            bool? expandCreatedBy = default,
            string? projects = default,
            string? tz = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// ✨ Export comments to CSV<br/>
        /// &lt;Card href="https://humansignal.com/goenterprise"&gt;<br/>
        ///         &lt;img style="pointer-events: none; margin-left: 0px; margin-right: 0px;" src="https://docs.humansignal.com/images/badge.svg" alt="Label Studio Enterprise badge"/&gt;<br/>
        ///         &lt;p style="margin-top: 10px; font-size: 14px;"&gt;<br/>
        ///             This endpoint is not available in Label Studio Community Edition. [Learn more about Label Studio Enterprise](https://humansignal.com/goenterprise)<br/>
        ///         &lt;/p&gt;<br/>
        ///     &lt;/Card&gt;<br/>
        /// Export comments to CSV file
        /// </summary>
        /// <param name="annotation"></param>
        /// <param name="annotators"></param>
        /// <param name="draft"></param>
        /// <param name="expandCreatedBy">
        /// Default Value: false
        /// </param>
        /// <param name="projects"></param>
        /// <param name="tz"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<byte[]>> ExportAsResponseAsync(
            int? annotation = default,
            string? annotators = default,
            int? draft = default,
            bool? expandCreatedBy = default,
            string? projects = default,
            string? tz = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}