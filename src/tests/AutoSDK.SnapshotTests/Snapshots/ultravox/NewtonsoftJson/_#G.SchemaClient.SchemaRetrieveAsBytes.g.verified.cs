//HintName: G.SchemaClient.SchemaRetrieveAsBytes.g.cs

#nullable enable

namespace G
{
    public partial class SchemaClient
    {


        private static readonly global::G.EndPointSecurityRequirement s_SchemaRetrieveAsBytesSecurityRequirement0 =
            new global::G.EndPointSecurityRequirement
            {
                Authorizations = new global::G.EndPointAuthorizationRequirement[]
                { 
                },
            };
        private static readonly global::G.EndPointSecurityRequirement[] s_SchemaRetrieveAsBytesSecurityRequirements =
            new global::G.EndPointSecurityRequirement[]
            {                s_SchemaRetrieveAsBytesSecurityRequirement0,
            };
        partial void PrepareSchemaRetrieveAsBytesArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref global::G.SchemaRetrieveFormat? format,
            ref global::G.SchemaRetrieveLang? lang);
        partial void PrepareSchemaRetrieveAsBytesRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::G.SchemaRetrieveFormat? format,
            global::G.SchemaRetrieveLang? lang);
        partial void ProcessSchemaRetrieveAsBytesResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessSchemaRetrieveAsBytesResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref byte[] content);

        /// <summary>
        /// OpenApi3 schema for this API. Format can be selected via content negotiation.<br/>
        /// - YAML: application/vnd.oai.openapi<br/>
        /// - JSON: application/vnd.oai.openapi+json
        /// </summary>
        /// <param name="format"></param>
        /// <param name="lang"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<byte[]> SchemaRetrieveAsBytesAsync(
            global::G.SchemaRetrieveFormat? format = default,
            global::G.SchemaRetrieveLang? lang = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await SchemaRetrieveAsBytesAsResponseAsync(
                format: format,
                lang: lang,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// OpenApi3 schema for this API. Format can be selected via content negotiation.<br/>
        /// - YAML: application/vnd.oai.openapi<br/>
        /// - JSON: application/vnd.oai.openapi+json
        /// </summary>
        /// <param name="format"></param>
        /// <param name="lang"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::System.IO.Stream> SchemaRetrieveAsBytesAsStreamAsync(
            global::G.SchemaRetrieveFormat? format = default,
            global::G.SchemaRetrieveLang? lang = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareSchemaRetrieveAsBytesArguments(
                httpClient: HttpClient,
                format: ref format,
                lang: ref lang);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_SchemaRetrieveAsBytesSecurityRequirements,
                operationName: "SchemaRetrieveAsBytesAsync");

            var formatValue = format switch
            {
                global::G.SchemaRetrieveFormat.Json => "json",
                global::G.SchemaRetrieveFormat.Yaml => "yaml",
                _ => throw new global::System.NotImplementedException("Enum value not implemented."),
            };
            var langValue = lang switch
            {
                global::G.SchemaRetrieveLang.Af => "af",
                global::G.SchemaRetrieveLang.Ar => "ar",
                global::G.SchemaRetrieveLang.ArDz => "ar-dz",
                global::G.SchemaRetrieveLang.Ast => "ast",
                global::G.SchemaRetrieveLang.Az => "az",
                global::G.SchemaRetrieveLang.Be => "be",
                global::G.SchemaRetrieveLang.Bg => "bg",
                global::G.SchemaRetrieveLang.Bn => "bn",
                global::G.SchemaRetrieveLang.Br => "br",
                global::G.SchemaRetrieveLang.Bs => "bs",
                global::G.SchemaRetrieveLang.Ca => "ca",
                global::G.SchemaRetrieveLang.Ckb => "ckb",
                global::G.SchemaRetrieveLang.Cs => "cs",
                global::G.SchemaRetrieveLang.Cy => "cy",
                global::G.SchemaRetrieveLang.Da => "da",
                global::G.SchemaRetrieveLang.De => "de",
                global::G.SchemaRetrieveLang.Dsb => "dsb",
                global::G.SchemaRetrieveLang.El => "el",
                global::G.SchemaRetrieveLang.En => "en",
                global::G.SchemaRetrieveLang.EnAu => "en-au",
                global::G.SchemaRetrieveLang.EnGb => "en-gb",
                global::G.SchemaRetrieveLang.Eo => "eo",
                global::G.SchemaRetrieveLang.Es => "es",
                global::G.SchemaRetrieveLang.EsAr => "es-ar",
                global::G.SchemaRetrieveLang.EsCo => "es-co",
                global::G.SchemaRetrieveLang.EsMx => "es-mx",
                global::G.SchemaRetrieveLang.EsNi => "es-ni",
                global::G.SchemaRetrieveLang.EsVe => "es-ve",
                global::G.SchemaRetrieveLang.Et => "et",
                global::G.SchemaRetrieveLang.Eu => "eu",
                global::G.SchemaRetrieveLang.Fa => "fa",
                global::G.SchemaRetrieveLang.Fi => "fi",
                global::G.SchemaRetrieveLang.Fr => "fr",
                global::G.SchemaRetrieveLang.Fy => "fy",
                global::G.SchemaRetrieveLang.Ga => "ga",
                global::G.SchemaRetrieveLang.Gd => "gd",
                global::G.SchemaRetrieveLang.Gl => "gl",
                global::G.SchemaRetrieveLang.He => "he",
                global::G.SchemaRetrieveLang.Hi => "hi",
                global::G.SchemaRetrieveLang.Hr => "hr",
                global::G.SchemaRetrieveLang.Hsb => "hsb",
                global::G.SchemaRetrieveLang.Hu => "hu",
                global::G.SchemaRetrieveLang.Hy => "hy",
                global::G.SchemaRetrieveLang.Ia => "ia",
                global::G.SchemaRetrieveLang.Id => "id",
                global::G.SchemaRetrieveLang.Ig => "ig",
                global::G.SchemaRetrieveLang.Io => "io",
                global::G.SchemaRetrieveLang.Is => "is",
                global::G.SchemaRetrieveLang.It => "it",
                global::G.SchemaRetrieveLang.Ja => "ja",
                global::G.SchemaRetrieveLang.Ka => "ka",
                global::G.SchemaRetrieveLang.Kab => "kab",
                global::G.SchemaRetrieveLang.Kk => "kk",
                global::G.SchemaRetrieveLang.Km => "km",
                global::G.SchemaRetrieveLang.Kn => "kn",
                global::G.SchemaRetrieveLang.Ko => "ko",
                global::G.SchemaRetrieveLang.Ky => "ky",
                global::G.SchemaRetrieveLang.Lb => "lb",
                global::G.SchemaRetrieveLang.Lt => "lt",
                global::G.SchemaRetrieveLang.Lv => "lv",
                global::G.SchemaRetrieveLang.Mk => "mk",
                global::G.SchemaRetrieveLang.Ml => "ml",
                global::G.SchemaRetrieveLang.Mn => "mn",
                global::G.SchemaRetrieveLang.Mr => "mr",
                global::G.SchemaRetrieveLang.Ms => "ms",
                global::G.SchemaRetrieveLang.My => "my",
                global::G.SchemaRetrieveLang.Nb => "nb",
                global::G.SchemaRetrieveLang.Ne => "ne",
                global::G.SchemaRetrieveLang.Nl => "nl",
                global::G.SchemaRetrieveLang.Nn => "nn",
                global::G.SchemaRetrieveLang.Os => "os",
                global::G.SchemaRetrieveLang.Pa => "pa",
                global::G.SchemaRetrieveLang.Pl => "pl",
                global::G.SchemaRetrieveLang.Pt => "pt",
                global::G.SchemaRetrieveLang.PtBr => "pt-br",
                global::G.SchemaRetrieveLang.Ro => "ro",
                global::G.SchemaRetrieveLang.Ru => "ru",
                global::G.SchemaRetrieveLang.Sk => "sk",
                global::G.SchemaRetrieveLang.Sl => "sl",
                global::G.SchemaRetrieveLang.Sq => "sq",
                global::G.SchemaRetrieveLang.Sr => "sr",
                global::G.SchemaRetrieveLang.SrLatn => "sr-latn",
                global::G.SchemaRetrieveLang.Sv => "sv",
                global::G.SchemaRetrieveLang.Sw => "sw",
                global::G.SchemaRetrieveLang.Ta => "ta",
                global::G.SchemaRetrieveLang.Te => "te",
                global::G.SchemaRetrieveLang.Tg => "tg",
                global::G.SchemaRetrieveLang.Th => "th",
                global::G.SchemaRetrieveLang.Tk => "tk",
                global::G.SchemaRetrieveLang.Tr => "tr",
                global::G.SchemaRetrieveLang.Tt => "tt",
                global::G.SchemaRetrieveLang.Udm => "udm",
                global::G.SchemaRetrieveLang.Ug => "ug",
                global::G.SchemaRetrieveLang.Uk => "uk",
                global::G.SchemaRetrieveLang.Ur => "ur",
                global::G.SchemaRetrieveLang.Uz => "uz",
                global::G.SchemaRetrieveLang.Vi => "vi",
                global::G.SchemaRetrieveLang.ZhHans => "zh-hans",
                global::G.SchemaRetrieveLang.ZhHant => "zh-hant",
                _ => throw new global::System.NotImplementedException("Enum value not implemented."),
            };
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
                                path: "/api/schema/",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("format", format?.ToValueString())
                                .AddOptionalParameter("lang", lang?.ToValueString())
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

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/vnd.oai.openapi");
                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareSchemaRetrieveAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    format: format,
                    lang: lang);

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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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

                try
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessSchemaRetrieveAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
        /// OpenApi3 schema for this API. Format can be selected via content negotiation.<br/>
        /// - YAML: application/vnd.oai.openapi<br/>
        /// - JSON: application/vnd.oai.openapi+json
        /// </summary>
        /// <param name="format"></param>
        /// <param name="lang"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<global::System.IO.Stream>> SchemaRetrieveAsBytesAsStreamAsResponseAsync(
            global::G.SchemaRetrieveFormat? format = default,
            global::G.SchemaRetrieveLang? lang = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareSchemaRetrieveAsBytesArguments(
                httpClient: HttpClient,
                format: ref format,
                lang: ref lang);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_SchemaRetrieveAsBytesSecurityRequirements,
                operationName: "SchemaRetrieveAsBytesAsync");

            var formatValue = format switch
            {
                global::G.SchemaRetrieveFormat.Json => "json",
                global::G.SchemaRetrieveFormat.Yaml => "yaml",
                _ => throw new global::System.NotImplementedException("Enum value not implemented."),
            };
            var langValue = lang switch
            {
                global::G.SchemaRetrieveLang.Af => "af",
                global::G.SchemaRetrieveLang.Ar => "ar",
                global::G.SchemaRetrieveLang.ArDz => "ar-dz",
                global::G.SchemaRetrieveLang.Ast => "ast",
                global::G.SchemaRetrieveLang.Az => "az",
                global::G.SchemaRetrieveLang.Be => "be",
                global::G.SchemaRetrieveLang.Bg => "bg",
                global::G.SchemaRetrieveLang.Bn => "bn",
                global::G.SchemaRetrieveLang.Br => "br",
                global::G.SchemaRetrieveLang.Bs => "bs",
                global::G.SchemaRetrieveLang.Ca => "ca",
                global::G.SchemaRetrieveLang.Ckb => "ckb",
                global::G.SchemaRetrieveLang.Cs => "cs",
                global::G.SchemaRetrieveLang.Cy => "cy",
                global::G.SchemaRetrieveLang.Da => "da",
                global::G.SchemaRetrieveLang.De => "de",
                global::G.SchemaRetrieveLang.Dsb => "dsb",
                global::G.SchemaRetrieveLang.El => "el",
                global::G.SchemaRetrieveLang.En => "en",
                global::G.SchemaRetrieveLang.EnAu => "en-au",
                global::G.SchemaRetrieveLang.EnGb => "en-gb",
                global::G.SchemaRetrieveLang.Eo => "eo",
                global::G.SchemaRetrieveLang.Es => "es",
                global::G.SchemaRetrieveLang.EsAr => "es-ar",
                global::G.SchemaRetrieveLang.EsCo => "es-co",
                global::G.SchemaRetrieveLang.EsMx => "es-mx",
                global::G.SchemaRetrieveLang.EsNi => "es-ni",
                global::G.SchemaRetrieveLang.EsVe => "es-ve",
                global::G.SchemaRetrieveLang.Et => "et",
                global::G.SchemaRetrieveLang.Eu => "eu",
                global::G.SchemaRetrieveLang.Fa => "fa",
                global::G.SchemaRetrieveLang.Fi => "fi",
                global::G.SchemaRetrieveLang.Fr => "fr",
                global::G.SchemaRetrieveLang.Fy => "fy",
                global::G.SchemaRetrieveLang.Ga => "ga",
                global::G.SchemaRetrieveLang.Gd => "gd",
                global::G.SchemaRetrieveLang.Gl => "gl",
                global::G.SchemaRetrieveLang.He => "he",
                global::G.SchemaRetrieveLang.Hi => "hi",
                global::G.SchemaRetrieveLang.Hr => "hr",
                global::G.SchemaRetrieveLang.Hsb => "hsb",
                global::G.SchemaRetrieveLang.Hu => "hu",
                global::G.SchemaRetrieveLang.Hy => "hy",
                global::G.SchemaRetrieveLang.Ia => "ia",
                global::G.SchemaRetrieveLang.Id => "id",
                global::G.SchemaRetrieveLang.Ig => "ig",
                global::G.SchemaRetrieveLang.Io => "io",
                global::G.SchemaRetrieveLang.Is => "is",
                global::G.SchemaRetrieveLang.It => "it",
                global::G.SchemaRetrieveLang.Ja => "ja",
                global::G.SchemaRetrieveLang.Ka => "ka",
                global::G.SchemaRetrieveLang.Kab => "kab",
                global::G.SchemaRetrieveLang.Kk => "kk",
                global::G.SchemaRetrieveLang.Km => "km",
                global::G.SchemaRetrieveLang.Kn => "kn",
                global::G.SchemaRetrieveLang.Ko => "ko",
                global::G.SchemaRetrieveLang.Ky => "ky",
                global::G.SchemaRetrieveLang.Lb => "lb",
                global::G.SchemaRetrieveLang.Lt => "lt",
                global::G.SchemaRetrieveLang.Lv => "lv",
                global::G.SchemaRetrieveLang.Mk => "mk",
                global::G.SchemaRetrieveLang.Ml => "ml",
                global::G.SchemaRetrieveLang.Mn => "mn",
                global::G.SchemaRetrieveLang.Mr => "mr",
                global::G.SchemaRetrieveLang.Ms => "ms",
                global::G.SchemaRetrieveLang.My => "my",
                global::G.SchemaRetrieveLang.Nb => "nb",
                global::G.SchemaRetrieveLang.Ne => "ne",
                global::G.SchemaRetrieveLang.Nl => "nl",
                global::G.SchemaRetrieveLang.Nn => "nn",
                global::G.SchemaRetrieveLang.Os => "os",
                global::G.SchemaRetrieveLang.Pa => "pa",
                global::G.SchemaRetrieveLang.Pl => "pl",
                global::G.SchemaRetrieveLang.Pt => "pt",
                global::G.SchemaRetrieveLang.PtBr => "pt-br",
                global::G.SchemaRetrieveLang.Ro => "ro",
                global::G.SchemaRetrieveLang.Ru => "ru",
                global::G.SchemaRetrieveLang.Sk => "sk",
                global::G.SchemaRetrieveLang.Sl => "sl",
                global::G.SchemaRetrieveLang.Sq => "sq",
                global::G.SchemaRetrieveLang.Sr => "sr",
                global::G.SchemaRetrieveLang.SrLatn => "sr-latn",
                global::G.SchemaRetrieveLang.Sv => "sv",
                global::G.SchemaRetrieveLang.Sw => "sw",
                global::G.SchemaRetrieveLang.Ta => "ta",
                global::G.SchemaRetrieveLang.Te => "te",
                global::G.SchemaRetrieveLang.Tg => "tg",
                global::G.SchemaRetrieveLang.Th => "th",
                global::G.SchemaRetrieveLang.Tk => "tk",
                global::G.SchemaRetrieveLang.Tr => "tr",
                global::G.SchemaRetrieveLang.Tt => "tt",
                global::G.SchemaRetrieveLang.Udm => "udm",
                global::G.SchemaRetrieveLang.Ug => "ug",
                global::G.SchemaRetrieveLang.Uk => "uk",
                global::G.SchemaRetrieveLang.Ur => "ur",
                global::G.SchemaRetrieveLang.Uz => "uz",
                global::G.SchemaRetrieveLang.Vi => "vi",
                global::G.SchemaRetrieveLang.ZhHans => "zh-hans",
                global::G.SchemaRetrieveLang.ZhHant => "zh-hant",
                _ => throw new global::System.NotImplementedException("Enum value not implemented."),
            };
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
                                path: "/api/schema/",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("format", format?.ToValueString())
                                .AddOptionalParameter("lang", lang?.ToValueString())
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

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/vnd.oai.openapi");
                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareSchemaRetrieveAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    format: format,
                    lang: lang);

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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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

                try
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessSchemaRetrieveAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
        /// OpenApi3 schema for this API. Format can be selected via content negotiation.<br/>
        /// - YAML: application/vnd.oai.openapi<br/>
        /// - JSON: application/vnd.oai.openapi+json
        /// </summary>
        /// <param name="format"></param>
        /// <param name="lang"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<long> SchemaRetrieveAsBytesWriteToAsync(

            global::System.Buffers.IBufferWriter<byte> destination,
            global::G.SchemaRetrieveFormat? format = default,
            global::G.SchemaRetrieveLang? lang = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            destination = destination ?? throw new global::System.ArgumentNullException(nameof(destination));

            using var __stream = await SchemaRetrieveAsBytesAsStreamAsync(
                format: format,
                lang: lang,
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
        /// OpenApi3 schema for this API. Format can be selected via content negotiation.<br/>
        /// - YAML: application/vnd.oai.openapi<br/>
        /// - JSON: application/vnd.oai.openapi+json
        /// </summary>
        /// <param name="format"></param>
        /// <param name="lang"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::G.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::G.AutoSDKHttpResponse<byte[]>> SchemaRetrieveAsBytesAsResponseAsync(
            global::G.SchemaRetrieveFormat? format = default,
            global::G.SchemaRetrieveLang? lang = default,
            global::G.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareSchemaRetrieveAsBytesArguments(
                httpClient: HttpClient,
                format: ref format,
                lang: ref lang);


            var __authorizations = global::G.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_SchemaRetrieveAsBytesSecurityRequirements,
                operationName: "SchemaRetrieveAsBytesAsync");

            var formatValue = format switch
            {
                global::G.SchemaRetrieveFormat.Json => "json",
                global::G.SchemaRetrieveFormat.Yaml => "yaml",
                _ => throw new global::System.NotImplementedException("Enum value not implemented."),
            };
            var langValue = lang switch
            {
                global::G.SchemaRetrieveLang.Af => "af",
                global::G.SchemaRetrieveLang.Ar => "ar",
                global::G.SchemaRetrieveLang.ArDz => "ar-dz",
                global::G.SchemaRetrieveLang.Ast => "ast",
                global::G.SchemaRetrieveLang.Az => "az",
                global::G.SchemaRetrieveLang.Be => "be",
                global::G.SchemaRetrieveLang.Bg => "bg",
                global::G.SchemaRetrieveLang.Bn => "bn",
                global::G.SchemaRetrieveLang.Br => "br",
                global::G.SchemaRetrieveLang.Bs => "bs",
                global::G.SchemaRetrieveLang.Ca => "ca",
                global::G.SchemaRetrieveLang.Ckb => "ckb",
                global::G.SchemaRetrieveLang.Cs => "cs",
                global::G.SchemaRetrieveLang.Cy => "cy",
                global::G.SchemaRetrieveLang.Da => "da",
                global::G.SchemaRetrieveLang.De => "de",
                global::G.SchemaRetrieveLang.Dsb => "dsb",
                global::G.SchemaRetrieveLang.El => "el",
                global::G.SchemaRetrieveLang.En => "en",
                global::G.SchemaRetrieveLang.EnAu => "en-au",
                global::G.SchemaRetrieveLang.EnGb => "en-gb",
                global::G.SchemaRetrieveLang.Eo => "eo",
                global::G.SchemaRetrieveLang.Es => "es",
                global::G.SchemaRetrieveLang.EsAr => "es-ar",
                global::G.SchemaRetrieveLang.EsCo => "es-co",
                global::G.SchemaRetrieveLang.EsMx => "es-mx",
                global::G.SchemaRetrieveLang.EsNi => "es-ni",
                global::G.SchemaRetrieveLang.EsVe => "es-ve",
                global::G.SchemaRetrieveLang.Et => "et",
                global::G.SchemaRetrieveLang.Eu => "eu",
                global::G.SchemaRetrieveLang.Fa => "fa",
                global::G.SchemaRetrieveLang.Fi => "fi",
                global::G.SchemaRetrieveLang.Fr => "fr",
                global::G.SchemaRetrieveLang.Fy => "fy",
                global::G.SchemaRetrieveLang.Ga => "ga",
                global::G.SchemaRetrieveLang.Gd => "gd",
                global::G.SchemaRetrieveLang.Gl => "gl",
                global::G.SchemaRetrieveLang.He => "he",
                global::G.SchemaRetrieveLang.Hi => "hi",
                global::G.SchemaRetrieveLang.Hr => "hr",
                global::G.SchemaRetrieveLang.Hsb => "hsb",
                global::G.SchemaRetrieveLang.Hu => "hu",
                global::G.SchemaRetrieveLang.Hy => "hy",
                global::G.SchemaRetrieveLang.Ia => "ia",
                global::G.SchemaRetrieveLang.Id => "id",
                global::G.SchemaRetrieveLang.Ig => "ig",
                global::G.SchemaRetrieveLang.Io => "io",
                global::G.SchemaRetrieveLang.Is => "is",
                global::G.SchemaRetrieveLang.It => "it",
                global::G.SchemaRetrieveLang.Ja => "ja",
                global::G.SchemaRetrieveLang.Ka => "ka",
                global::G.SchemaRetrieveLang.Kab => "kab",
                global::G.SchemaRetrieveLang.Kk => "kk",
                global::G.SchemaRetrieveLang.Km => "km",
                global::G.SchemaRetrieveLang.Kn => "kn",
                global::G.SchemaRetrieveLang.Ko => "ko",
                global::G.SchemaRetrieveLang.Ky => "ky",
                global::G.SchemaRetrieveLang.Lb => "lb",
                global::G.SchemaRetrieveLang.Lt => "lt",
                global::G.SchemaRetrieveLang.Lv => "lv",
                global::G.SchemaRetrieveLang.Mk => "mk",
                global::G.SchemaRetrieveLang.Ml => "ml",
                global::G.SchemaRetrieveLang.Mn => "mn",
                global::G.SchemaRetrieveLang.Mr => "mr",
                global::G.SchemaRetrieveLang.Ms => "ms",
                global::G.SchemaRetrieveLang.My => "my",
                global::G.SchemaRetrieveLang.Nb => "nb",
                global::G.SchemaRetrieveLang.Ne => "ne",
                global::G.SchemaRetrieveLang.Nl => "nl",
                global::G.SchemaRetrieveLang.Nn => "nn",
                global::G.SchemaRetrieveLang.Os => "os",
                global::G.SchemaRetrieveLang.Pa => "pa",
                global::G.SchemaRetrieveLang.Pl => "pl",
                global::G.SchemaRetrieveLang.Pt => "pt",
                global::G.SchemaRetrieveLang.PtBr => "pt-br",
                global::G.SchemaRetrieveLang.Ro => "ro",
                global::G.SchemaRetrieveLang.Ru => "ru",
                global::G.SchemaRetrieveLang.Sk => "sk",
                global::G.SchemaRetrieveLang.Sl => "sl",
                global::G.SchemaRetrieveLang.Sq => "sq",
                global::G.SchemaRetrieveLang.Sr => "sr",
                global::G.SchemaRetrieveLang.SrLatn => "sr-latn",
                global::G.SchemaRetrieveLang.Sv => "sv",
                global::G.SchemaRetrieveLang.Sw => "sw",
                global::G.SchemaRetrieveLang.Ta => "ta",
                global::G.SchemaRetrieveLang.Te => "te",
                global::G.SchemaRetrieveLang.Tg => "tg",
                global::G.SchemaRetrieveLang.Th => "th",
                global::G.SchemaRetrieveLang.Tk => "tk",
                global::G.SchemaRetrieveLang.Tr => "tr",
                global::G.SchemaRetrieveLang.Tt => "tt",
                global::G.SchemaRetrieveLang.Udm => "udm",
                global::G.SchemaRetrieveLang.Ug => "ug",
                global::G.SchemaRetrieveLang.Uk => "uk",
                global::G.SchemaRetrieveLang.Ur => "ur",
                global::G.SchemaRetrieveLang.Uz => "uz",
                global::G.SchemaRetrieveLang.Vi => "vi",
                global::G.SchemaRetrieveLang.ZhHans => "zh-hans",
                global::G.SchemaRetrieveLang.ZhHant => "zh-hant",
                _ => throw new global::System.NotImplementedException("Enum value not implemented."),
            };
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
                                path: "/api/schema/",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("format", format?.ToValueString())
                                .AddOptionalParameter("lang", lang?.ToValueString())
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

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "application/vnd.oai.openapi");
                global::G.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareSchemaRetrieveAsBytesRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    format: format,
                    lang: lang);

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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                ProcessSchemaRetrieveAsBytesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::G.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::G.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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
                                operationId: "SchemaRetrieveAsBytes",
                                methodName: "SchemaRetrieveAsBytesAsync",
                                pathTemplate: "\"/api/schema/\"",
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

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessSchemaRetrieveAsBytesResponseContent(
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
    }
}