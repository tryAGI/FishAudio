
#nullable enable

namespace FishAudio
{
    public partial class AgentsClient
    {


        private static readonly global::FishAudio.EndPointSecurityRequirement s_AgentsPublishSecurityRequirement0 =
            new global::FishAudio.EndPointSecurityRequirement
            {
                Authorizations = new global::FishAudio.EndPointAuthorizationRequirement[]
                {                    new global::FishAudio.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::FishAudio.EndPointSecurityRequirement[] s_AgentsPublishSecurityRequirements =
            new global::FishAudio.EndPointSecurityRequirement[]
            {                s_AgentsPublishSecurityRequirement0,
            };
        partial void PrepareAgentsPublishArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string agentId,
            global::FishAudio.AgentsPublishRequest request);
        partial void PrepareAgentsPublishRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string agentId,
            global::FishAudio.AgentsPublishRequest request);
        partial void ProcessAgentsPublishResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessAgentsPublishResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Publish Agent<br/>
        /// Freeze the current draft into an immutable version and make it the live<br/>
        /// configuration for new sessions. Each new version gets the next<br/>
        /// version_number. If the draft already matches the live version, no version<br/>
        /// is created and the live version comes back with `created: false`. A publish<br/>
        /// that creates a version is recorded, see List Deployments.<br/>
        /// The response describes what was published:<br/>
        /// - `version_number` and `config_hash` identify the version.<br/>
        /// - `config` is the configuration exactly as published. Check your<br/>
        ///   read-back against it, not against the request you sent.<br/>
        /// - `created` tells whether this call made a new version.<br/>
        /// Publishing copies the draft as it is stored. It does not change any field.<br/>
        /// Writes do normalize some values, see Update Draft Config.<br/>
        /// The body is optional:<br/>
        /// - `expected_config_hash` publishes only while the draft still has that<br/>
        ///   config_hash. Take it from Get Draft Config or Update Draft Config. On a<br/>
        ///   mismatch the call returns 409 with `reason: "draft_changed"` and the<br/>
        ///   draft's current `config_hash`. Nothing is written.<br/>
        /// - `config` applies draft changes first, in the same shape as Update Draft<br/>
        ///   Config. The changes and the publish are one atomic step. If either fails,<br/>
        ///   the draft stays as it was.<br/>
        /// - With both, `expected_config_hash` is checked against the draft before<br/>
        ///   `config` is applied.<br/>
        /// - `version_title` and `version_description` label a new version.<br/>
        /// An agent with `voice.additional_voices` publishes only when its speech<br/>
        /// model, speech recognition model and each language's voice handle every<br/>
        /// one of its languages (see Update Draft Config). Otherwise the call returns 422 with<br/>
        /// `reason: "incompatible_languages"` and `problems`, one entry per language<br/>
        /// and what blocks it, so a language blocked by two of them has two entries:<br/>
        /// `field` (`voice.speaking_language` or `voice.additional_voices`),<br/>
        /// `language`, `blocked_by` (`engine`, `asr_model` or `voice`), `blocker`<br/>
        /// (the engine, the `asr.model` the agent runs as Get Draft Config reads it,<br/>
        /// or the voice name in the way) and a readable `message`. Nothing is<br/>
        /// published and the draft, including changes sent in `config`, stays as it<br/>
        /// was.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` is not published when live3 cannot run its draft: 422 with<br/>
        /// `reason: "live3_setup_unsupported"` when the language is not one live3<br/>
        /// speaks, one of live3's own voices meets a language other than English,<br/>
        /// or the voice is no Voice Library voice or clone of the workspace.<br/>
        /// `mismatches` lists each one as `{reason, detail, message}`. Nothing is<br/>
        /// written.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/publish \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "version_title": "Tighter greeting"<br/>
        ///   }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AgentsPublishResponse> AgentsPublishAsync(
            string agentId,

