//HintName: G.IFilesClient.FilesApiRoutesUploadFile.g.cs
#nullable enable

namespace G
{
    public partial interface IFilesClient
    {
        /// <summary>
        /// Upload File<br/>
        /// Upload a file that can be used across various endpoints.<br/>
        /// The size of individual files can be a maximum of 512 MB. The Fine-tuning API only supports .jsonl files.<br/>
        /// Please contact us if you need to increase these storage limits.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.UploadFileOut> FilesApiRoutesUploadFileAsync(

            global::G.FilesApiRoutesUploadFileRequest request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload File<br/>
        /// Upload a file that can be used across various endpoints.<br/>
        /// The size of individual files can be a maximum of 512 MB. The Fine-tuning API only supports .jsonl files.<br/>
        /// Please contact us if you need to increase these storage limits.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.UploadFileOut>> FilesApiRoutesUploadFileAsResponseAsync(

            global::G.FilesApiRoutesUploadFileRequest request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload File<br/>
        /// Upload a file that can be used across various endpoints.<br/>
        /// The size of individual files can be a maximum of 512 MB. The Fine-tuning API only supports .jsonl files.<br/>
        /// Please contact us if you need to increase these storage limits.
        /// </summary>
        /// <param name="file">
        /// The File object (not file name) to be uploaded.<br/>
        ///  To upload a file and specify a custom file name you should format your request as such:<br/>
        ///  ```bash<br/>
        ///  file=@path/to/your/file.jsonl;filename=custom_name.jsonl<br/>
        ///  ```<br/>
        ///  Otherwise, you can just keep the original file name:<br/>
        ///  ```bash<br/>
        ///  file=@path/to/your/file.jsonl<br/>
        ///  ```
        /// </param>
        /// <param name="filename">
        /// The File object (not file name) to be uploaded.<br/>
        ///  To upload a file and specify a custom file name you should format your request as such:<br/>
        ///  ```bash<br/>
        ///  file=@path/to/your/file.jsonl;filename=custom_name.jsonl<br/>
        ///  ```<br/>
        ///  Otherwise, you can just keep the original file name:<br/>
        ///  ```bash<br/>
        ///  file=@path/to/your/file.jsonl<br/>
        ///  ```
        /// </param>
        /// <param name="purpose"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::G.UploadFileOut> FilesApiRoutesUploadFileAsync(
            byte[] file,
            string filename,
            global::G.FilePurpose? purpose = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload File<br/>
        /// Upload a file that can be used across various endpoints.<br/>
        /// The size of individual files can be a maximum of 512 MB. The Fine-tuning API only supports .jsonl files.<br/>
        /// Please contact us if you need to increase these storage limits.
        /// </summary>
        /// <param name="file">
        /// The File object (not file name) to be uploaded.<br/>
        /// To upload a file and specify a custom file name you should format your request as such:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl;filename=custom_name.jsonl<br/>
        /// ```<br/>
        /// Otherwise, you can just keep the original file name:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl<br/>
        /// ```
        /// </param>
        /// <param name="filename">
        /// The File object (not file name) to be uploaded.<br/>
        /// To upload a file and specify a custom file name you should format your request as such:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl;filename=custom_name.jsonl<br/>
        /// ```<br/>
        /// Otherwise, you can just keep the original file name:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl<br/>
        /// ```
        /// </param>
        /// <param name="purpose"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.UploadFileOut> FilesApiRoutesUploadFileAsync(
            global::System.IO.Stream file,
            string filename,
            global::G.FilePurpose? purpose = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload File<br/>
        /// Upload a file that can be used across various endpoints.<br/>
        /// The size of individual files can be a maximum of 512 MB. The Fine-tuning API only supports .jsonl files.<br/>
        /// Please contact us if you need to increase these storage limits.
        /// </summary>
        /// <param name="file">
        /// The File object (not file name) to be uploaded.<br/>
        /// To upload a file and specify a custom file name you should format your request as such:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl;filename=custom_name.jsonl<br/>
        /// ```<br/>
        /// Otherwise, you can just keep the original file name:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl<br/>
        /// ```
        /// </param>
        /// <param name="filename">
        /// The File object (not file name) to be uploaded.<br/>
        /// To upload a file and specify a custom file name you should format your request as such:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl;filename=custom_name.jsonl<br/>
        /// ```<br/>
        /// Otherwise, you can just keep the original file name:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl<br/>
        /// ```
        /// </param>
        /// <param name="purpose"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.UploadFileOut>> FilesApiRoutesUploadFileAsResponseAsync(
            global::System.IO.Stream file,
            string filename,
            global::G.FilePurpose? purpose = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload File<br/>
        /// Upload a file that can be used across various endpoints.<br/>
        /// The size of individual files can be a maximum of 512 MB. The Fine-tuning API only supports .jsonl files.<br/>
        /// Please contact us if you need to increase these storage limits.
        /// </summary>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The File object (not file name) to be uploaded.<br/>
        /// To upload a file and specify a custom file name you should format your request as such:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl;filename=custom_name.jsonl<br/>
        /// ```<br/>
        /// Otherwise, you can just keep the original file name:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl<br/>
        /// ```
        /// </param>
        /// <param name="purpose"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.UploadFileOut> FilesApiRoutesUploadFileAsync(
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            global::G.FilePurpose? purpose = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload File<br/>
        /// Upload a file that can be used across various endpoints.<br/>
        /// The size of individual files can be a maximum of 512 MB. The Fine-tuning API only supports .jsonl files.<br/>
        /// Please contact us if you need to increase these storage limits.
        /// </summary>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The File object (not file name) to be uploaded.<br/>
        /// To upload a file and specify a custom file name you should format your request as such:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl;filename=custom_name.jsonl<br/>
        /// ```<br/>
        /// Otherwise, you can just keep the original file name:<br/>
        /// ```bash<br/>
        /// file=@path/to/your/file.jsonl<br/>
        /// ```
        /// </param>
        /// <param name="purpose"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.UploadFileOut> FilesApiRoutesUploadFileAsync(
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            global::G.FilePurpose? purpose = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}