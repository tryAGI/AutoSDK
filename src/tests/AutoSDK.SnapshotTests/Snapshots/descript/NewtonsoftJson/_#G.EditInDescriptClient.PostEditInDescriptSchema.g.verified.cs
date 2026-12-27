//HintName: G.EditInDescriptClient.PostEditInDescriptSchema.g.cs

#nullable enable

namespace G
{
    public partial class EditInDescriptClient
    {


        private static readonly global::G.EndPointSecurityRequirement s_PostEditInDescriptSchemaSecurityRequirement0 =
            new global::G.EndPointSecurityRequirement
            {
                Authorizations = new global::G.EndPointAuthorizationRequirement[]
                {                    new global::G.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "BearerAuth",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::G.EndPointSecurityRequirement[] s_PostEditInDescriptSchemaSecurityRequirements =
            new global::G.EndPointSecurityRequirement[]
            {                s_PostEditInDescriptSchemaSecurityRequirement0,
            };
        partial void PreparePostEditInDescriptSchemaArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::G.EditInDescriptSchemaPostBody request);
        partial void PreparePostEditInDescriptSchemaRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::G.EditInDescriptSchemaPostBody request);
        partial void ProcessPostEditInDescriptSchemaResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessPostEditInDescriptSchemaResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Create Import URL<br/>
        /// Create an Import URL by sending a Project schema to Descript API from your service's backend.<br/>
        /// ### Import Schema<br/>
        /// Our import schemas are specified as a minimal JSON list of files which is detailed in full at the bottom of this<br/>
        /// section. At it's smallest, the request body looks like:<br/>
        /// ```<br/>
        /// {<br/>
        ///   "partner_drive_id": "162c61d1-6ced-4b25-a622-7dba922983ee",<br/>
        ///   "project_schema": {<br/>
        ///     "schema_version": "1.0.0",<br/>
        ///     "files": [{"uri": "https://descriptusercontent.com/jane.wav?signature=d182bca64bf94a1483d2fd16b579f955"}]<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### File Access<br/>
        /// The file paths provided in the schema need to either be public or pre-signed URIs with enough time before<br/>
        /// expiration for failures and retries, we suggest URIs that won't expire for 48 hours. We ask that the files have<br/>
        /// already been saved when the import link is generated to minimize cases where we're waiting for eventually<br/>
        /// consistent storage of files that will never be written. We will, however, wait for eventual consistency of the<br/>
        /// storage layer and retry fetching files before eventually timing out.<br/>
        /// Files must be hosted on preapproved hosts as our import process has an allow list which it checks URIs against.<br/>
        /// Files will be requested with `User-Agent: Descriptbot/1.0` (version may change) for tracking purposes.<br/>
        /// ### Import link expiration<br/>
        /// Import links are no longer valid after a user imports their data once. Viewing an already used import link will<br/>
        /// not allow for importing again and will not provide access to a previously created Descript Project. Partners are<br/>
        /// able to generate a new import link at any time, regardless of if a previous import link has been used.<br/>
        /// The API does not currently provide partners with a link to the Descript Project, though users will be redirected<br/>
        /// to it from Descript's web interface the first time they import files, and can always find the Project in Descript.<br/>
        /// Import links expire after 3 hours and attempting to use an import link after the pre-signed links in the schema<br/>
        /// file have expired will result in an error, so we recommend generating the import link after the user has clicked<br/>
        /// the Edit in Descript button.<br/>
        /// ### Supported media specification<br/>
        /// We recommend sending the highest quality, uncompressed versions of files available to you. If you have multiple<br/>
        /// tracks, we recommend prioritizing sending us the full multi-track sequence over a combined file.<br/>
        /// * Audio: WAV, FLAC, AAC, MP3<br/>
        /// * Video: h264, HEVC (container: MOV, MP4)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.EditInDescriptSchemaPostResponse> PostEditInDescriptSchemaAsync(