            global::FishAudio.AgentsPublishRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await AgentsPublishAsResponseAsync(
                agentId: agentId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Publish Agent<br/>
        /// Freeze the current draft into an immutable version and make it the live<br/>
        /// configuration for new sessions. Each new version gets the next<br/>
        /// version_number. If the draft already matches the live version, no version<br/>
        /// is created and the live version comes back with `created: false`. A publish<br/>
        /// that creates a version is recorded, see List Deployments.<br/>
        /// The response describes what was published:<br/>
        /// - `version_number` and `config_hash` identify the version.<br/>
        /// - `config` is the configuration exactly as published. Check your<br/>
        ///   read-back against it, not against the request you sent.<br/>
        /// - `created` tells whether this call made a new version.<br/>
        /// Publishing copies the draft as it is stored. It does not change any field.<br/>
        /// Writes do normalize some values, see Update Draft Config.<br/>
        /// The body is optional:<br/>
        /// - `expected_config_hash` publishes only while the draft still has that<br/>
        ///   config_hash. Take it from Get Draft Config or Update Draft Config. On a<br/>
        ///   mismatch the call returns 409 with `reason: "draft_changed"` and the<br/>
        ///   draft's current `config_hash`. Nothing is written.<br/>
        /// - `config` applies draft changes first, in the same shape as Update Draft<br/>
        ///   Config. The changes and the publish are one atomic step. If either fails,<br/>
        ///   the draft stays as it was.<br/>
        /// - With both, `expected_config_hash` is checked against the draft before<br/>
        ///   `config` is applied.<br/>
        /// - `version_title` and `version_description` label a new version.<br/>
        /// An agent with `voice.additional_voices` publishes only when its speech<br/>
        /// model, speech recognition model and each language's voice handle every<br/>
        /// one of its languages (see Update Draft Config). Otherwise the call returns 422 with<br/>
        /// `reason: "incompatible_languages"` and `problems`, one entry per language<br/>
        /// and what blocks it, so a language blocked by two of them has two entries:<br/>
        /// `field` (`voice.speaking_language` or `voice.additional_voices`),<br/>
        /// `language`, `blocked_by` (`engine`, `asr_model` or `voice`), `blocker`<br/>
        /// (the engine, the `asr.model` the agent runs as Get Draft Config reads it,<br/>
        /// or the voice name in the way) and a readable `message`. Nothing is<br/>
        /// published and the draft, including changes sent in `config`, stays as it<br/>
        /// was.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` is not published when live3 cannot run its draft: 422 with<br/>
        /// `reason: "live3_setup_unsupported"` when the language is not one live3<br/>
        /// speaks, one of live3's own voices meets a language other than English,<br/>
        /// or the voice is no Voice Library voice or clone of the workspace.<br/>
        /// `mismatches` lists each one as `{reason, detail, message}`. Nothing is<br/>
        /// written.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/publish \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "version_title": "Tighter greeting"<br/>
        ///   }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsPublishResponse>> AgentsPublishAsResponseAsync(
            string agentId,

            global::FishAudio.AgentsPublishRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareAgentsPublishArguments(
                httpClient: HttpClient,
                agentId: ref agentId,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_AgentsPublishSecurityRequirements,
                operationName: "AgentsPublishAsync");

            using var __timeoutCancellationTokenSource = global::FishAudio.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::FishAudio.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::FishAudio.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::FishAudio.PathBuilder(
                                path: $"/v1/agent/agents/{agentId}/publish",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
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
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareAgentsPublishRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    agentId: agentId,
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
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsPublish",
                                methodName: "AgentsPublishAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/publish\"",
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
                completionOption: global::FishAudio.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsPublish",
                                methodName: "AgentsPublishAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/publish\"",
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
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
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
                            await global::FishAudio.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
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
                        global::FishAudio.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsPublish",
                                methodName: "AgentsPublishAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/publish\"",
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
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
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
                ProcessAgentsPublishResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsPublish",
                                methodName: "AgentsPublishAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/publish\"",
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
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsPublish",
                                methodName: "AgentsPublishAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/publish\"",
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
                            // No permission -- see authorization schemes
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.AgentsPublishResponse2? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.AgentsPublishResponse2.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.AgentsPublishResponse2.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsPublishResponse2>.Create(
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
                            // Request forbidden -- authorization will not help
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.AgentsPublishResponse3? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.AgentsPublishResponse3.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.AgentsPublishResponse3.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsPublishResponse3>.Create(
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
                            // Nothing matches the given URI
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                global::FishAudio.AgentsPublishResponse4? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::FishAudio.AgentsPublishResponse4.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::FishAudio.AgentsPublishResponse4.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsPublishResponse4>.Create(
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
                            // Request conflict
                            if ((int)__response.StatusCode == 409)
                            {
                                string? __content_409 = null;
                                global::System.Exception? __exception_409 = null;
                                global::FishAudio.AgentsPublishResponse5? __value_409 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.AgentsPublishResponse5.FromJson(__content_409, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.AgentsPublishResponse5.FromJson(__content_409, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_409 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsPublishResponse5>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_409 is { Length: > 0 } ? __content_409 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_409,
                                    responseBody: __content_409,
                                    responseObject: __value_409,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::FishAudio.AnyOf<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::FishAudio.AnyOf<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::FishAudio.AnyOf<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AnyOf<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>?>.Create(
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
                                ProcessAgentsPublishResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::FishAudio.AgentsPublishResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsPublishResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::FishAudio.ApiException.Create(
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

                                    var __value = await global::FishAudio.AgentsPublishResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsPublishResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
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

                                    throw global::FishAudio.ApiException.Create(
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
        /// Publish Agent<br/>
        /// Freeze the current draft into an immutable version and make it the live<br/>
        /// configuration for new sessions. Each new version gets the next<br/>
        /// version_number. If the draft already matches the live version, no version<br/>
        /// is created and the live version comes back with `created: false`. A publish<br/>
        /// that creates a version is recorded, see List Deployments.<br/>
        /// The response describes what was published:<br/>
        /// - `version_number` and `config_hash` identify the version.<br/>
        /// - `config` is the configuration exactly as published. Check your<br/>
        ///   read-back against it, not against the request you sent.<br/>
        /// - `created` tells whether this call made a new version.<br/>
        /// Publishing copies the draft as it is stored. It does not change any field.<br/>
        /// Writes do normalize some values, see Update Draft Config.<br/>
        /// The body is optional:<br/>
        /// - `expected_config_hash` publishes only while the draft still has that<br/>
        ///   config_hash. Take it from Get Draft Config or Update Draft Config. On a<br/>
        ///   mismatch the call returns 409 with `reason: "draft_changed"` and the<br/>
        ///   draft's current `config_hash`. Nothing is written.<br/>
        /// - `config` applies draft changes first, in the same shape as Update Draft<br/>
        ///   Config. The changes and the publish are one atomic step. If either fails,<br/>
        ///   the draft stays as it was.<br/>
        /// - With both, `expected_config_hash` is checked against the draft before<br/>
        ///   `config` is applied.<br/>
        /// - `version_title` and `version_description` label a new version.<br/>
        /// An agent with `voice.additional_voices` publishes only when its speech<br/>
        /// model, speech recognition model and each language's voice handle every<br/>
        /// one of its languages (see Update Draft Config). Otherwise the call returns 422 with<br/>
        /// `reason: "incompatible_languages"` and `problems`, one entry per language<br/>
        /// and what blocks it, so a language blocked by two of them has two entries:<br/>
        /// `field` (`voice.speaking_language` or `voice.additional_voices`),<br/>
        /// `language`, `blocked_by` (`engine`, `asr_model` or `voice`), `blocker`<br/>
        /// (the engine, the `asr.model` the agent runs as Get Draft Config reads it,<br/>
        /// or the voice name in the way) and a readable `message`. Nothing is<br/>
        /// published and the draft, including changes sent in `config`, stays as it<br/>
        /// was.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` is not published when live3 cannot run its draft: 422 with<br/>
        /// `reason: "live3_setup_unsupported"` when the language is not one live3<br/>
        /// speaks, one of live3's own voices meets a language other than English,<br/>
        /// or the voice is no Voice Library voice or clone of the workspace.<br/>
        /// `mismatches` lists each one as `{reason, detail, message}`. Nothing is<br/>
        /// written.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="versionTitle">
        /// Optional label shown in the version history.
        /// </param>
        /// <param name="versionDescription">
        /// Optional longer note for audit and rollback context.
        /// </param>
        /// <param name="expectedConfigHash">
        /// Publish only while the draft has this config_hash. Otherwise 409 with reason `draft_changed` and nothing is written.
        /// </param>
        /// <param name="config">
        /// Draft changes to apply before publishing, same shape as Update Draft Config. The write and the publish succeed or fail together.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AgentsPublishResponse> AgentsPublishAsync(
            string agentId,
            string? versionTitle = default,
            string? versionDescription = default,
            string? expectedConfigHash = default,
            global::FishAudio.PublicAgentConfigPatchPayload? config = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::FishAudio.AgentsPublishRequest
            {
                VersionTitle = versionTitle,
                VersionDescription = versionDescription,
                ExpectedConfigHash = expectedConfigHash,
                Config = config,
            };

            return await AgentsPublishAsync(
                agentId: agentId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}