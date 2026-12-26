//HintName: G.IOtlpClient.IngestOtlpTracesWithProtobufAsBytes.g.cs
#nullable enable

namespace G
{
    public partial interface IOtlpClient
    {
        /// <summary>
        /// Ingest Traces (OTLP)<br/>
        /// Ingest OpenTelemetry traces using the standard OTLP/HTTP protocol.<br/>
        /// This endpoint accepts an `ExportTraceServiceRequest` as defined by the [OpenTelemetry specification](https://opentelemetry.io/docs/specs/otel/protocol/otlp/#otlphttp). Spans carrying [GenAI semantic convention](https://opentelemetry.io/docs/specs/semconv/gen-ai/) attributes are automatically converted into PromptLayer request logs.<br/>
        /// Supported content types:<br/>
        /// - `application/x-protobuf` — binary protobuf encoding (recommended)<br/>
        /// - `application/json` — JSON encoding<br/>
        /// Gzip `Content-Encoding` is supported for both formats.<br/>
        /// Spans can include `promptlayer.prompt.name` (or `promptlayer.prompt.id`) and `promptlayer.prompt.version` (or `promptlayer.prompt.label`) attributes to link the generated request log to an existing prompt template in your workspace.
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> IngestOtlpTracesWithProtobufAsBytesAsync(
            global::G.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::G.IngestOtlpTracesContentEncoding? contentEncoding = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)<br/>
        /// Ingest OpenTelemetry traces using the standard OTLP/HTTP protocol.<br/>
        /// This endpoint accepts an `ExportTraceServiceRequest` as defined by the [OpenTelemetry specification](https://opentelemetry.io/docs/specs/otel/protocol/otlp/#otlphttp). Spans carrying [GenAI semantic convention](https://opentelemetry.io/docs/specs/semconv/gen-ai/) attributes are automatically converted into PromptLayer request logs.<br/>
        /// Supported content types:<br/>
        /// - `application/x-protobuf` — binary protobuf encoding (recommended)<br/>
        /// - `application/json` — JSON encoding<br/>
        /// Gzip `Content-Encoding` is supported for both formats.<br/>
        /// Spans can include `promptlayer.prompt.name` (or `promptlayer.prompt.id`) and `promptlayer.prompt.version` (or `promptlayer.prompt.label`) attributes to link the generated request log to an existing prompt template in your workspace.
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> IngestOtlpTracesWithProtobufAsBytesAsStreamAsync(
            global::G.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::G.IngestOtlpTracesContentEncoding? contentEncoding = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)<br/>
        /// Ingest OpenTelemetry traces using the standard OTLP/HTTP protocol.<br/>
        /// This endpoint accepts an `ExportTraceServiceRequest` as defined by the [OpenTelemetry specification](https://opentelemetry.io/docs/specs/otel/protocol/otlp/#otlphttp). Spans carrying [GenAI semantic convention](https://opentelemetry.io/docs/specs/semconv/gen-ai/) attributes are automatically converted into PromptLayer request logs.<br/>
        /// Supported content types:<br/>
        /// - `application/x-protobuf` — binary protobuf encoding (recommended)<br/>
        /// - `application/json` — JSON encoding<br/>
        /// Gzip `Content-Encoding` is supported for both formats.<br/>
        /// Spans can include `promptlayer.prompt.name` (or `promptlayer.prompt.id`) and `promptlayer.prompt.version` (or `promptlayer.prompt.label`) attributes to link the generated request log to an existing prompt template in your workspace.
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::System.IO.Stream>> IngestOtlpTracesWithProtobufAsBytesAsStreamAsResponseAsync(
            global::G.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::G.IngestOtlpTracesContentEncoding? contentEncoding = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)<br/>
        /// Ingest OpenTelemetry traces using the standard OTLP/HTTP protocol.<br/>
        /// This endpoint accepts an `ExportTraceServiceRequest` as defined by the [OpenTelemetry specification](https://opentelemetry.io/docs/specs/otel/protocol/otlp/#otlphttp). Spans carrying [GenAI semantic convention](https://opentelemetry.io/docs/specs/semconv/gen-ai/) attributes are automatically converted into PromptLayer request logs.<br/>
        /// Supported content types:<br/>
        /// - `application/x-protobuf` — binary protobuf encoding (recommended)<br/>
        /// - `application/json` — JSON encoding<br/>
        /// Gzip `Content-Encoding` is supported for both formats.<br/>
        /// Spans can include `promptlayer.prompt.name` (or `promptlayer.prompt.id`) and `promptlayer.prompt.version` (or `promptlayer.prompt.label`) attributes to link the generated request log to an existing prompt template in your workspace.
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> IngestOtlpTracesWithProtobufAsBytesWriteToAsync(
            global::G.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::G.IngestOtlpTracesContentEncoding? contentEncoding = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)<br/>
        /// Ingest OpenTelemetry traces using the standard OTLP/HTTP protocol.<br/>
        /// This endpoint accepts an `ExportTraceServiceRequest` as defined by the [OpenTelemetry specification](https://opentelemetry.io/docs/specs/otel/protocol/otlp/#otlphttp). Spans carrying [GenAI semantic convention](https://opentelemetry.io/docs/specs/semconv/gen-ai/) attributes are automatically converted into PromptLayer request logs.<br/>
        /// Supported content types:<br/>
        /// - `application/x-protobuf` — binary protobuf encoding (recommended)<br/>
        /// - `application/json` — JSON encoding<br/>
        /// Gzip `Content-Encoding` is supported for both formats.<br/>
        /// Spans can include `promptlayer.prompt.name` (or `promptlayer.prompt.id`) and `promptlayer.prompt.version` (or `promptlayer.prompt.label`) attributes to link the generated request log to an existing prompt template in your workspace.
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<byte[]>> IngestOtlpTracesWithProtobufAsBytesAsResponseAsync(
            global::G.IngestOtlpTracesContentType contentType,

            byte[] request,
            global::G.IngestOtlpTracesContentEncoding? contentEncoding = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)<br/>
        /// Ingest OpenTelemetry traces using the standard OTLP/HTTP protocol.<br/>
        /// This endpoint accepts an `ExportTraceServiceRequest` as defined by the [OpenTelemetry specification](https://opentelemetry.io/docs/specs/otel/protocol/otlp/#otlphttp). Spans carrying [GenAI semantic convention](https://opentelemetry.io/docs/specs/semconv/gen-ai/) attributes are automatically converted into PromptLayer request logs.<br/>
        /// Supported content types:<br/>
        /// - `application/x-protobuf` — binary protobuf encoding (recommended)<br/>
        /// - `application/json` — JSON encoding<br/>
        /// Gzip `Content-Encoding` is supported for both formats.<br/>
        /// Spans can include `promptlayer.prompt.name` (or `promptlayer.prompt.id`) and `promptlayer.prompt.version` (or `promptlayer.prompt.label`) attributes to link the generated request log to an existing prompt template in your workspace.
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="request">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> IngestOtlpTracesWithProtobufAsBytesAsync(
            global::G.IngestOtlpTracesContentType contentType,

            global::System.ReadOnlyMemory<byte> request,
            global::G.IngestOtlpTracesContentEncoding? contentEncoding = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Ingest Traces (OTLP)<br/>
        /// Ingest OpenTelemetry traces using the standard OTLP/HTTP protocol.<br/>
        /// This endpoint accepts an `ExportTraceServiceRequest` as defined by the [OpenTelemetry specification](https://opentelemetry.io/docs/specs/otel/protocol/otlp/#otlphttp). Spans carrying [GenAI semantic convention](https://opentelemetry.io/docs/specs/semconv/gen-ai/) attributes are automatically converted into PromptLayer request logs.<br/>
        /// Supported content types:<br/>
        /// - `application/x-protobuf` — binary protobuf encoding (recommended)<br/>
        /// - `application/json` — JSON encoding<br/>
        /// Gzip `Content-Encoding` is supported for both formats.<br/>
        /// Spans can include `promptlayer.prompt.name` (or `promptlayer.prompt.id`) and `promptlayer.prompt.version` (or `promptlayer.prompt.label`) attributes to link the generated request log to an existing prompt template in your workspace.
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="contentEncoding"></param>
        /// <param name="request">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> IngestOtlpTracesWithProtobufAsBytesWriteToAsync(
            global::G.IngestOtlpTracesContentType contentType,

            global::System.ReadOnlyMemory<byte> request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::G.IngestOtlpTracesContentEncoding? contentEncoding = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}