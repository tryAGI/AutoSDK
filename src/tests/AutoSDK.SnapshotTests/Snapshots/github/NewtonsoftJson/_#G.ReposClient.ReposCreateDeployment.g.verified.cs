//HintName: G.ReposClient.ReposCreateDeployment.g.cs

#nullable enable

namespace G
{
    public partial class ReposClient
    {

        private static readonly global::G.AutoSDKServer[] s_ReposCreateDeploymentServers = new global::G.AutoSDKServer[]
        {            new global::G.AutoSDKServer(
                id: "https-api-github-com",
                name: "api.github.com",
                url: "https://api.github.com/",
                description: ""),
        };
        partial void PrepareReposCreateDeploymentArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string owner,
            ref string repo,
            global::G.ReposCreateDeploymentRequest request);
        partial void PrepareReposCreateDeploymentRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string owner,
            string repo,
            global::G.ReposCreateDeploymentRequest request);
        partial void ProcessReposCreateDeploymentResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessReposCreateDeploymentResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Create a deployment<br/>
        /// Deployments offer a few configurable parameters with certain defaults.<br/>
        /// The `ref` parameter can be any named branch, tag, or SHA. At GitHub we often deploy branches and verify them<br/>
        /// before we merge a pull request.<br/>
        /// The `environment` parameter allows deployments to be issued to different runtime environments. Teams often have<br/>
        /// multiple environments for verifying their applications, such as `production`, `staging`, and `qa`. This parameter<br/>
        /// makes it easier to track which environments have requested deployments. The default environment is `production`.<br/>
        /// The `auto_merge` parameter is used to ensure that the requested ref is not behind the repository's default branch. If<br/>
        /// the ref _is_ behind the default branch for the repository, we will attempt to merge it for you. If the merge succeeds,<br/>
        /// the API will return a successful merge commit. If merge conflicts prevent the merge from succeeding, the API will<br/>
        /// return a failure response.<br/>
        /// By default, [commit statuses](https://docs.github.com/rest/commits/statuses) for every submitted context must be in a `success`<br/>
        /// state. The `required_contexts` parameter allows you to specify a subset of contexts that must be `success`, or to<br/>
        /// specify contexts that have not yet been submitted. You are not required to use commit statuses to deploy. If you do<br/>
        /// not require any contexts or create any commit statuses, the deployment will always succeed.<br/>
        /// The `payload` parameter is available for any extra information that a deployment system might need. It is a JSON text<br/>
        /// field that will be passed on when a deployment event is dispatched.<br/>
        /// The `task` parameter is used by the deployment system to allow different execution paths. In the web world this might<br/>
        /// be `deploy:migrations` to run schema changes on the system. In the compiled world this could be a flag to compile an<br/>
        /// application with debugging enabled.<br/>
        /// Merged branch response:<br/>
        /// You will see this response when GitHub automatically merges the base branch into the topic branch instead of creating<br/>
        /// a deployment. This auto-merge happens when:<br/>
        /// *   Auto-merge option is enabled in the repository<br/>
        /// *   Topic branch does not include the latest changes on the base branch, which is `master` in the response example<br/>
        /// *   There are no merge conflicts<br/>
        /// If there are no new commits in the base branch, a new request to create a deployment should give a successful<br/>
        /// response.<br/>
        /// Merge conflict response:<br/>
        /// This error happens when the `auto_merge` option is enabled and when the default branch (in this case `master`), can't<br/>
        /// be merged into the branch that's being deployed (in this case `topic-branch`), due to merge conflicts.<br/>
        /// Failed commit status checks:<br/>
        /// This error happens when the `required_contexts` parameter indicates that one or more contexts need to have a `success`<br/>
        /// status for the commit to be deployed, but one or more of the required contexts do not have a state of `success`.<br/>
        /// OAuth app tokens and personal access tokens (classic) need the `repo` or `repo_deployment` scope to use this endpoint.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.Deployment> ReposCreateDeploymentAsync(
            string owner,
            string repo,

            global::G.ReposCreateDeploymentRequest request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ReposCreateDeploymentAsResponseAsync(
                owner: owner,
                repo: repo,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Create a deployment<br/>
        /// Deployments offer a few configurable parameters with certain defaults.<br/>
        /// The `ref` parameter can be any named branch, tag, or SHA. At GitHub we often deploy branches and verify them<br/>
        /// before we merge a pull request.<br/>
        /// The `environment` parameter allows deployments to be issued to different runtime environments. Teams often have<br/>
        /// multiple environments for verifying their applications, such as `production`, `staging`, and `qa`. This parameter<br/>
        /// makes it easier to track which environments have requested deployments. The default environment is `production`.<br/>
        /// The `auto_merge` parameter is used to ensure that the requested ref is not behind the repository's default branch. If<br/>
        /// the ref _is_ behind the default branch for the repository, we will attempt to merge it for you. If the merge succeeds,<br/>
        /// the API will return a successful merge commit. If merge conflicts prevent the merge from succeeding, the API will<br/>
        /// return a failure response.<br/>
        /// By default, [commit statuses](https://docs.github.com/rest/commits/statuses) for every submitted context must be in a `success`<br/>
        /// state. The `required_contexts` parameter allows you to specify a subset of contexts that must be `success`, or to<br/>
        /// specify contexts that have not yet been submitted. You are not required to use commit statuses to deploy. If you do<br/>
        /// not require any contexts or create any commit statuses, the deployment will always succeed.<br/>
        /// The `payload` parameter is available for any extra information that a deployment system might need. It is a JSON text<br/>
        /// field that will be passed on when a deployment event is dispatched.<br/>
        /// The `task` parameter is used by the deployment system to allow different execution paths. In the web world this might<br/>
        /// be `deploy:migrations` to run schema changes on the system. In the compiled world this could be a flag to compile an<br/>
        /// application with debugging enabled.<br/>
        /// Merged branch response:<br/>
        /// You will see this response when GitHub automatically merges the base branch into the topic branch instead of creating<br/>
        /// a deployment. This auto-merge happens when:<br/>
        /// *   Auto-merge option is enabled in the repository<br/>
        /// *   Topic branch does not include the latest changes on the base branch, which is `master` in the response example<br/>
        /// *   There are no merge conflicts<br/>
        /// If there are no new commits in the base branch, a new request to create a deployment should give a successful<br/>
        /// response.<br/>
        /// Merge conflict response:<br/>
        /// This error happens when the `auto_merge` option is enabled and when the default branch (in this case `master`), can't<br/>
        /// be merged into the branch that's being deployed (in this case `topic-branch`), due to merge conflicts.<br/>
        /// Failed commit status checks:<br/>
        /// This error happens when the `required_contexts` parameter indicates that one or more contexts need to have a `success`<br/>
        /// status for the commit to be deployed, but one or more of the required contexts do not have a state of `success`.<br/>
        /// OAuth app tokens and personal access tokens (classic) need the `repo` or `repo_deployment` scope to use this endpoint.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::G.Deployment>> ReposCreateDeploymentAsResponseAsync(
            string owner,
            string repo,

            global::G.ReposCreateDeploymentRequest request,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareReposCreateDeploymentArguments(
                httpClient: HttpClient,
                owner: ref owner,
                repo: ref repo,
                request: request);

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
                                path: $"/repos/{owner}/{repo}/deployments",
                                baseUri: ResolveBaseUri(
                                servers: s_ReposCreateDeploymentServers,
                                defaultBaseUrl: "https://api.github.com/"));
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
                PrepareReposCreateDeploymentRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    owner: owner,
                    repo: repo,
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
                                operationId: "ReposCreateDeployment",
                                methodName: "ReposCreateDeploymentAsync",
                                pathTemplate: "$\"/repos/{owner}/{repo}/deployments\"",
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
                                operationId: "ReposCreateDeployment",
                                methodName: "ReposCreateDeploymentAsync",
                                pathTemplate: "$\"/repos/{owner}/{repo}/deployments\"",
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
                                operationId: "ReposCreateDeployment",
                                methodName: "ReposCreateDeploymentAsync",
                                pathTemplate: "$\"/repos/{owner}/{repo}/deployments\"",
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
                ProcessReposCreateDeploymentResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ReposCreateDeployment",
                                methodName: "ReposCreateDeploymentAsync",
                                pathTemplate: "$\"/repos/{owner}/{repo}/deployments\"",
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
                                operationId: "ReposCreateDeployment",
                                methodName: "ReposCreateDeploymentAsync",
                                pathTemplate: "$\"/repos/{owner}/{repo}/deployments\"",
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
                            if ((int)__response.StatusCode == 409)
                            {
                                string? __content_409 = null;
                                global::System.Exception? __exception_409 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_409 = __ex;
                                }


                                throw global::G.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_409 is { Length: > 0 } ? __content_409 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_409,
                                    responseBody: __content_409,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Validation failed, or the endpoint has been spammed.
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::G.ValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.ValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::G.ValidationError.FromJson(__content_422, JsonSerializerOptions);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::G.ApiException<global::G.ValidationError>.Create(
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
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessReposCreateDeploymentResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::G.Deployment.FromJson(__content, JsonSerializerOptions) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::G.AutoSDKHttpResponse<global::G.Deployment>(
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

                                    var __value = await global::G.Deployment.FromJsonStreamAsync(__content, JsonSerializerOptions).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::G.AutoSDKHttpResponse<global::G.Deployment>(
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
        /// Create a deployment<br/>
        /// Deployments offer a few configurable parameters with certain defaults.<br/>
        /// The `ref` parameter can be any named branch, tag, or SHA. At GitHub we often deploy branches and verify them<br/>
        /// before we merge a pull request.<br/>
        /// The `environment` parameter allows deployments to be issued to different runtime environments. Teams often have<br/>
        /// multiple environments for verifying their applications, such as `production`, `staging`, and `qa`. This parameter<br/>
        /// makes it easier to track which environments have requested deployments. The default environment is `production`.<br/>
        /// The `auto_merge` parameter is used to ensure that the requested ref is not behind the repository's default branch. If<br/>
        /// the ref _is_ behind the default branch for the repository, we will attempt to merge it for you. If the merge succeeds,<br/>
        /// the API will return a successful merge commit. If merge conflicts prevent the merge from succeeding, the API will<br/>
        /// return a failure response.<br/>
        /// By default, [commit statuses](https://docs.github.com/rest/commits/statuses) for every submitted context must be in a `success`<br/>
        /// state. The `required_contexts` parameter allows you to specify a subset of contexts that must be `success`, or to<br/>
        /// specify contexts that have not yet been submitted. You are not required to use commit statuses to deploy. If you do<br/>
        /// not require any contexts or create any commit statuses, the deployment will always succeed.<br/>
        /// The `payload` parameter is available for any extra information that a deployment system might need. It is a JSON text<br/>
        /// field that will be passed on when a deployment event is dispatched.<br/>
        /// The `task` parameter is used by the deployment system to allow different execution paths. In the web world this might<br/>
        /// be `deploy:migrations` to run schema changes on the system. In the compiled world this could be a flag to compile an<br/>
        /// application with debugging enabled.<br/>
        /// Merged branch response:<br/>
        /// You will see this response when GitHub automatically merges the base branch into the topic branch instead of creating<br/>
        /// a deployment. This auto-merge happens when:<br/>
        /// *   Auto-merge option is enabled in the repository<br/>
        /// *   Topic branch does not include the latest changes on the base branch, which is `master` in the response example<br/>
        /// *   There are no merge conflicts<br/>
        /// If there are no new commits in the base branch, a new request to create a deployment should give a successful<br/>
        /// response.<br/>
        /// Merge conflict response:<br/>
        /// This error happens when the `auto_merge` option is enabled and when the default branch (in this case `master`), can't<br/>
        /// be merged into the branch that's being deployed (in this case `topic-branch`), due to merge conflicts.<br/>
        /// Failed commit status checks:<br/>
        /// This error happens when the `required_contexts` parameter indicates that one or more contexts need to have a `success`<br/>
        /// status for the commit to be deployed, but one or more of the required contexts do not have a state of `success`.<br/>
        /// OAuth app tokens and personal access tokens (classic) need the `repo` or `repo_deployment` scope to use this endpoint.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="ref">
        /// The ref to deploy. This can be a branch, tag, or SHA.
        /// </param>
        /// <param name="task">
        /// Specifies a task to execute (e.g., `deploy` or `deploy:migrations`).<br/>
        /// Default Value: deploy
        /// </param>
        /// <param name="autoMerge">
        /// Attempts to automatically merge the default branch into the requested ref, if it's behind the default branch.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requiredContexts">
        /// The [status](https://docs.github.com/rest/commits/statuses) contexts to verify against commit status checks. If you omit this parameter, GitHub verifies all unique contexts before creating a deployment. To bypass checking entirely, pass an empty array. Defaults to all unique contexts.
        /// </param>
        /// <param name="payload"></param>
        /// <param name="environment">
        /// Name for the target deployment environment (e.g., `production`, `staging`, `qa`).<br/>
        /// Default Value: production
        /// </param>
        /// <param name="description">
        /// Short description of the deployment.
        /// </param>
        /// <param name="transientEnvironment">
        /// Specifies if the given environment is specific to the deployment and will no longer exist at some point in the future. Default: `false`<br/>
        /// Default Value: false
        /// </param>
        /// <param name="productionEnvironment">
        /// Specifies if the given environment is one that end-users directly interact with. Default: `true` when `environment` is `production` and `false` otherwise.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.Deployment> ReposCreateDeploymentAsync(
            string owner,
            string repo,
            string @ref,
            string? task = default,
            bool? autoMerge = default,
            global::System.Collections.Generic.IList<string>? requiredContexts = default,
            global::G.OneOf<object, string>? payload = default,
            string? environment = default,
            string? description = default,
            bool? transientEnvironment = default,
            bool? productionEnvironment = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::G.ReposCreateDeploymentRequest
            {
                Ref = @ref,
                Task = task,
                AutoMerge = autoMerge,
                RequiredContexts = requiredContexts,
                Payload = payload,
                Environment = environment,
                Description = description,
                TransientEnvironment = transientEnvironment,
                ProductionEnvironment = productionEnvironment,
            };

            return await ReposCreateDeploymentAsync(
                owner: owner,
                repo: repo,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}