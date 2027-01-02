
#nullable enable

namespace FishAudio
{
    public partial class AgentSessionsClient
    {


        private static readonly global::FishAudio.EndPointSecurityRequirement s_AgentsSessionsCreateSecurityRequirement0 =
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
        private static readonly global::FishAudio.EndPointSecurityRequirement[] s_AgentsSessionsCreateSecurityRequirements =
            new global::FishAudio.EndPointSecurityRequirement[]
            {                s_AgentsSessionsCreateSecurityRequirement0,
            };
        partial void PrepareAgentsSessionsCreateArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string? origin,
            global::FishAudio.AgentSessionCreatePayload request);
        partial void PrepareAgentsSessionsCreateRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string? origin,
            global::FishAudio.AgentSessionCreatePayload request);
        partial void ProcessAgentsSessionsCreateResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessAgentsSessionsCreateResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Create Agent Session<br/>
        /// Start a conversation session with an agent and receive a join token for the<br/>
        /// session transport (currently LiveKit WebRTC). Authenticate with an API key to<br/>
        /// start sessions with any agent in your team; without credentials only agents<br/>
        /// published as public are reachable, and when the agent restricts origins the<br/>
        /// request `Origin` must match its allowed origins.<br/>
        /// This call only issues the join token. The conversation starts when a client<br/>
        /// (the web SDK or the widget) joins with it, so create a session when a user<br/>
        /// starts a call, one per call. A session that no client joins before<br/>
        /// `expires_at` ends as `failed`.<br/>
        /// `overrides` is the agent config this session runs instead of the<br/>
        /// published one, in the shape of `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// with the same rules: each section sent is laid over the published config,<br/>
        /// and a field left out keeps the agent's value. A session can override<br/>
        /// `prompt`, `voice`, `asr`, `conversation`, `guardrails`, `context`, `llm`<br/>
        /// and `tools.system_tools`. `variables`, `analysis`, `webhooks`,<br/>
        /// `knowledge_base` and the other `tools` fields are a 422: code that runs<br/>
        /// after the call reads them from the published version. Sending only<br/>
        /// `prompt.first_message` speaks it as a fixed opener, only<br/>
        /// `prompt.first_message_prompt` generates the opener.<br/>
        /// `overrides.voice.additional_voices` replaces the agent's<br/>
        /// `voice.additional_voices` for this session, same shape: the session opens<br/>
        /// in its speaking language and may switch to each listed language, speaking<br/>
        /// it in its `voice_id`; `[]` keeps it in one language. A session that sets<br/>
        /// `overrides.voice.speaking_language` (or the deprecated `language`)<br/>
        /// without `overrides.voice.additional_voices` stays in that one language:<br/>
        /// the agent's additional languages are not offered. A session that<br/>
        /// overrides `voice` or `asr` and ends up with additional languages is<br/>
        /// checked as publishing checks the agent's: 422 with reason<br/>
        /// `incompatible_languages` and `problems` when its speech model, speech<br/>
        /// recognition model or a language's voice cannot handle one of them.<br/>
        /// With an API key every section is open. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` also needs the<br/>
        /// `agents:write` scope, else 403. Without credentials only<br/>
        /// `voice.voice_id` and `voice.speaking_language` can be overridden, each<br/>
        /// while the agent's `overrides_allowed` has `voice_id` or `language`, and<br/>
        /// `record_audio` and `llm_extra_body` are a 400.<br/>
        /// The flat fields from before (`system_prompt`, `first_message*`,<br/>
        /// `voice_id`, `language`) and the top-level `timezone`, `record_audio` and<br/>
        /// `context` are deprecated and still accepted. One of them sent with the<br/>
        /// section it belongs to is a 422.<br/>
        /// The session detail returns the overrides the session ran with.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the session with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is started.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.<br/>
        /// When the session has no voice it can speak the answer is 422 with<br/>
        /// `code: voice_unavailable`: the agent's voice was deleted from the Voice<br/>
        /// Library or taken down since it was saved (the voice of one of its<br/>
        /// `voice.additional_voices` too), or `overrides.voice.voice_id` or an<br/>
        /// entry of `overrides.voice.additional_voices` names a voice the agent's<br/>
        /// workspace cannot use. Select another voice.
        /// </summary>
        /// <param name="origin">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "agent_id": "&lt;agent-id&gt;"<br/>
        ///   }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AgentsSessionsCreateResponse> AgentsSessionsCreateAsync(

            global::FishAudio.AgentSessionCreatePayload request,
            string? origin = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await AgentsSessionsCreateAsResponseAsync(

                request: request,
                origin: origin,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Create Agent Session<br/>
        /// Start a conversation session with an agent and receive a join token for the<br/>
        /// session transport (currently LiveKit WebRTC). Authenticate with an API key to<br/>
        /// start sessions with any agent in your team; without credentials only agents<br/>
        /// published as public are reachable, and when the agent restricts origins the<br/>
        /// request `Origin` must match its allowed origins.<br/>
        /// This call only issues the join token. The conversation starts when a client<br/>
        /// (the web SDK or the widget) joins with it, so create a session when a user<br/>
        /// starts a call, one per call. A session that no client joins before<br/>
        /// `expires_at` ends as `failed`.<br/>
        /// `overrides` is the agent config this session runs instead of the<br/>
        /// published one, in the shape of `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// with the same rules: each section sent is laid over the published config,<br/>
        /// and a field left out keeps the agent's value. A session can override<br/>
        /// `prompt`, `voice`, `asr`, `conversation`, `guardrails`, `context`, `llm`<br/>
        /// and `tools.system_tools`. `variables`, `analysis`, `webhooks`,<br/>
        /// `knowledge_base` and the other `tools` fields are a 422: code that runs<br/>
        /// after the call reads them from the published version. Sending only<br/>
        /// `prompt.first_message` speaks it as a fixed opener, only<br/>
        /// `prompt.first_message_prompt` generates the opener.<br/>
        /// `overrides.voice.additional_voices` replaces the agent's<br/>
        /// `voice.additional_voices` for this session, same shape: the session opens<br/>
        /// in its speaking language and may switch to each listed language, speaking<br/>
        /// it in its `voice_id`; `[]` keeps it in one language. A session that sets<br/>
        /// `overrides.voice.speaking_language` (or the deprecated `language`)<br/>
        /// without `overrides.voice.additional_voices` stays in that one language:<br/>
        /// the agent's additional languages are not offered. A session that<br/>
        /// overrides `voice` or `asr` and ends up with additional languages is<br/>
        /// checked as publishing checks the agent's: 422 with reason<br/>
        /// `incompatible_languages` and `problems` when its speech model, speech<br/>
        /// recognition model or a language's voice cannot handle one of them.<br/>
        /// With an API key every section is open. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` also needs the<br/>
        /// `agents:write` scope, else 403. Without credentials only<br/>
        /// `voice.voice_id` and `voice.speaking_language` can be overridden, each<br/>
        /// while the agent's `overrides_allowed` has `voice_id` or `language`, and<br/>
        /// `record_audio` and `llm_extra_body` are a 400.<br/>
        /// The flat fields from before (`system_prompt`, `first_message*`,<br/>
        /// `voice_id`, `language`) and the top-level `timezone`, `record_audio` and<br/>
        /// `context` are deprecated and still accepted. One of them sent with the<br/>
        /// section it belongs to is a 422.<br/>
        /// The session detail returns the overrides the session ran with.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the session with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is started.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.<br/>
        /// When the session has no voice it can speak the answer is 422 with<br/>
        /// `code: voice_unavailable`: the agent's voice was deleted from the Voice<br/>
        /// Library or taken down since it was saved (the voice of one of its<br/>
        /// `voice.additional_voices` too), or `overrides.voice.voice_id` or an<br/>
        /// entry of `overrides.voice.additional_voices` names a voice the agent's<br/>
        /// workspace cannot use. Select another voice.
        /// </summary>
        /// <param name="origin">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "agent_id": "&lt;agent-id&gt;"<br/>
        ///   }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsSessionsCreateResponse>> AgentsSessionsCreateAsResponseAsync(

            global::FishAudio.AgentSessionCreatePayload request,
            string? origin = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareAgentsSessionsCreateArguments(
                httpClient: HttpClient,
                origin: ref origin,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_AgentsSessionsCreateSecurityRequirements,
                operationName: "AgentsSessionsCreateAsync");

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
                                path: "/v1/agent/sessions",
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

            if (origin != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("origin", origin.ToString());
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
                PrepareAgentsSessionsCreateRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    origin: origin,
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
                                operationId: "AgentsSessionsCreate",
                                methodName: "AgentsSessionsCreateAsync",
                                pathTemplate: "\"/v1/agent/sessions\"",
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
                                operationId: "AgentsSessionsCreate",
                                methodName: "AgentsSessionsCreateAsync",
                                pathTemplate: "\"/v1/agent/sessions\"",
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
                                operationId: "AgentsSessionsCreate",
                                methodName: "AgentsSessionsCreateAsync",
                                pathTemplate: "\"/v1/agent/sessions\"",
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
                ProcessAgentsSessionsCreateResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsSessionsCreate",
                                methodName: "AgentsSessionsCreateAsync",
                                pathTemplate: "\"/v1/agent/sessions\"",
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
                                operationId: "AgentsSessionsCreate",
                                methodName: "AgentsSessionsCreateAsync",
                                pathTemplate: "\"/v1/agent/sessions\"",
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
                            // Bad request syntax or unsupported method
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.AgentsSessionsCreateResponse2? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse2.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse2.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsSessionsCreateResponse2>.Create(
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
                            // No permission -- see authorization schemes
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.AgentsSessionsCreateResponse3? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse3.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse3.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsSessionsCreateResponse3>.Create(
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
                            // No payment -- see charging schemes
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.AgentsSessionsCreateResponse4? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse4.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse4.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsSessionsCreateResponse4>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_402 is { Length: > 0 } ? __content_402 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_402,
                                    responseBody: __content_402,
                                    responseObject: __value_402,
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
                                global::FishAudio.AgentsSessionsCreateResponse5? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse5.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse5.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsSessionsCreateResponse5>.Create(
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
                                global::FishAudio.AgentsSessionsCreateResponse6? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse6.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse6.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsSessionsCreateResponse6>.Create(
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
                                global::FishAudio.AgentsSessionsCreateResponse7? __value_409 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse7.FromJson(__content_409, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse7.FromJson(__content_409, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_409 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsSessionsCreateResponse7>.Create(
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
                            // The user has sent too many requests in a given amount of time ("rate limiting")
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.AgentsSessionsCreateResponse9? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse9.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse9.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsSessionsCreateResponse9>.Create(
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
                            // Invalid responses from another server/proxy
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.AgentsSessionsCreateResponse10? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse10.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.AgentsSessionsCreateResponse10.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsSessionsCreateResponse10>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_502 is { Length: > 0 } ? __content_502 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_502,
                                    responseBody: __content_502,
                                    responseObject: __value_502,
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
                                ProcessAgentsSessionsCreateResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::FishAudio.AgentsSessionsCreateResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsSessionsCreateResponse>(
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

                                    var __value = await global::FishAudio.AgentsSessionsCreateResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsSessionsCreateResponse>(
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
        /// Create Agent Session<br/>
        /// Start a conversation session with an agent and receive a join token for the<br/>
        /// session transport (currently LiveKit WebRTC). Authenticate with an API key to<br/>
        /// start sessions with any agent in your team; without credentials only agents<br/>
        /// published as public are reachable, and when the agent restricts origins the<br/>
        /// request `Origin` must match its allowed origins.<br/>
        /// This call only issues the join token. The conversation starts when a client<br/>
        /// (the web SDK or the widget) joins with it, so create a session when a user<br/>
        /// starts a call, one per call. A session that no client joins before<br/>
        /// `expires_at` ends as `failed`.<br/>
        /// `overrides` is the agent config this session runs instead of the<br/>
        /// published one, in the shape of `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// with the same rules: each section sent is laid over the published config,<br/>
        /// and a field left out keeps the agent's value. A session can override<br/>
        /// `prompt`, `voice`, `asr`, `conversation`, `guardrails`, `context`, `llm`<br/>
        /// and `tools.system_tools`. `variables`, `analysis`, `webhooks`,<br/>
        /// `knowledge_base` and the other `tools` fields are a 422: code that runs<br/>
        /// after the call reads them from the published version. Sending only<br/>
        /// `prompt.first_message` speaks it as a fixed opener, only<br/>
        /// `prompt.first_message_prompt` generates the opener.<br/>
        /// `overrides.voice.additional_voices` replaces the agent's<br/>
        /// `voice.additional_voices` for this session, same shape: the session opens<br/>
        /// in its speaking language and may switch to each listed language, speaking<br/>
        /// it in its `voice_id`; `[]` keeps it in one language. A session that sets<br/>
        /// `overrides.voice.speaking_language` (or the deprecated `language`)<br/>
        /// without `overrides.voice.additional_voices` stays in that one language:<br/>
        /// the agent's additional languages are not offered. A session that<br/>
        /// overrides `voice` or `asr` and ends up with additional languages is<br/>
        /// checked as publishing checks the agent's: 422 with reason<br/>
        /// `incompatible_languages` and `problems` when its speech model, speech<br/>
        /// recognition model or a language's voice cannot handle one of them.<br/>
        /// With an API key every section is open. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` also needs the<br/>
        /// `agents:write` scope, else 403. Without credentials only<br/>
        /// `voice.voice_id` and `voice.speaking_language` can be overridden, each<br/>
        /// while the agent's `overrides_allowed` has `voice_id` or `language`, and<br/>
        /// `record_audio` and `llm_extra_body` are a 400.<br/>
        /// The flat fields from before (`system_prompt`, `first_message*`,<br/>
        /// `voice_id`, `language`) and the top-level `timezone`, `record_audio` and<br/>
        /// `context` are deprecated and still accepted. One of them sent with the<br/>
        /// section it belongs to is a 422.<br/>
        /// The session detail returns the overrides the session ran with.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the session with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is started.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.<br/>
        /// When the session has no voice it can speak the answer is 422 with<br/>
        /// `code: voice_unavailable`: the agent's voice was deleted from the Voice<br/>
        /// Library or taken down since it was saved (the voice of one of its<br/>
        /// `voice.additional_voices` too), or `overrides.voice.voice_id` or an<br/>
        /// entry of `overrides.voice.additional_voices` names a voice the agent's<br/>
        /// workspace cannot use. Select another voice.
        /// </summary>
        /// <param name="origin">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="clientTimezone">
        /// The end user's device timezone as an IANA name (like `Asia/Tokyo`), used as a fallback hint: it applies only when neither `timezone` nor the agent's configured timezone is set, and invalid values are ignored rather than rejected. The Web SDK fills it automatically from the browser for public agents. When your backend creates the session, forward the value from your client.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="overrides">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="dynamicVariables">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endUserId">
        /// Your identifier for the end user, stored verbatim. Returned on session reads and webhooks, and filterable with `GET /v1/agent/sessions?end_user_id=`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="metadata">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llmExtraBody">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="toolEvents">
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AgentsSessionsCreateResponse> AgentsSessionsCreateAsync(
            string agentId,
            string? origin = default,
            string? name = default,
            string? clientTimezone = default,
            global::FishAudio.AgentSessionOverridesPayload? overrides = default,
            object? dynamicVariables = default,
            string? endUserId = default,
            object? metadata = default,
            object? llmExtraBody = default,
            bool? toolEvents = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::FishAudio.AgentSessionCreatePayload
            {
                AgentId = agentId,
                Name = name,
                ClientTimezone = clientTimezone,
                Overrides = overrides,
                DynamicVariables = dynamicVariables,
                EndUserId = endUserId,
                Metadata = metadata,
                LlmExtraBody = llmExtraBody,
                ToolEvents = toolEvents,
            };

            return await AgentsSessionsCreateAsync(
                origin: origin,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}