//HintName: G.LlmsClient.Create.g.cs

#nullable enable

namespace G
{
    public partial class LlmsClient
    {


        private static readonly global::G.EndPointSecurityRequirement s_CreateSecurityRequirement0 =
            new global::G.EndPointSecurityRequirement
            {
                Authorizations = new global::G.EndPointAuthorizationRequirement[]
                {                    new global::G.EndPointAuthorizationRequirement
                    {
                        Type = "ApiKey",
                        SchemeId = "ApiKeyAuth",
                        Location = "Header",
                        Name = "x-api-key",
                        FriendlyName = "ApiKeyInHeader",
                    },
                },
            };

        private static readonly global::G.EndPointSecurityRequirement s_CreateSecurityRequirement1 =
            new global::G.EndPointSecurityRequirement
            {
                Authorizations = new global::G.EndPointAuthorizationRequirement[]
                {                    new global::G.EndPointAuthorizationRequirement
                    {
                        Type = "OAuth2",
                        SchemeId = "OAuth2",
                        Location = "Header",
                        Name = "",
                        FriendlyName = "OAuth2",
                    },
                },
            };
        private static readonly global::G.EndPointSecurityRequirement[] s_CreateSecurityRequirements =
            new global::G.EndPointSecurityRequirement[]
            {                s_CreateSecurityRequirement0,
                s_CreateSecurityRequirement1,
            };
        partial void PrepareCreateArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref int? requestTimeout,
            ref int? requestTimeoutMillis,
            global::G.CreateLLMRequest request);
        partial void PrepareCreateRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            int? requestTimeout,
            int? requestTimeoutMillis,
            global::G.CreateLLMRequest request);
        partial void ProcessCreateResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCreateResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Create an LLM<br/>
        /// Integrate external Large Language Models (LLMs) into Vectara for Retrieval Augmented Generation (RAG) and chat. Connect OpenAI API-compatible models from providers like Anthropic, Azure, Google, or custom-hosted endpoints. Once created, reference your custom LLM by name in query generation parameters.<br/>
        /// - Connect external LLMs using OpenAI-compatible API format<br/>
        /// - Configure multiple LLM providers for different use cases<br/>
        /// - Override Vectara's built-in LLMs with your own models<br/>
        /// - Use custom models for RAG, chat, and document summarization<br/>
        /// **Example providers:**<br/>
        /// ### OpenAI<br/>
        /// **Type:** `openai-compatible`<br/>
        /// **Models:** GPT-4o, GPT-5<br/>
        /// **Auth:** Bearer token<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-compatible",<br/>
        ///   "name": "my-gpt5",<br/>
        ///   "model": "gpt-5",<br/>
        ///   "uri": "https://api.openai.com/v1/chat/completions",<br/>
        ///   "auth": {<br/>
        ///     "type": "bearer",<br/>
        ///     "token": "sk-..."<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### OpenAI Responses API<br/>
        /// **Type**: openai-responses<br/>
        /// **Models**: o1-preview, o1-mini, o3-mini (reasoning models)<br/>
        /// **Auth**: Bearer token<br/>
        /// **Note**: For reasoning models that don't support streaming<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-responses",<br/>
        ///   "name": "my-o1",<br/>
        ///   "model": "o1-preview",<br/>
        ///   "uri": "https://api.openai.com/v1/chat/completions",<br/>
        ///   "auth": {<br/>
        ///     "type": "bearer",<br/>
        ///     "token": "sk-..."<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### Anthropic Claude<br/>
        /// **Type:** `openai-compatible`<br/>
        /// **Models:** claude-4-opus, claude-4-5-haiku, claude-4-5-sonnet<br/>
        /// **Auth:** Bearer token with header<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-compatible",<br/>
        ///   "name": "my-claude",<br/>
        ///   "model": "claude-sonnet-4-5-20250929",<br/>
        ///   "uri": "https://api.anthropic.com/v1/messages",<br/>
        ///   "auth": {<br/>
        ///     "type": "bearer",<br/>
        ///     "token": "sk-ant-..."<br/>
        ///   },<br/>
        ///   "headers": {<br/>
        ///     "anthropic-version": "2023-06-01"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### Azure OpenAI<br/>
        /// **Type:** `openai-compatible`<br/>
        /// **Models:** GPT-3.5, GPT-4 (Azure-deployed versions)<br/>
        /// **Auth:** Custom header (api-key)<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-compatible",<br/>
        ///   "name": "my-azure-gpt4",<br/>
        ///   "model": "gpt-4",<br/>
        ///   "uri": "https://YOUR-RESOURCE.openai.azure.com/openai/deployments/YOUR-DEPLOYMENT/chat/completions?api-version=2024-02-15-preview",<br/>
        ///   "auth": {<br/>
        ///     "type": "header",<br/>
        ///     "header": "api-key",<br/>
        ///     "value": "your-azure-key"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### Google Vertex AI (Gemini) — Service Account<br/>
        /// **Type:** `vertex-ai`<br/>
        /// **Models:** gemini-2.5-pro, gemini-2.5-flash<br/>
        /// **Auth:** Service account<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "vertex-ai",<br/>
        ///   "name": "my-gemini",<br/>
        ///   "model": "gemini-2.5-flash",<br/>
        ///   "uri": "https://us-central1-aiplatform.googleapis.com/v1/projects/YOUR-PROJECT/locations/us-central1",<br/>
        ///   "auth": {<br/>
        ///     "type": "service_account",<br/>
        ///     "key_json": "{...service account JSON...}"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### Google AI Studio (Gemini) — API Key<br/>
        /// **Type:** `vertex-ai`<br/>
        /// **Models:** gemini-2.5-pro, gemini-2.5-flash<br/>
        /// **Auth:** API key<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "vertex-ai",<br/>
        ///   "name": "my-gemini",<br/>
        ///   "model": "gemini-2.5-flash",<br/>
        ///   "uri": "https://generativelanguage.googleapis.com/v1beta",<br/>
        ///   "auth": {<br/>
        ///     "type": "api_key",<br/>
        ///     "api_key": "your-google-api-key"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// The `uri` field is flexible — you can provide a base URI or a full URL copied from Google docs<br/>
        /// (including model path and `:generateContent` suffix). The system normalizes it automatically.<br/>
        /// ### Custom OpenAI-Compatible<br/>
        /// **Type:** `openai-compatible`<br/>
        /// **Models:** Any self-hosted or custom LLM, such as OpenRouter.<br/>
        /// **Auth:** Bearer or custom header<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-compatible",<br/>
        ///   "name": "my-custom-llm",<br/>
        ///   "model": "llama-3-70b",<br/>
        ///   "uri": "https://my-llm-endpoint.com/v1/chat/completions",<br/>
        ///   "auth": {<br/>
        ///     "type": "bearer",<br/>
        ///     "token": "custom-token"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.Llm> CreateAsync(

            global::G.CreateLLMRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CreateAsResponseAsync(

                request: request,
                requestTimeout: requestTimeout,
                requestTimeoutMillis: requestTimeoutMillis,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Create an LLM<br/>
        /// Integrate external Large Language Models (LLMs) into Vectara for Retrieval Augmented Generation (RAG) and chat. Connect OpenAI API-compatible models from providers like Anthropic, Azure, Google, or custom-hosted endpoints. Once created, reference your custom LLM by name in query generation parameters.<br/>
        /// - Connect external LLMs using OpenAI-compatible API format<br/>
        /// - Configure multiple LLM providers for different use cases<br/>
        /// - Override Vectara's built-in LLMs with your own models<br/>
        /// - Use custom models for RAG, chat, and document summarization<br/>
        /// **Example providers:**<br/>
        /// ### OpenAI<br/>
        /// **Type:** `openai-compatible`<br/>
        /// **Models:** GPT-4o, GPT-5<br/>
        /// **Auth:** Bearer token<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-compatible",<br/>
        ///   "name": "my-gpt5",<br/>
        ///   "model": "gpt-5",<br/>
        ///   "uri": "https://api.openai.com/v1/chat/completions",<br/>
        ///   "auth": {<br/>
        ///     "type": "bearer",<br/>
        ///     "token": "sk-..."<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### OpenAI Responses API<br/>
        /// **Type**: openai-responses<br/>
        /// **Models**: o1-preview, o1-mini, o3-mini (reasoning models)<br/>
        /// **Auth**: Bearer token<br/>
        /// **Note**: For reasoning models that don't support streaming<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-responses",<br/>
        ///   "name": "my-o1",<br/>
        ///   "model": "o1-preview",<br/>
        ///   "uri": "https://api.openai.com/v1/chat/completions",<br/>
        ///   "auth": {<br/>
        ///     "type": "bearer",<br/>
        ///     "token": "sk-..."<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### Anthropic Claude<br/>
        /// **Type:** `openai-compatible`<br/>
        /// **Models:** claude-4-opus, claude-4-5-haiku, claude-4-5-sonnet<br/>
        /// **Auth:** Bearer token with header<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-compatible",<br/>
        ///   "name": "my-claude",<br/>
        ///   "model": "claude-sonnet-4-5-20250929",<br/>
        ///   "uri": "https://api.anthropic.com/v1/messages",<br/>
        ///   "auth": {<br/>
        ///     "type": "bearer",<br/>
        ///     "token": "sk-ant-..."<br/>
        ///   },<br/>
        ///   "headers": {<br/>
        ///     "anthropic-version": "2023-06-01"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### Azure OpenAI<br/>
        /// **Type:** `openai-compatible`<br/>
        /// **Models:** GPT-3.5, GPT-4 (Azure-deployed versions)<br/>
        /// **Auth:** Custom header (api-key)<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-compatible",<br/>
        ///   "name": "my-azure-gpt4",<br/>
        ///   "model": "gpt-4",<br/>
        ///   "uri": "https://YOUR-RESOURCE.openai.azure.com/openai/deployments/YOUR-DEPLOYMENT/chat/completions?api-version=2024-02-15-preview",<br/>
        ///   "auth": {<br/>
        ///     "type": "header",<br/>
        ///     "header": "api-key",<br/>
        ///     "value": "your-azure-key"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### Google Vertex AI (Gemini) — Service Account<br/>
        /// **Type:** `vertex-ai`<br/>
        /// **Models:** gemini-2.5-pro, gemini-2.5-flash<br/>
        /// **Auth:** Service account<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "vertex-ai",<br/>
        ///   "name": "my-gemini",<br/>
        ///   "model": "gemini-2.5-flash",<br/>
        ///   "uri": "https://us-central1-aiplatform.googleapis.com/v1/projects/YOUR-PROJECT/locations/us-central1",<br/>
        ///   "auth": {<br/>
        ///     "type": "service_account",<br/>
        ///     "key_json": "{...service account JSON...}"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### Google AI Studio (Gemini) — API Key<br/>
        /// **Type:** `vertex-ai`<br/>
        /// **Models:** gemini-2.5-pro, gemini-2.5-flash<br/>
        /// **Auth:** API key<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "vertex-ai",<br/>
        ///   "name": "my-gemini",<br/>
        ///   "model": "gemini-2.5-flash",<br/>
        ///   "uri": "https://generativelanguage.googleapis.com/v1beta",<br/>
        ///   "auth": {<br/>
        ///     "type": "api_key",<br/>
        ///     "api_key": "your-google-api-key"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// The `uri` field is flexible — you can provide a base URI or a full URL copied from Google docs<br/>
        /// (including model path and `:generateContent` suffix). The system normalizes it automatically.<br/>
        /// ### Custom OpenAI-Compatible<br/>
        /// **Type:** `openai-compatible`<br/>
        /// **Models:** Any self-hosted or custom LLM, such as OpenRouter.<br/>
        /// **Auth:** Bearer or custom header<br/>
        /// ```json<br/>
        /// {<br/>
        ///   "type": "openai-compatible",<br/>
        ///   "name": "my-custom-llm",<br/>
        ///   "model": "llama-3-70b",<br/>
        ///   "uri": "https://my-llm-endpoint.com/v1/chat/completions",<br/>
        ///   "auth": {<br/>
        ///     "type": "bearer",<br/>
        ///     "token": "custom-token"<br/>
        ///   }<br/>
        /// }<br/>
        /// ```
        /// </summary>
        /// <param name="requestTimeout"></param>
        /// <param name="requestTimeoutMillis"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.Llm>> CreateAsResponseAsync(

            global::G.CreateLLMRequest request,
            int? requestTimeout = default,
            int? requestTimeoutMillis = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareCreateArguments(
                httpClient: HttpClient,
                requestTimeout: ref requestTimeout,
                requestTimeoutMillis: ref requestTimeoutMillis,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateSecurityRequirements,
                operationName: "CreateAsync");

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
                                path: "/v2/llms",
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

            if (requestTimeout != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("Request-Timeout", requestTimeout.ToString());
            }
            if (requestTimeoutMillis != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("Request-Timeout-Millis", requestTimeoutMillis.ToString());
            }

                            var __httpRequestContentBody = request.ToJson(JsonSerializerOptions);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    requestTimeout: requestTimeout,
                    requestTimeoutMillis: requestTimeoutMillis,
                    request: request);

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
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "\"/v2/llms\"",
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
                        __response = await global::G.Api.AutoSDKOAuth2Helpers.SendAsync(
                httpClient: HttpClient,
                request: __httpRequest,
                completionOption: global::G.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                authorizations: __authorizations,
                oAuth2Coordinator: AutoSDKOAuth2State,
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
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "\"/v2/llms\"",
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
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "\"/v2/llms\"",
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
                ProcessCreateResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "\"/v2/llms\"",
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
                                operationId: "Create",
                                methodName: "CreateAsync",
                                pathTemplate: "\"/v2/llms\"",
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
                            // Invalid request body
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::G.BadRequestError? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::G.BadRequestError.FromJson(__content_400, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::G.BadRequestError.FromJson(__content_400, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::G.ApiException<global::G.BadRequestError>.Create(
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
                            // Permissions do not allow creating an LLM
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::G.Error? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::G.Error.FromJson(__content_403, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::G.Error.FromJson(__content_403, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::G.ApiException<global::G.Error>.Create(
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
                                ProcessCreateResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::G.Llm.FromJson(__content, JsonSerializerOptions) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::G.AutoSDKHttpResponse<global::G.Llm>(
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

                                    var __value = await global::G.Llm.FromJsonStreamAsync(__content, JsonSerializerOptions).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::G.AutoSDKHttpResponse<global::G.Llm>(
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