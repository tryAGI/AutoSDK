//HintName: G.MetricsClient.MetricsMetrics.g.cs

#nullable enable

namespace G
{
    public partial class MetricsClient
    {


        private static readonly global::G.EndPointSecurityRequirement s_MetricsMetricsSecurityRequirement0 =
            new global::G.EndPointSecurityRequirement
            {
                Authorizations = new global::G.EndPointAuthorizationRequirement[]
                {                    new global::G.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "BasicAuth",
                        Location = "Header",
                        Name = "Basic",
                        FriendlyName = "Basic",
                    },
                },
            };
        private static readonly global::G.EndPointSecurityRequirement[] s_MetricsMetricsSecurityRequirements =
            new global::G.EndPointSecurityRequirement[]
            {                s_MetricsMetricsSecurityRequirement0,
            };
        partial void PrepareMetricsMetricsArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string query);
        partial void PrepareMetricsMetricsRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string query);
        partial void ProcessMetricsMetricsResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessMetricsMetricsResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Get metrics from the Langfuse project using a query object. V2 endpoint with optimized performance.<br/>
        /// ## V2 Differences<br/>
        /// - Supports `observations`, `scores-numeric`, and `scores-categorical` views only (traces view not supported)<br/>
        /// - Direct access to tags and release fields on observations<br/>
        /// - Backwards-compatible: traceName, traceRelease, traceVersion dimensions are still available on observations view<br/>
        /// - High cardinality dimensions are not supported and will return a 400 error (see below)<br/>
        /// For more details, see the [Metrics API documentation](https://langfuse.com/docs/metrics/features/metrics-api).<br/>
        /// ## Available Views<br/>
        /// ### observations<br/>
        /// Query observation-level data (spans, generations, events).<br/>
        /// **Dimensions:**<br/>
        /// - `environment` - Deployment environment (e.g., production, staging)<br/>
        /// - `type` - Type of observation (SPAN, GENERATION, EVENT)<br/>
        /// - `name` - Name of the observation<br/>
        /// - `level` - Logging level of the observation<br/>
        /// - `version` - Version of the observation<br/>
        /// - `tags` - User-defined tags<br/>
        /// - `release` - Release version<br/>
        /// - `traceName` - Name of the parent trace (backwards-compatible)<br/>
        /// - `traceRelease` - Release version of the parent trace (backwards-compatible, maps to release)<br/>
        /// - `traceVersion` - Version of the parent trace (backwards-compatible, maps to version)<br/>
        /// - `providedModelName` - Name of the model used<br/>
        /// - `promptName` - Name of the prompt used<br/>
        /// - `promptVersion` - Version of the prompt used<br/>
        /// - `startTimeMonth` - Month of start_time in YYYY-MM format<br/>
        /// **Measures:**<br/>
        /// - `count` - Total number of observations<br/>
        /// - `latency` - Observation latency (milliseconds)<br/>
        /// - `streamingLatency` - Generation latency from completion start to end (milliseconds)<br/>
        /// - `inputTokens` - Sum of input tokens consumed<br/>
        /// - `outputTokens` - Sum of output tokens produced<br/>
        /// - `totalTokens` - Sum of all tokens consumed<br/>
        /// - `outputTokensPerSecond` - Output tokens per second<br/>
        /// - `tokensPerSecond` - Total tokens per second<br/>
        /// - `inputCost` - Input cost (USD)<br/>
        /// - `outputCost` - Output cost (USD)<br/>
        /// - `totalCost` - Total cost (USD)<br/>
        /// - `timeToFirstToken` - Time to first token (milliseconds)<br/>
        /// - `countScores` - Number of scores attached to the observation<br/>
        /// ### scores-numeric<br/>
        /// Query numeric and boolean score data.<br/>
        /// **Dimensions:**<br/>
        /// - `environment` - Deployment environment<br/>
        /// - `name` - Name of the score (e.g., accuracy, toxicity)<br/>
        /// - `source` - Origin of the score (API, ANNOTATION, EVAL)<br/>
        /// - `dataType` - Data type (NUMERIC, BOOLEAN)<br/>
        /// - `configId` - Identifier of the score config<br/>
        /// - `timestampMonth` - Month in YYYY-MM format<br/>
        /// - `timestampDay` - Day in YYYY-MM-DD format<br/>
        /// - `value` - Numeric value of the score<br/>
        /// - `traceName` - Name of the parent trace<br/>
        /// - `tags` - Tags<br/>
        /// - `traceRelease` - Release version<br/>
        /// - `traceVersion` - Version<br/>
        /// - `observationName` - Name of the associated observation<br/>
        /// - `observationModelName` - Model name of the associated observation<br/>
        /// - `observationPromptName` - Prompt name of the associated observation<br/>
        /// - `observationPromptVersion` - Prompt version of the associated observation<br/>
        /// **Measures:**<br/>
        /// - `count` - Total number of scores<br/>
        /// - `value` - Score value (for aggregations)<br/>
        /// ### scores-categorical<br/>
        /// Query categorical score data. Same dimensions as scores-numeric except uses `stringValue` instead of `value`.<br/>
        /// **Measures:**<br/>
        /// - `count` - Total number of scores<br/>
        /// ## High Cardinality Dimensions<br/>
        /// The following dimensions cannot be used as grouping dimensions in v2 metrics API as they can cause performance issues.<br/>
        /// Use them in filters instead.<br/>
        /// **observations view:**<br/>
        /// - `id` - Use traceId filter to narrow down results<br/>
        /// - `traceId` - Use traceId filter instead<br/>
        /// - `userId` - Use userId filter instead<br/>
        /// - `sessionId` - Use sessionId filter instead<br/>
        /// - `parentObservationId` - Use parentObservationId filter instead<br/>
        /// **scores-numeric / scores-categorical views:**<br/>
        /// - `id` - Use specific filters to narrow down results<br/>
        /// - `traceId` - Use traceId filter instead<br/>
        /// - `userId` - Use userId filter instead<br/>
        /// - `sessionId` - Use sessionId filter instead<br/>
        /// - `observationId` - Use observationId filter instead<br/>
        /// ## Aggregations<br/>
        /// Available aggregation functions: `sum`, `avg`, `count`, `max`, `min`, `p50`, `p75`, `p90`, `p95`, `p99`, `histogram`<br/>
        /// ## Time Granularities<br/>
        /// Available granularities for timeDimension: `auto`, `minute`, `hour`, `day`, `week`, `month`<br/>
        /// - `auto` bins the data into approximately 50 buckets based on the time range
        /// </summary>
        /// <param name="query"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.MetricsV2Response> MetricsMetricsAsync(
            string query,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await MetricsMetricsAsResponseAsync(
                query: query,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Get metrics from the Langfuse project using a query object. V2 endpoint with optimized performance.<br/>
        /// ## V2 Differences<br/>
        /// - Supports `observations`, `scores-numeric`, and `scores-categorical` views only (traces view not supported)<br/>
        /// - Direct access to tags and release fields on observations<br/>
        /// - Backwards-compatible: traceName, traceRelease, traceVersion dimensions are still available on observations view<br/>
        /// - High cardinality dimensions are not supported and will return a 400 error (see below)<br/>
        /// For more details, see the [Metrics API documentation](https://langfuse.com/docs/metrics/features/metrics-api).<br/>
        /// ## Available Views<br/>
        /// ### observations<br/>
        /// Query observation-level data (spans, generations, events).<br/>
        /// **Dimensions:**<br/>
        /// - `environment` - Deployment environment (e.g., production, staging)<br/>
        /// - `type` - Type of observation (SPAN, GENERATION, EVENT)<br/>
        /// - `name` - Name of the observation<br/>
        /// - `level` - Logging level of the observation<br/>
        /// - `version` - Version of the observation<br/>
        /// - `tags` - User-defined tags<br/>
        /// - `release` - Release version<br/>
        /// - `traceName` - Name of the parent trace (backwards-compatible)<br/>
        /// - `traceRelease` - Release version of the parent trace (backwards-compatible, maps to release)<br/>
        /// - `traceVersion` - Version of the parent trace (backwards-compatible, maps to version)<br/>
        /// - `providedModelName` - Name of the model used<br/>
        /// - `promptName` - Name of the prompt used<br/>
        /// - `promptVersion` - Version of the prompt used<br/>
        /// - `startTimeMonth` - Month of start_time in YYYY-MM format<br/>
        /// **Measures:**<br/>
        /// - `count` - Total number of observations<br/>
        /// - `latency` - Observation latency (milliseconds)<br/>
        /// - `streamingLatency` - Generation latency from completion start to end (milliseconds)<br/>
        /// - `inputTokens` - Sum of input tokens consumed<br/>
        /// - `outputTokens` - Sum of output tokens produced<br/>
        /// - `totalTokens` - Sum of all tokens consumed<br/>
        /// - `outputTokensPerSecond` - Output tokens per second<br/>
        /// - `tokensPerSecond` - Total tokens per second<br/>
        /// - `inputCost` - Input cost (USD)<br/>
        /// - `outputCost` - Output cost (USD)<br/>
        /// - `totalCost` - Total cost (USD)<br/>
        /// - `timeToFirstToken` - Time to first token (milliseconds)<br/>
        /// - `countScores` - Number of scores attached to the observation<br/>
        /// ### scores-numeric<br/>
        /// Query numeric and boolean score data.<br/>
        /// **Dimensions:**<br/>
        /// - `environment` - Deployment environment<br/>
        /// - `name` - Name of the score (e.g., accuracy, toxicity)<br/>
        /// - `source` - Origin of the score (API, ANNOTATION, EVAL)<br/>
        /// - `dataType` - Data type (NUMERIC, BOOLEAN)<br/>
        /// - `configId` - Identifier of the score config<br/>
        /// - `timestampMonth` - Month in YYYY-MM format<br/>
        /// - `timestampDay` - Day in YYYY-MM-DD format<br/>
        /// - `value` - Numeric value of the score<br/>
        /// - `traceName` - Name of the parent trace<br/>
        /// - `tags` - Tags<br/>
        /// - `traceRelease` - Release version<br/>
        /// - `traceVersion` - Version<br/>
        /// - `observationName` - Name of the associated observation<br/>
        /// - `observationModelName` - Model name of the associated observation<br/>
        /// - `observationPromptName` - Prompt name of the associated observation<br/>
        /// - `observationPromptVersion` - Prompt version of the associated observation<br/>
        /// **Measures:**<br/>
        /// - `count` - Total number of scores<br/>
        /// - `value` - Score value (for aggregations)<br/>
        /// ### scores-categorical<br/>
        /// Query categorical score data. Same dimensions as scores-numeric except uses `stringValue` instead of `value`.<br/>
        /// **Measures:**<br/>
        /// - `count` - Total number of scores<br/>
        /// ## High Cardinality Dimensions<br/>
        /// The following dimensions cannot be used as grouping dimensions in v2 metrics API as they can cause performance issues.<br/>
        /// Use them in filters instead.<br/>
        /// **observations view:**<br/>
        /// - `id` - Use traceId filter to narrow down results<br/>
        /// - `traceId` - Use traceId filter instead<br/>
        /// - `userId` - Use userId filter instead<br/>
        /// - `sessionId` - Use sessionId filter instead<br/>
        /// - `parentObservationId` - Use parentObservationId filter instead<br/>
        /// **scores-numeric / scores-categorical views:**<br/>
        /// - `id` - Use specific filters to narrow down results<br/>
        /// - `traceId` - Use traceId filter instead<br/>
        /// - `userId` - Use userId filter instead<br/>
        /// - `sessionId` - Use sessionId filter instead<br/>
        /// - `observationId` - Use observationId filter instead<br/>
        /// ## Aggregations<br/>
        /// Available aggregation functions: `sum`, `avg`, `count`, `max`, `min`, `p50`, `p75`, `p90`, `p95`, `p99`, `histogram`<br/>
        /// ## Time Granularities<br/>
        /// Available granularities for timeDimension: `auto`, `minute`, `hour`, `day`, `week`, `month`<br/>
        /// - `auto` bins the data into approximately 50 buckets based on the time range
        /// </summary>
        /// <param name="query"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.MetricsV2Response>> MetricsMetricsAsResponseAsync(
            string query,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareMetricsMetricsArguments(
                httpClient: HttpClient,
                query: ref query);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_MetricsMetricsSecurityRequirements,
                operationName: "MetricsMetricsAsync");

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
                                path: "/api/public/v2/metrics",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddRequiredParameter("query", query)
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::G.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                } 
            }
                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareMetricsMetricsRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    query: query);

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
                                operationId: "MetricsMetrics",
                                methodName: "MetricsMetricsAsync",
                                pathTemplate: "\"/api/public/v2/metrics\"",
                                httpMethod: "GET",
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
                                operationId: "MetricsMetrics",
                                methodName: "MetricsMetricsAsync",
                                pathTemplate: "\"/api/public/v2/metrics\"",
                                httpMethod: "GET",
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
                                operationId: "MetricsMetrics",
                                methodName: "MetricsMetricsAsync",
                                pathTemplate: "\"/api/public/v2/metrics\"",
                                httpMethod: "GET",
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
                ProcessMetricsMetricsResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "MetricsMetrics",
                                methodName: "MetricsMetricsAsync",
                                pathTemplate: "\"/api/public/v2/metrics\"",
                                httpMethod: "GET",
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
                                operationId: "MetricsMetrics",
                                methodName: "MetricsMetricsAsync",
                                pathTemplate: "\"/api/public/v2/metrics\"",
                                httpMethod: "GET",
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
                            // 
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                string? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_400, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_400, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::G.ApiException<string>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                string? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_401, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_401, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::G.ApiException<string>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                string? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_403, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_403, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::G.ApiException<string>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                string? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_404, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_404, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::G.ApiException<string>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_404 is { Length: > 0 } ? __content_404 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_404,
                                    responseBody: __content_404,
                                    responseObject: __value_404,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 
                            if ((int)__response.StatusCode == 405)
                            {
                                string? __content_405 = null;
                                global::System.Exception? __exception_405 = null;
                                string? __value_405 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_405 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_405 = __content_405 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_405, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_405 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_405 = __content_405 is not { Length: > 0 } ? null : global::Newtonsoft.Json.JsonConvert.DeserializeObject<string?>(__content_405, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_405 = __ex;
                                }


                                throw global::G.ApiException<string>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_405 is { Length: > 0 } ? __content_405 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_405,
                                    responseBody: __content_405,
                                    responseObject: __value_405,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessMetricsMetricsResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::G.MetricsV2Response.FromJson(__content, JsonSerializerOptions) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::G.AutoSDKHttpResponse<global::G.MetricsV2Response>(
                                        statusCode: __response.StatusCode,
                                        headers: global::G.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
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
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::G.MetricsV2Response.FromJsonStreamAsync(__content, JsonSerializerOptions).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::G.AutoSDKHttpResponse<global::G.MetricsV2Response>(
                                        statusCode: __response.StatusCode,
                                        headers: global::G.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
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
    }
}