            global::G.EditInDescriptSchemaPostBody request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await PostEditInDescriptSchemaAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Create Import URL<br/>
        /// Create an Import URL by sending a Project schema to Descript API from your service's backend.<br/>
        /// ### Import Schema<br/>
        /// Our import schemas are specified as a minimal JSON list of files which is detailed in full at the bottom of this<br/>
        /// section. At it's smallest, the request body looks like:<br/>
        /// ```<br/>
        /// {<br/>
        ///   "partner_drive_id": "162c61d1-6ced-4b25-a622-7dba922983ee",<br/>
        ///   "project_schema": {<br/>
        ///     "schema_version": "1.0.0",<br/>
        ///     "files": [{"uri": "https://descriptusercontent.com/jane.wav?signature=d182bca64bf94a1483d2fd16b579f955"}]<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### File Access<br/>
        /// The file paths provided in the schema need to either be public or pre-signed URIs with enough time before<br/>
        /// expiration for failures and retries, we suggest URIs that won't expire for 48 hours. We ask that the files have<br/>
        /// already been saved when the import link is generated to minimize cases where we're waiting for eventually<br/>
        /// consistent storage of files that will never be written. We will, however, wait for eventual consistency of the<br/>
        /// storage layer and retry fetching files before eventually timing out.<br/>
        /// Files must be hosted on preapproved hosts as our import process has an allow list which it checks URIs against.<br/>
        /// Files will be requested with `User-Agent: Descriptbot/1.0` (version may change) for tracking purposes.<br/>
        /// ### Import link expiration<br/>
        /// Import links are no longer valid after a user imports their data once. Viewing an already used import link will<br/>
        /// not allow for importing again and will not provide access to a previously created Descript Project. Partners are<br/>
        /// able to generate a new import link at any time, regardless of if a previous import link has been used.<br/>
        /// The API does not currently provide partners with a link to the Descript Project, though users will be redirected<br/>
        /// to it from Descript's web interface the first time they import files, and can always find the Project in Descript.<br/>
        /// Import links expire after 3 hours and attempting to use an import link after the pre-signed links in the schema<br/>
        /// file have expired will result in an error, so we recommend generating the import link after the user has clicked<br/>
        /// the Edit in Descript button.<br/>
        /// ### Supported media specification<br/>
        /// We recommend sending the highest quality, uncompressed versions of files available to you. If you have multiple<br/>
        /// tracks, we recommend prioritizing sending us the full multi-track sequence over a combined file.<br/>
        /// * Audio: WAV, FLAC, AAC, MP3<br/>
        /// * Video: h264, HEVC (container: MOV, MP4)
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.EditInDescriptSchemaPostResponse>> PostEditInDescriptSchemaAsResponseAsync(

            global::G.EditInDescriptSchemaPostBody request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PreparePostEditInDescriptSchemaArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_PostEditInDescriptSchemaSecurityRequirements,
                operationName: "PostEditInDescriptSchemaAsync");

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
                                path: "/edit_in_descript/schema",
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
                PreparePostEditInDescriptSchemaRequest(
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
                                operationId: "PostEditInDescriptSchema",
                                methodName: "PostEditInDescriptSchemaAsync",
                                pathTemplate: "\"/edit_in_descript/schema\"",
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
                                operationId: "PostEditInDescriptSchema",
                                methodName: "PostEditInDescriptSchemaAsync",
                                pathTemplate: "\"/edit_in_descript/schema\"",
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
                                operationId: "PostEditInDescriptSchema",
                                methodName: "PostEditInDescriptSchemaAsync",
                                pathTemplate: "\"/edit_in_descript/schema\"",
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
                ProcessPostEditInDescriptSchemaResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "PostEditInDescriptSchema",
                                methodName: "PostEditInDescriptSchemaAsync",
                                pathTemplate: "\"/edit_in_descript/schema\"",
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
                                operationId: "PostEditInDescriptSchema",
                                methodName: "PostEditInDescriptSchemaAsync",
                                pathTemplate: "\"/edit_in_descript/schema\"",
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
                            // 
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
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
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Too many requests - rate limit exceeded. Use the `Retry-After` header to determine when to retry. 
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::G.Error429? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::G.Error429.FromJson(__content_429, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::G.Error429.FromJson(__content_429, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::G.ApiException<global::G.Error429>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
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
                                ProcessPostEditInDescriptSchemaResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::G.EditInDescriptSchemaPostResponse.FromJson(__content, JsonSerializerOptions) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::G.AutoSDKHttpResponse<global::G.EditInDescriptSchemaPostResponse>(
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

                                    var __value = await global::G.EditInDescriptSchemaPostResponse.FromJsonStreamAsync(__content, JsonSerializerOptions).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::G.AutoSDKHttpResponse<global::G.EditInDescriptSchemaPostResponse>(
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
        /// <summary>
        /// Create Import URL<br/>
        /// Create an Import URL by sending a Project schema to Descript API from your service's backend.<br/>
        /// ### Import Schema<br/>
        /// Our import schemas are specified as a minimal JSON list of files which is detailed in full at the bottom of this<br/>
        /// section. At it's smallest, the request body looks like:<br/>
        /// ```<br/>
        /// {<br/>
        ///   "partner_drive_id": "162c61d1-6ced-4b25-a622-7dba922983ee",<br/>
        ///   "project_schema": {<br/>
        ///     "schema_version": "1.0.0",<br/>
        ///     "files": [{"uri": "https://descriptusercontent.com/jane.wav?signature=d182bca64bf94a1483d2fd16b579f955"}]<br/>
        ///   }<br/>
        /// }<br/>
        /// ```<br/>
        /// ### File Access<br/>
        /// The file paths provided in the schema need to either be public or pre-signed URIs with enough time before<br/>
        /// expiration for failures and retries, we suggest URIs that won't expire for 48 hours. We ask that the files have<br/>
        /// already been saved when the import link is generated to minimize cases where we're waiting for eventually<br/>
        /// consistent storage of files that will never be written. We will, however, wait for eventual consistency of the<br/>
        /// storage layer and retry fetching files before eventually timing out.<br/>
        /// Files must be hosted on preapproved hosts as our import process has an allow list which it checks URIs against.<br/>
        /// Files will be requested with `User-Agent: Descriptbot/1.0` (version may change) for tracking purposes.<br/>
        /// ### Import link expiration<br/>
        /// Import links are no longer valid after a user imports their data once. Viewing an already used import link will<br/>
        /// not allow for importing again and will not provide access to a previously created Descript Project. Partners are<br/>
        /// able to generate a new import link at any time, regardless of if a previous import link has been used.<br/>
        /// The API does not currently provide partners with a link to the Descript Project, though users will be redirected<br/>
        /// to it from Descript's web interface the first time they import files, and can always find the Project in Descript.<br/>
        /// Import links expire after 3 hours and attempting to use an import link after the pre-signed links in the schema<br/>
        /// file have expired will result in an error, so we recommend generating the import link after the user has clicked<br/>
        /// the Edit in Descript button.<br/>
        /// ### Supported media specification<br/>
        /// We recommend sending the highest quality, uncompressed versions of files available to you. If you have multiple<br/>
        /// tracks, we recommend prioritizing sending us the full multi-track sequence over a combined file.<br/>
        /// * Audio: WAV, FLAC, AAC, MP3<br/>
        /// * Video: h264, HEVC (container: MOV, MP4)
        /// </summary>
        /// <param name="partnerDriveId">
        /// The drive id associated with the auth token.<br/>
        /// Example: aa3b2d8d-e5ca-41c2-8801-683328293fb9
        /// </param>
        /// <param name="projectSchema">
        /// The Project schema
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.EditInDescriptSchemaPostResponse> PostEditInDescriptSchemaAsync(
            global::System.Guid partnerDriveId,
            global::G.EditInDescriptSchemaPostBodyProjectSchema projectSchema,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::G.EditInDescriptSchemaPostBody
            {
                PartnerDriveId = partnerDriveId,
                ProjectSchema = projectSchema,
            };

            return await PostEditInDescriptSchemaAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}