//HintName: G.ChunkClient.ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes.g.cs

#nullable enable

namespace G
{
    public partial class ChunkClient
    {


        private static readonly global::G.EndPointSecurityRequirement s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirement0 =
            new global::G.EndPointSecurityRequirement
            {
                Authorizations = new global::G.EndPointAuthorizationRequirement[]
                {                    new global::G.EndPointAuthorizationRequirement
                    {
                        Type = "",
                        SchemeId = "APIKeyAuth",
                        Location = "",
                        Name = "",
                        FriendlyName = "Authorization",
                    },
                },
            };
        private static readonly global::G.EndPointSecurityRequirement[] s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements =
            new global::G.EndPointSecurityRequirement[]
            {                s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirement0,
            };
        partial void PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost request);
        partial void PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost request);
        partial void ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref byte[] content);

        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<byte[]> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync(

            global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::System.IO.Stream> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsStreamAsync(

            global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < request.Files.Count; __iFiles++)
                            {
                                var __contentFiles = new global::System.Net.Http.ByteArrayContent(request.Files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"file{__iFiles}.bin\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                try
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            try
                            {
                                __response.EnsureSuccessStatusCode();

                                var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                return new global::G.ResponseStream(__response, __content);
                            }
                            catch (global::System.OperationCanceledException)
                            {
                                throw;
                            }
                            catch (global::System.Exception __ex)
                            {
                                string? __content = null;
                                try
                                {
                                    __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);
                                }
                                catch (global::System.Exception)
                                {
                                }

                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __ex,
                                    responseBody: __content,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                }
                catch
                {
                    __response.Dispose();
                    throw;
                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::System.IO.Stream>> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsStreamAsResponseAsync(

            global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < request.Files.Count; __iFiles++)
                            {
                                var __contentFiles = new global::System.Net.Http.ByteArrayContent(request.Files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"file{__iFiles}.bin\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                try
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            try
                            {
                                __response.EnsureSuccessStatusCode();

                                var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                return new global::G.AutoSDKHttpResponse<global::System.IO.Stream>(
                                    statusCode: __response.StatusCode,
                                    headers: global::G.AutoSDKHttpResponse.CreateHeaders(__response),
                                    requestUri: __response.RequestMessage?.RequestUri,
                                    body: new global::G.ResponseStream(__response, __content));
                            }
                            catch (global::System.OperationCanceledException)
                            {
                                throw;
                            }
                            catch (global::System.Exception __ex)
                            {
                                string? __content = null;
                                try
                                {
                                    __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);
                                }
                                catch (global::System.Exception)
                                {
                                }

                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __ex,
                                    responseBody: __content,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                }
                catch
                {
                    __response.Dispose();
                    throw;
                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<long> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesWriteToAsync(

            global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            destination = destination ?? throw new global::System.ArgumentNullException(nameof(destination));

            using var __stream = await ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsStreamAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            long __written = 0;
            while (true)
            {
                var __memory = destination.GetMemory(8192);
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
                var __read = await __stream.ReadAsync(__memory, cancellationToken).ConfigureAwait(false);
#else
                var __rented = global::System.Buffers.ArrayPool<byte>.Shared.Rent(__memory.Length);
                int __read;
                try
                {
                    __read = await __stream.ReadAsync(__rented, 0, __memory.Length, cancellationToken).ConfigureAwait(false);
                    if (__read > 0)
                    {
                        new global::System.ReadOnlySpan<byte>(__rented, 0, __read).CopyTo(__memory.Span);
                    }
                }
                finally
                {
                    global::System.Buffers.ArrayPool<byte>.Shared.Return(__rented);
                }
#endif
                if (__read == 0)
                {
                    break;
                }

                destination.Advance(__read);
                __written += __read;
            }

            return __written;
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<byte[]>> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsResponseAsync(

            global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < request.Files.Count; __iFiles++)
                            {
                                var __contentFiles = new global::System.Net.Http.ByteArrayContent(request.Files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"file{__iFiles}.bin\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return new global::G.AutoSDKHttpResponse<byte[]>(
                                        statusCode: __response.StatusCode,
                                        headers: global::G.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __content);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: null,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return new global::G.AutoSDKHttpResponse<byte[]>(
                                        statusCode: __response.StatusCode,
                                        headers: global::G.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __content);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files"></param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<byte[]> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync(
            global::System.Collections.Generic.IList<byte[]> files,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = files,
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };

            return await ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files">
        /// The streams to send as multipart 'files' file parts.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<byte[]> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {

            files = files ?? throw new global::System.ArgumentNullException(nameof(files));
            var request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = new global::System.Collections.Generic.List<byte[]>(),
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)
                            {
                                var __fileNameFiles = filesFileNames != null &&
                                    __iFiles < filesFileNames.Count &&
                                    filesFileNames[__iFiles] != null
                                    ? filesFileNames[__iFiles]
                                    : $"file{__iFiles}.bin";
                                var __contentFiles = new global::System.Net.Http.StreamContent(files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                __fileNameFiles is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(__fileNameFiles) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"{__fileNameFiles}\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return __content;
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: null,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return __content;
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files">
        /// The streams to send as multipart 'files' file parts.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::System.IO.Stream> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsStreamAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {

            files = files ?? throw new global::System.ArgumentNullException(nameof(files));
            var request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = new global::System.Collections.Generic.List<byte[]>(),
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)
                            {
                                var __fileNameFiles = filesFileNames != null &&
                                    __iFiles < filesFileNames.Count &&
                                    filesFileNames[__iFiles] != null
                                    ? filesFileNames[__iFiles]
                                    : $"file{__iFiles}.bin";
                                var __contentFiles = new global::System.Net.Http.StreamContent(files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                __fileNameFiles is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(__fileNameFiles) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"{__fileNameFiles}\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                try
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            try
                            {
                                __response.EnsureSuccessStatusCode();

                                var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                return new global::G.ResponseStream(__response, __content);
                            }
                            catch (global::System.OperationCanceledException)
                            {
                                throw;
                            }
                            catch (global::System.Exception __ex)
                            {
                                string? __content = null;
                                try
                                {
                                    __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);
                                }
                                catch (global::System.Exception)
                                {
                                }

                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __ex,
                                    responseBody: __content,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                }
                catch
                {
                    __response.Dispose();
                    throw;
                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files">
        /// The streams to send as multipart 'files' file parts.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::System.IO.Stream>> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsStreamAsResponseAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {

            files = files ?? throw new global::System.ArgumentNullException(nameof(files));
            var request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = new global::System.Collections.Generic.List<byte[]>(),
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)
                            {
                                var __fileNameFiles = filesFileNames != null &&
                                    __iFiles < filesFileNames.Count &&
                                    filesFileNames[__iFiles] != null
                                    ? filesFileNames[__iFiles]
                                    : $"file{__iFiles}.bin";
                                var __contentFiles = new global::System.Net.Http.StreamContent(files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                __fileNameFiles is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(__fileNameFiles) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"{__fileNameFiles}\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                try
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            try
                            {
                                __response.EnsureSuccessStatusCode();

                                var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                return new global::G.AutoSDKHttpResponse<global::System.IO.Stream>(
                                    statusCode: __response.StatusCode,
                                    headers: global::G.AutoSDKHttpResponse.CreateHeaders(__response),
                                    requestUri: __response.RequestMessage?.RequestUri,
                                    body: new global::G.ResponseStream(__response, __content));
                            }
                            catch (global::System.OperationCanceledException)
                            {
                                throw;
                            }
                            catch (global::System.Exception __ex)
                            {
                                string? __content = null;
                                try
                                {
                                    __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);
                                }
                                catch (global::System.Exception)
                                {
                                }

                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __ex,
                                    responseBody: __content,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                }
                catch
                {
                    __response.Dispose();
                    throw;
                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files">
        /// The streams to send as multipart 'files' file parts.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<byte[]>> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsResponseAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {

            files = files ?? throw new global::System.ArgumentNullException(nameof(files));
            var request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = new global::System.Collections.Generic.List<byte[]>(),
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)
                            {
                                var __fileNameFiles = filesFileNames != null &&
                                    __iFiles < filesFileNames.Count &&
                                    filesFileNames[__iFiles] != null
                                    ? filesFileNames[__iFiles]
                                    : $"file{__iFiles}.bin";
                                var __contentFiles = new global::System.Net.Http.StreamContent(files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                __fileNameFiles is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(__fileNameFiles) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"{__fileNameFiles}\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return new global::G.AutoSDKHttpResponse<byte[]>(
                                        statusCode: __response.StatusCode,
                                        headers: global::G.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __content);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: null,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return new global::G.AutoSDKHttpResponse<byte[]>(
                                        statusCode: __response.StatusCode,
                                        headers: global::G.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __content);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }

        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files">
        /// The memory parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<byte[]> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {


            var request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = new global::System.Collections.Generic.List<byte[]>(),
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)
                            {
                                var __fileNameFiles = filesFileNames != null &&
                                    __iFiles < filesFileNames.Count &&
                                    filesFileNames[__iFiles] != null
                                    ? filesFileNames[__iFiles]
                                    : $"file{__iFiles}.bin";
                                var __contentFiles = new global::G.AutoSDKReadOnlyMemoryContent(files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                __fileNameFiles is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(__fileNameFiles) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"{__fileNameFiles}\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return __content;
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: null,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return __content;
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files">
        /// The memory parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<long> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesWriteToAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> files,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {


            var request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = new global::System.Collections.Generic.List<byte[]>(),
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };

            destination = destination ?? throw new global::System.ArgumentNullException(nameof(destination));

            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)
                            {
                                var __fileNameFiles = filesFileNames != null &&
                                    __iFiles < filesFileNames.Count &&
                                    filesFileNames[__iFiles] != null
                                    ? filesFileNames[__iFiles]
                                    : $"file{__iFiles}.bin";
                                var __contentFiles = new global::G.AutoSDKReadOnlyMemoryContent(files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                __fileNameFiles is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(__fileNameFiles) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"{__fileNameFiles}\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            try
                            {
                                __response.EnsureSuccessStatusCode();

                                using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                return await global::G.AutoSDKBufferWriterCopy.WriteToAsync(
                                    __content,
                                    destination,
                                    __effectiveCancellationToken).ConfigureAwait(false);
                            }
                            catch (global::System.OperationCanceledException)
                            {
                                throw;
                            }
                            catch (global::System.Exception __ex)
                            {
                                string? __content = null;
                                try
                                {
                                    __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);
                                }
                                catch (global::System.Exception)
                                {
                                }

                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __ex,
                                    responseBody: __content,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files">
        /// The sequence parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<byte[]> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {


            var request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = new global::System.Collections.Generic.List<byte[]>(),
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)
                            {
                                var __fileNameFiles = filesFileNames != null &&
                                    __iFiles < filesFileNames.Count &&
                                    filesFileNames[__iFiles] != null
                                    ? filesFileNames[__iFiles]
                                    : $"file{__iFiles}.bin";
                                var __contentFiles = new global::G.AutoSDKReadOnlySequenceContent(files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                __fileNameFiles is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(__fileNameFiles) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"{__fileNameFiles}\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return __content;
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: null,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return __content;
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::G.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Chunk Files With Hybridchunker
        /// </summary>
        /// <param name="files">
        /// The sequence parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="includeConvertedDoc">
        /// If true, the output will include both the chunks and the converted document.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="targetType">
        /// Specification for the type of output target.<br/>
        /// Default Value: inbody
        /// </param>
        /// <param name="convertFromFormats">
        /// Input format(s) to convert from. String or list of strings. Allowed values: docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex. Optional, defaults to all formats.<br/>
        /// Default Value: [docx, pptx, html, image, pdf, asciidoc, md, csv, xlsx, xml_uspto, xml_jats, xml_xbrl, mets_gbs, json_docling, audio, vtt, latex]
        /// </param>
        /// <param name="convertImageExportMode">
        /// Image export mode for the document (in case of JSON, Markdown or HTML). Allowed values: placeholder, embedded, referenced. Optional, defaults to Embedded.<br/>
        /// Default Value: embedded
        /// </param>
        /// <param name="convertDoOcr">
        /// If enabled, the bitmap content will be processed using OCR. Boolean. Optional, defaults to true<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertForceOcr">
        /// If enabled, replace existing text with OCR-generated text over content. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertOcrEngine">
        /// The OCR engine to use. String. Allowed values: auto, easyocr, ocrmac, rapidocr, tesserocr, tesseract. Optional, defaults to easyocr.<br/>
        /// Default Value: easyocr
        /// </param>
        /// <param name="convertOcrLang">
        /// List of languages used by the OCR engine. Note that each OCR engine has different values for the language names. String or list of strings. Optional, defaults to empty.
        /// </param>
        /// <param name="convertPdfBackend">
        /// The PDF backend to use. String. Allowed values: pypdfium2, docling_parse, dlparse_v1, dlparse_v2, dlparse_v4. Optional, defaults to docling_parse.<br/>
        /// Default Value: docling_parse
        /// </param>
        /// <param name="convertTableMode">
        /// Mode to use for table structure, String. Allowed values: fast, accurate. Optional, defaults to accurate.<br/>
        /// Default Value: accurate
        /// </param>
        /// <param name="convertTableCellMatching">
        /// If true, matches table cells predictions back to PDF cells. Can break table output if PDF cells are merged across table columns. If false, let table structure model define the text cells, ignore PDF cells.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertPipeline">
        /// Choose the pipeline to process PDF or image files.<br/>
        /// Default Value: standard
        /// </param>
        /// <param name="convertPageRange">
        /// Only convert a range of pages. The page number starts at 1.<br/>
        /// Default Value: [1, 9223372036854775807L]
        /// </param>
        /// <param name="convertDocumentTimeout">
        /// The timeout for processing each document, in seconds.<br/>
        /// Default Value: 604800F
        /// </param>
        /// <param name="convertAbortOnError">
        /// Abort on error if enabled. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoTableStructure">
        /// If enabled, the table structure will be extracted. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertIncludeImages">
        /// If enabled, images will be extracted from the document. Boolean. Optional, defaults to true.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="convertImagesScale">
        /// Scale factor for images. Float. Optional, defaults to 2.0.<br/>
        /// Default Value: 2F
        /// </param>
        /// <param name="convertMdPageBreakPlaceholder">
        /// Add this placeholder between pages in the markdown output.
        /// </param>
        /// <param name="convertDoCodeEnrichment">
        /// If enabled, perform OCR code enrichment. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoFormulaEnrichment">
        /// If enabled, perform formula OCR, return LaTeX code. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureClassification">
        /// If enabled, classify pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoChartExtraction">
        /// If enabled, extract numeric data from charts. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertDoPictureDescription">
        /// If enabled, describe pictures in documents. Boolean. Optional, defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="convertPictureDescriptionAreaThreshold">
        /// Minimum percentage of the area for a picture to be processed with the models.<br/>
        /// Default Value: 0.05F
        /// </param>
        /// <param name="convertPictureDescriptionLocal">
        /// DEPRECATED: Options for running a local vision-language model in the picture description. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with picture_description_api. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertPictureDescriptionApi">
        /// DEPRECATED: API details for using a vision-language model in the picture description. This parameter is mutually exclusive with picture_description_local. Please migrate to picture_description_preset or picture_description_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModel">
        /// DEPRECATED: Preset of local and API models for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model_api. Use the other options for more parameters. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelLocal">
        /// DEPRECATED: Options for running a local vision-language model for the vlm pipeline. The parameters refer to a model hosted on Hugging Face. This parameter is mutually exclusive with vlm_pipeline_model_api and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelineModelApi">
        /// DEPRECATED: API details for using a vision-language model for the vlm pipeline. This parameter is mutually exclusive with vlm_pipeline_model_local and vlm_pipeline_model. Please migrate to vlm_pipeline_preset or vlm_pipeline_custom_config.
        /// </param>
        /// <param name="convertVlmPipelinePreset">
        /// Preset ID to use (e.g., "default", "granite_docling"). Use "default" for stable, admin-controlled configuration.
        /// </param>
        /// <param name="convertPictureDescriptionPreset">
        /// Preset ID for picture description.
        /// </param>
        /// <param name="convertCodeFormulaPreset">
        /// Preset ID for code/formula extraction.
        /// </param>
        /// <param name="convertVlmPipelineCustomConfig">
        /// Custom VLM configuration including model spec and engine options. Only available if admin allows it. Must include 'model_spec' and 'engine_options'.
        /// </param>
        /// <param name="convertPictureDescriptionCustomConfig">
        /// Custom picture description configuration including model spec and engine options.
        /// </param>
        /// <param name="convertCodeFormulaCustomConfig">
        /// Custom code/formula extraction configuration including model spec and engine options.
        /// </param>
        /// <param name="convertTableStructureCustomConfig">
        /// Custom configuration for table structure model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which table structure implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="convertLayoutCustomConfig">
        /// Custom configuration for layout model. Use this to specify a non-default kind with its options. The 'kind' field in the config dict determines which layout implementation to use. If not specified, uses the default kind with preset configuration.
        /// </param>
        /// <param name="chunkingUseMarkdownTables">
        /// Use markdown table format instead of triplets for table serialization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingIncludeRawText">
        /// Include both raw_text and text (contextualized) in response. If False, only text is included.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="chunkingMaxTokens">
        /// Maximum number of tokens per chunk. When left to none, the value is automatically extracted from the tokenizer.
        /// </param>
        /// <param name="chunkingTokenizer">
        /// HuggingFace model name for custom tokenization. If not specified, uses 'sentence-transformers/all-MiniLM-L6-v2' as default.<br/>
        /// Default Value: sentence-transformers/all-MiniLM-L6-v2
        /// </param>
        /// <param name="chunkingMergePeers">
        /// Merge undersized successive chunks with same headings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to chunk by chunk, without materializing a byte array. If the call fails after some body bytes were read, the destination may already contain a partial body.</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<long> ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesWriteToAsync(
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> files,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            bool? includeConvertedDoc = default,
            global::G.TargetName? targetType = default,
            global::System.Collections.Generic.IList<global::G.InputFormat>? convertFromFormats = default,
            global::G.ImageRefMode? convertImageExportMode = default,
            bool? convertDoOcr = default,
            bool? convertForceOcr = default,
            global::G.OcrEnginesEnum? convertOcrEngine = default,
            global::System.Collections.Generic.IList<string>? convertOcrLang = default,
            global::G.PdfBackend? convertPdfBackend = default,
            global::G.TableFormerMode? convertTableMode = default,
            bool? convertTableCellMatching = default,
            global::G.ProcessingPipeline? convertPipeline = default,
            global::System.Collections.Generic.IList<int>? convertPageRange = default,
            double? convertDocumentTimeout = default,
            bool? convertAbortOnError = default,
            bool? convertDoTableStructure = default,
            bool? convertIncludeImages = default,
            double? convertImagesScale = default,
            string? convertMdPageBreakPlaceholder = default,
            bool? convertDoCodeEnrichment = default,
            bool? convertDoFormulaEnrichment = default,
            bool? convertDoPictureClassification = default,
            bool? convertDoChartExtraction = default,
            bool? convertDoPictureDescription = default,
            double? convertPictureDescriptionAreaThreshold = default,
            string? convertPictureDescriptionLocal = default,
            string? convertPictureDescriptionApi = default,
            global::G.VlmModelType? convertVlmPipelineModel = default,
            string? convertVlmPipelineModelLocal = default,
            string? convertVlmPipelineModelApi = default,
            string? convertVlmPipelinePreset = default,
            string? convertPictureDescriptionPreset = default,
            string? convertCodeFormulaPreset = default,
            string? convertVlmPipelineCustomConfig = default,
            string? convertPictureDescriptionCustomConfig = default,
            string? convertCodeFormulaCustomConfig = default,
            object? convertTableStructureCustomConfig = default,
            object? convertLayoutCustomConfig = default,
            bool? chunkingUseMarkdownTables = default,
            bool? chunkingIncludeRawText = default,
            int? chunkingMaxTokens = default,
            string? chunkingTokenizer = default,
            bool? chunkingMergePeers = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {


            var request = new global::G.BodyChunkFilesWithHybridChunkerV1ChunkHybridFilePost
            {
                Files = new global::System.Collections.Generic.List<byte[]>(),
                IncludeConvertedDoc = includeConvertedDoc,
                TargetType = targetType,
                ConvertFromFormats = convertFromFormats,
                ConvertImageExportMode = convertImageExportMode,
                ConvertDoOcr = convertDoOcr,
                ConvertForceOcr = convertForceOcr,
                ConvertOcrEngine = convertOcrEngine,
                ConvertOcrLang = convertOcrLang,
                ConvertPdfBackend = convertPdfBackend,
                ConvertTableMode = convertTableMode,
                ConvertTableCellMatching = convertTableCellMatching,
                ConvertPipeline = convertPipeline,
                ConvertPageRange = convertPageRange,
                ConvertDocumentTimeout = convertDocumentTimeout,
                ConvertAbortOnError = convertAbortOnError,
                ConvertDoTableStructure = convertDoTableStructure,
                ConvertIncludeImages = convertIncludeImages,
                ConvertImagesScale = convertImagesScale,
                ConvertMdPageBreakPlaceholder = convertMdPageBreakPlaceholder,
                ConvertDoCodeEnrichment = convertDoCodeEnrichment,
                ConvertDoFormulaEnrichment = convertDoFormulaEnrichment,
                ConvertDoPictureClassification = convertDoPictureClassification,
                ConvertDoChartExtraction = convertDoChartExtraction,
                ConvertDoPictureDescription = convertDoPictureDescription,
                ConvertPictureDescriptionAreaThreshold = convertPictureDescriptionAreaThreshold,
                ConvertPictureDescriptionLocal = convertPictureDescriptionLocal,
                ConvertPictureDescriptionApi = convertPictureDescriptionApi,
                ConvertVlmPipelineModel = convertVlmPipelineModel,
                ConvertVlmPipelineModelLocal = convertVlmPipelineModelLocal,
                ConvertVlmPipelineModelApi = convertVlmPipelineModelApi,
                ConvertVlmPipelinePreset = convertVlmPipelinePreset,
                ConvertPictureDescriptionPreset = convertPictureDescriptionPreset,
                ConvertCodeFormulaPreset = convertCodeFormulaPreset,
                ConvertVlmPipelineCustomConfig = convertVlmPipelineCustomConfig,
                ConvertPictureDescriptionCustomConfig = convertPictureDescriptionCustomConfig,
                ConvertCodeFormulaCustomConfig = convertCodeFormulaCustomConfig,
                ConvertTableStructureCustomConfig = convertTableStructureCustomConfig,
                ConvertLayoutCustomConfig = convertLayoutCustomConfig,
                ChunkingUseMarkdownTables = chunkingUseMarkdownTables,
                ChunkingIncludeRawText = chunkingIncludeRawText,
                ChunkingMaxTokens = chunkingMaxTokens,
                ChunkingTokenizer = chunkingTokenizer,
                ChunkingMergePeers = chunkingMergePeers,
            };

            destination = destination ?? throw new global::System.ArgumentNullException(nameof(destination));

            PrepareArguments(
                client: HttpClient);
            PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesSecurityRequirements,
                operationName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync");

            using var __timeoutCancellationTokenSource = global::G.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::G.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::G.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::G.PathBuilder(
                                path: "/v1/chunk/hybrid/file",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/zip");

                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            for (var __iFiles = 0; __iFiles < files.Count; __iFiles++)
                            {
                                var __fileNameFiles = filesFileNames != null &&
                                    __iFiles < filesFileNames.Count &&
                                    filesFileNames[__iFiles] != null
                                    ? filesFileNames[__iFiles]
                                    : $"file{__iFiles}.bin";
                                var __contentFiles = new global::G.AutoSDKReadOnlySequenceContent(files[__iFiles]);
                            __contentFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                __fileNameFiles is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(__fileNameFiles) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                                __httpRequestContent.Add(
                                    content: __contentFiles,
                                    name: "\"files\"",
                                    fileName: $"\"{__fileNameFiles}\"");
                                if (__contentFiles.Headers.ContentDisposition != null)
                                {
                                    __contentFiles.Headers.ContentDisposition.FileNameStar = null;
                                }
                            }

                            if (request.IncludeConvertedDoc != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IncludeConvertedDoc, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"include_converted_doc\"");

                            }
                            if (request.TargetType != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TargetType).HasValue ? (request.TargetType).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"target_type\"");

                            }
                            if (request.ConvertFromFormats != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertFromFormats!, x => x.ToValueString()))}]"),
                                    name: "\"convert_from_formats\"");

                            }
                            if (request.ConvertImageExportMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertImageExportMode).HasValue ? (request.ConvertImageExportMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_image_export_mode\"");

                            }
                            if (request.ConvertDoOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_ocr\"");

                            }
                            if (request.ConvertForceOcr != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertForceOcr, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_force_ocr\"");

                            }
                            if (request.ConvertOcrEngine != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertOcrEngine).HasValue ? (request.ConvertOcrEngine).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_ocr_engine\"");

                            }
                            if (request.ConvertOcrLang != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertOcrLang.ToString() ?? string.Empty),
                                    name: "\"convert_ocr_lang\"");

                            }
                            if (request.ConvertPdfBackend != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPdfBackend).HasValue ? (request.ConvertPdfBackend).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pdf_backend\"");

                            }
                            if (request.ConvertTableMode != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertTableMode).HasValue ? (request.ConvertTableMode).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_table_mode\"");

                            }
                            if (request.ConvertTableCellMatching != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertTableCellMatching, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_table_cell_matching\"");

                            }
                            if (request.ConvertPipeline != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.ConvertPipeline).HasValue ? (request.ConvertPipeline).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"convert_pipeline\"");

                            }
                            if (request.ConvertPageRange != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ConvertPageRange!, x => global::System.Convert.ToString(x, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty))}]"),
                                    name: "\"convert_page_range\"");

                            }
                            if (request.ConvertDocumentTimeout != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertDocumentTimeout, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_document_timeout\"");

                            }
                            if (request.ConvertAbortOnError != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertAbortOnError, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_abort_on_error\"");

                            }
                            if (request.ConvertDoTableStructure != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoTableStructure, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_table_structure\"");

                            }
                            if (request.ConvertIncludeImages != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertIncludeImages, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_include_images\"");

                            }
                            if (request.ConvertImagesScale != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertImagesScale, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_images_scale\"");

                            }
                            if (request.ConvertMdPageBreakPlaceholder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertMdPageBreakPlaceholder ?? string.Empty),
                                    name: "\"convert_md_page_break_placeholder\"");

                            }
                            if (request.ConvertDoCodeEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoCodeEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_code_enrichment\"");

                            }
                            if (request.ConvertDoFormulaEnrichment != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoFormulaEnrichment, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_formula_enrichment\"");

                            }
                            if (request.ConvertDoPictureClassification != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureClassification, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_classification\"");

                            }
                            if (request.ConvertDoChartExtraction != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoChartExtraction, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_chart_extraction\"");

                            }
                            if (request.ConvertDoPictureDescription != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ConvertDoPictureDescription, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"convert_do_picture_description\"");

                            }
                            if (request.ConvertPictureDescriptionAreaThreshold != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ConvertPictureDescriptionAreaThreshold, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"convert_picture_description_area_threshold\"");

                            }
                            if (request.ConvertPictureDescriptionLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionLocal ?? string.Empty),
                                    name: "\"convert_picture_description_local\"");

                            }
                            if (request.ConvertPictureDescriptionApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionApi ?? string.Empty),
                                    name: "\"convert_picture_description_api\"");

                            }
                            if (request.ConvertVlmPipelineModel != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModel.ToString() ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model\"");

                            }
                            if (request.ConvertVlmPipelineModelLocal != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelLocal ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_local\"");

                            }
                            if (request.ConvertVlmPipelineModelApi != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineModelApi ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_model_api\"");

                            }
                            if (request.ConvertVlmPipelinePreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelinePreset ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_preset\"");

                            }
                            if (request.ConvertPictureDescriptionPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionPreset ?? string.Empty),
                                    name: "\"convert_picture_description_preset\"");

                            }
                            if (request.ConvertCodeFormulaPreset != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaPreset ?? string.Empty),
                                    name: "\"convert_code_formula_preset\"");

                            }
                            if (request.ConvertVlmPipelineCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertVlmPipelineCustomConfig ?? string.Empty),
                                    name: "\"convert_vlm_pipeline_custom_config\"");

                            }
                            if (request.ConvertPictureDescriptionCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertPictureDescriptionCustomConfig ?? string.Empty),
                                    name: "\"convert_picture_description_custom_config\"");

                            }
                            if (request.ConvertCodeFormulaCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertCodeFormulaCustomConfig ?? string.Empty),
                                    name: "\"convert_code_formula_custom_config\"");

                            }
                            if (request.ConvertTableStructureCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertTableStructureCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_table_structure_custom_config\"");

                            }
                            if (request.ConvertLayoutCustomConfig != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ConvertLayoutCustomConfig.ToString() ?? string.Empty),
                                    name: "\"convert_layout_custom_config\"");

                            }
                            if (request.ChunkingUseMarkdownTables != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingUseMarkdownTables, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_use_markdown_tables\"");

                            }
                            if (request.ChunkingIncludeRawText != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingIncludeRawText, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_include_raw_text\"");

                            }
                            if (request.ChunkingMaxTokens != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkingMaxTokens, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunking_max_tokens\"");

                            }
                            if (request.ChunkingTokenizer != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.ChunkingTokenizer ?? string.Empty),
                                    name: "\"chunking_tokenizer\"");

                            }
                            if (request.ChunkingMergePeers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.ChunkingMergePeers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"chunking_merge_peers\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                global::G.AutoSDKHttpRequestOptions.StampAuthorizationOverride(__httpRequest);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::G.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::G.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::G.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::G.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::G.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytes",
                                methodName: "ChunkFilesWithHybridChunkerV1ChunkHybridFilePostAsBytesAsync",
                                pathTemplate: "\"/v1/chunk/hybrid/file\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.HTTPValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            try
                            {
                                __response.EnsureSuccessStatusCode();

                                using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                return await global::G.AutoSDKBufferWriterCopy.WriteToAsync(
                                    __content,
                                    destination,
                                    __effectiveCancellationToken).ConfigureAwait(false);
                            }
                            catch (global::System.OperationCanceledException)
                            {
                                throw;
                            }
                            catch (global::System.Exception __ex)
                            {
                                string? __content = null;
                                try
                                {
                                    __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);
                                }
                                catch (global::System.Exception)
                                {
                                }

                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __ex,
                                    responseBody: __content,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}