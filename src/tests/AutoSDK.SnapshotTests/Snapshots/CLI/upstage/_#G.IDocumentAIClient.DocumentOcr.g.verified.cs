//HintName: G.IDocumentAIClient.DocumentOcr.g.cs
#nullable enable

namespace G
{
    public partial interface IDocumentAIClient
    {
        /// <summary>
        /// Document OCR<br/>
        /// Performs Optical Character Recognition (OCR) on documents.<br/>
        /// Extracts text content with word-level bounding boxes and confidence scores.<br/>
        /// Supports PDF and image files.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.OcrResponse> DocumentOcrAsync(

            global::G.DocumentOcrRequest request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Document OCR<br/>
        /// Performs Optical Character Recognition (OCR) on documents.<br/>
        /// Extracts text content with word-level bounding boxes and confidence scores.<br/>
        /// Supports PDF and image files.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.OcrResponse>> DocumentOcrAsResponseAsync(

            global::G.DocumentOcrRequest request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Document OCR<br/>
        /// Performs Optical Character Recognition (OCR) on documents.<br/>
        /// Extracts text content with word-level bounding boxes and confidence scores.<br/>
        /// Supports PDF and image files.
        /// </summary>
        /// <param name="document">
        /// The document file to perform OCR on (PDF, PNG, JPG, JPEG, BMP, TIFF).
        /// </param>
        /// <param name="documentname">
        /// The document file to perform OCR on (PDF, PNG, JPG, JPEG, BMP, TIFF).
        /// </param>
        /// <param name="model">
        /// The model to use for OCR.<br/>
        /// Default: ocr<br/>
        /// Default Value: ocr
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::G.OcrResponse> DocumentOcrAsync(
            byte[] document,
            string documentname,
            string? model = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Document OCR<br/>
        /// Performs Optical Character Recognition (OCR) on documents.<br/>
        /// Extracts text content with word-level bounding boxes and confidence scores.<br/>
        /// Supports PDF and image files.
        /// </summary>
        /// <param name="document">
        /// The document file to perform OCR on (PDF, PNG, JPG, JPEG, BMP, TIFF).
        /// </param>
        /// <param name="documentname">
        /// The document file to perform OCR on (PDF, PNG, JPG, JPEG, BMP, TIFF).
        /// </param>
        /// <param name="model">
        /// The model to use for OCR.<br/>
        /// Default: ocr<br/>
        /// Default Value: ocr
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.OcrResponse> DocumentOcrAsync(
            global::System.IO.Stream document,
            string documentname,
            string? model = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Document OCR<br/>
        /// Performs Optical Character Recognition (OCR) on documents.<br/>
        /// Extracts text content with word-level bounding boxes and confidence scores.<br/>
        /// Supports PDF and image files.
        /// </summary>
        /// <param name="document">
        /// The document file to perform OCR on (PDF, PNG, JPG, JPEG, BMP, TIFF).
        /// </param>
        /// <param name="documentname">
        /// The document file to perform OCR on (PDF, PNG, JPG, JPEG, BMP, TIFF).
        /// </param>
        /// <param name="model">
        /// The model to use for OCR.<br/>
        /// Default: ocr<br/>
        /// Default Value: ocr
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.OcrResponse>> DocumentOcrAsResponseAsync(
            global::System.IO.Stream document,
            string documentname,
            string? model = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Document OCR<br/>
        /// Performs Optical Character Recognition (OCR) on documents.<br/>
        /// Extracts text content with word-level bounding boxes and confidence scores.<br/>
        /// Supports PDF and image files.
        /// </summary>
        /// <param name="document">
        /// The memory to send as the multipart 'document' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="documentname">
        /// The document file to perform OCR on (PDF, PNG, JPG, JPEG, BMP, TIFF).
        /// </param>
        /// <param name="model">
        /// The model to use for OCR.<br/>
        /// Default: ocr<br/>
        /// Default Value: ocr
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.OcrResponse> DocumentOcrAsync(
            global::System.ReadOnlyMemory<byte> document,
            string documentname,
            string? model = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Document OCR<br/>
        /// Performs Optical Character Recognition (OCR) on documents.<br/>
        /// Extracts text content with word-level bounding boxes and confidence scores.<br/>
        /// Supports PDF and image files.
        /// </summary>
        /// <param name="document">
        /// The sequence to send as the multipart 'document' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="documentname">
        /// The document file to perform OCR on (PDF, PNG, JPG, JPEG, BMP, TIFF).
        /// </param>
        /// <param name="model">
        /// The model to use for OCR.<br/>
        /// Default: ocr<br/>
        /// Default Value: ocr
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.OcrResponse> DocumentOcrAsync(
            global::System.Buffers.ReadOnlySequence<byte> document,
            string documentname,
            string? model = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}