
#nullable enable

namespace FishAudio
{
    public partial class AgentsClient
    {


        private static readonly global::FishAudio.EndPointSecurityRequirement s_EditAgentAgentsByAgentIdConfigSecurityRequirement0 =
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
        private static readonly global::FishAudio.EndPointSecurityRequirement[] s_EditAgentAgentsByAgentIdConfigSecurityRequirements =
            new global::FishAudio.EndPointSecurityRequirement[]
            {                s_EditAgentAgentsByAgentIdConfigSecurityRequirement0,
            };
        partial void PrepareEditAgentAgentsByAgentIdConfigArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string agentId,
            global::FishAudio.PublicAgentConfigPatchPayload request);
        partial void PrepareEditAgentAgentsByAgentIdConfigRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string agentId,
            global::FishAudio.PublicAgentConfigPatchPayload request);
        partial void ProcessEditAgentAgentsByAgentIdConfigResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessEditAgentAgentsByAgentIdConfigResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Update Draft Config<br/>
        /// Patch the draft configuration section by section; omitted sections keep<br/>
        /// their value. Changes only affect live sessions after the next publish.<br/>
        /// `prompt.system_prompt` is limited to 64000 tokens, 32000 when `llm.model`<br/>
        /// is `google/gemma-4-26b-a4b-it` (422 beyond); keeping it under 2000 tokens<br/>
        /// is recommended for latency and cost.<br/>
        /// `voice.voice_id` accepts any public voice model id.<br/>
        /// `voice.speaking_language` accepts any of the 52 supported ISO 639-1 codes<br/>
        /// (the same set the console offers, see the Voice &amp; language docs); anything else is 422. `voice.expressive` (default `true`) enables richer<br/>
        /// expressive delivery (emotion steering, laughter and sounds, pauses); off<br/>
        /// keeps the standard delivery. The `asr` section configures speech<br/>
        /// recognition. `asr.model` picks the model when `voice.engine` is `fish_tts`:<br/>
        /// `fish_audio:transcribe-stream-2` or `fish_audio:transcribe-stream-1` (Fish<br/>
        /// realtime recognition, which also decides end of turn and whether the caller<br/>
        /// is interrupting), or `deepgram:nova-3`. Under `live3`, speech recognition<br/>
        /// is managed automatically by the platform. Its former id<br/>
        /// `fish_audio:transcribe-1-pro-realtime` is still accepted and reads back as<br/>
        /// `fish_audio:transcribe-stream-1`.<br/>
        /// `asr.multilingual` (default `false`) lets recognition follow callers who<br/>
        /// switch language mid-call, off tells the recognizer to expect<br/>
        /// `voice.speaking_language` (models other than `deepgram:nova-3` may still<br/>
        /// transcribe clear speech in another language). `asr.strict_language`<br/>
        /// (default `false`) enforces `voice.speaking_language` whatever<br/>
        /// `asr.multilingual` says: speech recognized as another language reaches the<br/>
        /// agent as `[unintelligible speech]`. Language is detected per utterance, so<br/>
        /// a short or heavily accented phrase in the speaking language can<br/>
        /// occasionally be detected as another language and replaced too. Only<br/>
        /// enable it when you explicitly need to stop the agent from understanding<br/>
        /// other languages.<br/>
        /// `asr.keyterms` is a recognition<br/>
        /// vocabulary of up to 50 plain terms (brand names, product terms, personal<br/>
        /// names), each at most 100 characters with no commas or semicolons. `[]`<br/>
        /// clears it and 20-50 focused terms work best.<br/>
        /// `voice.background_sound` sets a looping ambience the worker mixes under<br/>
        /// the agent's voice: `preset` is `off` (default) or one of `office`,<br/>
        /// `call_center`, `restaurant`, `cafe`, `city_street`, `phone_line`, `phone_line_digital`,<br/>
        /// `custom`. `volume` (0-1, default 0.15) is the<br/>
        /// ambience's gain relative to the voice. `custom_asset_id` names a clip<br/>
        /// uploaded through `POST /v1/agent/background-sounds`; required with<br/>
        /// `preset: "custom"`, refused otherwise (422). Replaces the whole object;<br/>
        /// an explicit null resets it to off. `tool_ids` and<br/>
        /// `knowledge_source_ids` replace their attachment lists wholesale and every<br/>
        /// id must resolve, else 422. `llm.custom` points the agent at your own<br/>
        /// OpenAI-compatible endpoint; mutually exclusive with `llm.model`, cleared<br/>
        /// with an explicit null. `llm.fallback` sets what the agent tries after its<br/>
        /// model fails: `platform` (default), `manual` (`models` in order, 1 to 3)<br/>
        /// or `off`. In `manual`, each model and `primary` (the agent's own model)<br/>
        /// take optional `ttft_timeout_ms` (500-30000, default 5000 ms, i.e. 5<br/>
        /// seconds, when not set) and `total_timeout_ms` (1000-120000, at least<br/>
        /// `ttft_timeout_ms` when both are set, no limit when not set), and the<br/>
        /// first model can set<br/>
        /// `parallel.kick_in_ms` (300-10000, default 1500) to run alongside the<br/>
        /// agent's own model.<br/>
        /// The response is the draft as stored, which can differ from the request:<br/>
        /// - Every field comes back. Omitted fields keep their value or default.<br/>
        /// - `asr.keyterms` and `voice.pronunciation_dictionary_ids` are trimmed<br/>
        ///   and de-duplicated in order. `tool_ids` is de-duplicated in order.<br/>
        /// - A tool that was archived drops out of `tool_ids` at the next tools<br/>
        ///   write.<br/>
        /// - `conversation.interruption_ignore_phrases` collapses inner spaces and<br/>
        ///   drops case-insensitive duplicates.<br/>
        /// - `conversation.timezone`, transfer phone numbers and transfer text<br/>
        ///   fields are trimmed.<br/>
        /// - `conversation.eagerness` and `conversation.response_wait_ms` move<br/>
        ///   together. The wait wins when both are sent, and the tier is derived<br/>
        ///   from it.<br/>
        /// - `conversation.response_max_wait_ms: 0` reads back as `null`<br/>
        ///   (automatic).<br/>
        /// - `conversation.backchannel` keeps the fields you omit.<br/>
        ///   `strength: null` goes back to the speech engine's own setting.<br/>
        /// - `conversation.reengage` keeps the fields you omit, and<br/>
        ///   `conversation.reengage.schedule` reads back as<br/>
        ///   `conversation.reengage.steps`.<br/>
        /// - `conversation` also returns `reengage_enabled`, copied from<br/>
        ///   `reengage.enabled`. It is deprecated.<br/>
        /// - `knowledge_base.enabled` becomes `true` when you attach sources and<br/>
        ///   omit it.<br/>
        /// - `llm.custom.base_url` drops a trailing `/` and `/chat/completions`.<br/>
        ///   `llm.custom.model` is trimmed. Setting `llm.custom` resets `llm.model`<br/>
        ///   to the platform default.<br/>
        /// - Secrets read back as `has_secret`, and `llm.custom.api_key` as `null`.<br/>
        /// - `voice.voice_id` reads back as the name while the agent speaks one of<br/>
        ///   the `live3` voices. Switching `voice.engine` to `fish_tts` returns it<br/>
        ///   to the agent's Voice Library voice, and switching back to `live3`<br/>
        ///   restores the name. A new agent, and one still on the default voice<br/>
        ///   when it switches to `live3`, starts on `clara`.<br/>
        /// - `voice.live3_voice` is deprecated and mirrors that name capitalized<br/>
        ///   (`Clara`), `null` when `voice.voice_id` is a Voice Library voice.<br/>
        /// - `voice` also returns `keyterms`, `multilingual_asr` and `asr_model`<br/>
        ///   copied from `asr`. They are deprecated.<br/>
        /// - `config_hash` and `updated_at` are set by the server.<br/>
        /// Compare against this response, or against `config_hash`, rather than the<br/>
        /// request body. Publishing never rewrites these values.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/config \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "prompt": {<br/>
        ///       "system_prompt": "You are the receptionist for Fish Dental."<br/>
        ///     },<br/>
        ///     "webhooks": {<br/>
        ///       "post_call": [<br/>
        ///         {<br/>
        ///           "url": "https://example.com/hooks/fish",<br/>
        ///           "secret": "&lt;signing-secret&gt;"<br/>
        ///         }<br/>
        ///       ]<br/>
        ///     }<br/>
        ///   }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.PatchAgentAgentsConfigResponse> EditAgentAgentsByAgentIdConfigAsync(
            string agentId,

            global::FishAudio.PublicAgentConfigPatchPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await EditAgentAgentsByAgentIdConfigAsResponseAsync(
                agentId: agentId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Update Draft Config<br/>
        /// Patch the draft configuration section by section; omitted sections keep<br/>
        /// their value. Changes only affect live sessions after the next publish.<br/>
        /// `prompt.system_prompt` is limited to 64000 tokens, 32000 when `llm.model`<br/>
        /// is `google/gemma-4-26b-a4b-it` (422 beyond); keeping it under 2000 tokens<br/>
        /// is recommended for latency and cost.<br/>
        /// `voice.voice_id` accepts any public voice model id.<br/>
        /// `voice.speaking_language` accepts any of the 52 supported ISO 639-1 codes<br/>
        /// (the same set the console offers, see the Voice &amp; language docs); anything else is 422. `voice.expressive` (default `true`) enables richer<br/>
        /// expressive delivery (emotion steering, laughter and sounds, pauses); off<br/>
        /// keeps the standard delivery. The `asr` section configures speech<br/>
        /// recognition. `asr.model` picks the model when `voice.engine` is `fish_tts`:<br/>
        /// `fish_audio:transcribe-stream-2` or `fish_audio:transcribe-stream-1` (Fish<br/>
        /// realtime recognition, which also decides end of turn and whether the caller<br/>
        /// is interrupting), or `deepgram:nova-3`. Under `live3`, speech recognition<br/>
        /// is managed automatically by the platform. Its former id<br/>
        /// `fish_audio:transcribe-1-pro-realtime` is still accepted and reads back as<br/>
        /// `fish_audio:transcribe-stream-1`.<br/>
        /// `asr.multilingual` (default `false`) lets recognition follow callers who<br/>
        /// switch language mid-call, off tells the recognizer to expect<br/>
        /// `voice.speaking_language` (models other than `deepgram:nova-3` may still<br/>
        /// transcribe clear speech in another language). `asr.strict_language`<br/>
        /// (default `false`) enforces `voice.speaking_language` whatever<br/>
        /// `asr.multilingual` says: speech recognized as another language reaches the<br/>
        /// agent as `[unintelligible speech]`. Language is detected per utterance, so<br/>
        /// a short or heavily accented phrase in the speaking language can<br/>
        /// occasionally be detected as another language and replaced too. Only<br/>
        /// enable it when you explicitly need to stop the agent from understanding<br/>
        /// other languages.<br/>
        /// `asr.keyterms` is a recognition<br/>
        /// vocabulary of up to 50 plain terms (brand names, product terms, personal<br/>
        /// names), each at most 100 characters with no commas or semicolons. `[]`<br/>
        /// clears it and 20-50 focused terms work best.<br/>
        /// `voice.background_sound` sets a looping ambience the worker mixes under<br/>
        /// the agent's voice: `preset` is `off` (default) or one of `office`,<br/>
        /// `call_center`, `restaurant`, `cafe`, `city_street`, `phone_line`, `phone_line_digital`,<br/>
        /// `custom`. `volume` (0-1, default 0.15) is the<br/>
        /// ambience's gain relative to the voice. `custom_asset_id` names a clip<br/>
        /// uploaded through `POST /v1/agent/background-sounds`; required with<br/>
        /// `preset: "custom"`, refused otherwise (422). Replaces the whole object;<br/>
        /// an explicit null resets it to off. `tool_ids` and<br/>
        /// `knowledge_source_ids` replace their attachment lists wholesale and every<br/>
        /// id must resolve, else 422. `llm.custom` points the agent at your own<br/>
        /// OpenAI-compatible endpoint; mutually exclusive with `llm.model`, cleared<br/>
        /// with an explicit null. `llm.fallback` sets what the agent tries after its<br/>
        /// model fails: `platform` (default), `manual` (`models` in order, 1 to 3)<br/>
        /// or `off`. In `manual`, each model and `primary` (the agent's own model)<br/>
        /// take optional `ttft_timeout_ms` (500-30000, default 5000 ms, i.e. 5<br/>
        /// seconds, when not set) and `total_timeout_ms` (1000-120000, at least<br/>
        /// `ttft_timeout_ms` when both are set, no limit when not set), and the<br/>
        /// first model can set<br/>
        /// `parallel.kick_in_ms` (300-10000, default 1500) to run alongside the<br/>
        /// agent's own model.<br/>
        /// The response is the draft as stored, which can differ from the request:<br/>
        /// - Every field comes back. Omitted fields keep their value or default.<br/>
        /// - `asr.keyterms` and `voice.pronunciation_dictionary_ids` are trimmed<br/>
        ///   and de-duplicated in order. `tool_ids` is de-duplicated in order.<br/>
        /// - A tool that was archived drops out of `tool_ids` at the next tools<br/>
        ///   write.<br/>
        /// - `conversation.interruption_ignore_phrases` collapses inner spaces and<br/>
        ///   drops case-insensitive duplicates.<br/>
        /// - `conversation.timezone`, transfer phone numbers and transfer text<br/>
        ///   fields are trimmed.<br/>
        /// - `conversation.eagerness` and `conversation.response_wait_ms` move<br/>
        ///   together. The wait wins when both are sent, and the tier is derived<br/>
        ///   from it.<br/>
        /// - `conversation.response_max_wait_ms: 0` reads back as `null`<br/>
        ///   (automatic).<br/>
        /// - `conversation.backchannel` keeps the fields you omit.<br/>
        ///   `strength: null` goes back to the speech engine's own setting.<br/>
        /// - `conversation.reengage` keeps the fields you omit, and<br/>
        ///   `conversation.reengage.schedule` reads back as<br/>
        ///   `conversation.reengage.steps`.<br/>
        /// - `conversation` also returns `reengage_enabled`, copied from<br/>
        ///   `reengage.enabled`. It is deprecated.<br/>
        /// - `knowledge_base.enabled` becomes `true` when you attach sources and<br/>
        ///   omit it.<br/>
        /// - `llm.custom.base_url` drops a trailing `/` and `/chat/completions`.<br/>
        ///   `llm.custom.model` is trimmed. Setting `llm.custom` resets `llm.model`<br/>
        ///   to the platform default.<br/>
        /// - Secrets read back as `has_secret`, and `llm.custom.api_key` as `null`.<br/>
        /// - `voice.voice_id` reads back as the name while the agent speaks one of<br/>
        ///   the `live3` voices. Switching `voice.engine` to `fish_tts` returns it<br/>
        ///   to the agent's Voice Library voice, and switching back to `live3`<br/>
        ///   restores the name. A new agent, and one still on the default voice<br/>
        ///   when it switches to `live3`, starts on `clara`.<br/>
        /// - `voice.live3_voice` is deprecated and mirrors that name capitalized<br/>
        ///   (`Clara`), `null` when `voice.voice_id` is a Voice Library voice.<br/>
        /// - `voice` also returns `keyterms`, `multilingual_asr` and `asr_model`<br/>
        ///   copied from `asr`. They are deprecated.<br/>
        /// - `config_hash` and `updated_at` are set by the server.<br/>
        /// Compare against this response, or against `config_hash`, rather than the<br/>
        /// request body. Publishing never rewrites these values.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/config \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "prompt": {<br/>
        ///       "system_prompt": "You are the receptionist for Fish Dental."<br/>
        ///     },<br/>
        ///     "webhooks": {<br/>
        ///       "post_call": [<br/>
        ///         {<br/>
        ///           "url": "https://example.com/hooks/fish",<br/>
        ///           "secret": "&lt;signing-secret&gt;"<br/>
        ///         }<br/>
        ///       ]<br/>
        ///     }<br/>
        ///   }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.PatchAgentAgentsConfigResponse>> EditAgentAgentsByAgentIdConfigAsResponseAsync(
            string agentId,

            global::FishAudio.PublicAgentConfigPatchPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareEditAgentAgentsByAgentIdConfigArguments(
                httpClient: HttpClient,
                agentId: ref agentId,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_EditAgentAgentsByAgentIdConfigSecurityRequirements,
                operationName: "EditAgentAgentsByAgentIdConfigAsync");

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
                                path: $"/v1/agent/agents/{agentId}/config",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: new global::System.Net.Http.HttpMethod("PATCH"),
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
                PrepareEditAgentAgentsByAgentIdConfigRequest(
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
                                operationId: "editAgentAgentsByAgentIdConfig",
                                methodName: "EditAgentAgentsByAgentIdConfigAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/config\"",
                                httpMethod: "PATCH",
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
                completionOption: global::System.Net.Http.HttpCompletionOption.ResponseContentRead,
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
                                operationId: "editAgentAgentsByAgentIdConfig",
                                methodName: "EditAgentAgentsByAgentIdConfigAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/config\"",
                                httpMethod: "PATCH",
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
                                operationId: "editAgentAgentsByAgentIdConfig",
                                methodName: "EditAgentAgentsByAgentIdConfigAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/config\"",
                                httpMethod: "PATCH",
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
                ProcessEditAgentAgentsByAgentIdConfigResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "editAgentAgentsByAgentIdConfig",
                                methodName: "EditAgentAgentsByAgentIdConfigAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/config\"",
                                httpMethod: "PATCH",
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
                                operationId: "editAgentAgentsByAgentIdConfig",
                                methodName: "EditAgentAgentsByAgentIdConfigAsync",
                                pathTemplate: "$\"/v1/agent/agents/{agentId}/config\"",
                                httpMethod: "PATCH",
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
                                global::FishAudio.PatchAgentAgentsConfigResponse2? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse2.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse2.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.PatchAgentAgentsConfigResponse2>.Create(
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
                                global::FishAudio.PatchAgentAgentsConfigResponse3? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse3.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse3.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.PatchAgentAgentsConfigResponse3>.Create(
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
                                global::FishAudio.PatchAgentAgentsConfigResponse4? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse4.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse4.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.PatchAgentAgentsConfigResponse4>.Create(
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
                                global::FishAudio.PatchAgentAgentsConfigResponse5? __value_409 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse5.FromJson(__content_409, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse5.FromJson(__content_409, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_409 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.PatchAgentAgentsConfigResponse5>.Create(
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
                                global::FishAudio.PatchAgentAgentsConfigResponse6? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse6.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse6.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.PatchAgentAgentsConfigResponse6>.Create(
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
                            // The server cannot process the request due to a high load
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.PatchAgentAgentsConfigResponse7? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse7.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.PatchAgentAgentsConfigResponse7.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.PatchAgentAgentsConfigResponse7>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_503 is { Length: > 0 } ? __content_503 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_503,
                                    responseBody: __content_503,
                                    responseObject: __value_503,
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
                                ProcessEditAgentAgentsByAgentIdConfigResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::FishAudio.PatchAgentAgentsConfigResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.PatchAgentAgentsConfigResponse>(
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

                                    var __value = await global::FishAudio.PatchAgentAgentsConfigResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.PatchAgentAgentsConfigResponse>(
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
        /// Update Draft Config<br/>
        /// Patch the draft configuration section by section; omitted sections keep<br/>
        /// their value. Changes only affect live sessions after the next publish.<br/>
        /// `prompt.system_prompt` is limited to 64000 tokens, 32000 when `llm.model`<br/>
        /// is `google/gemma-4-26b-a4b-it` (422 beyond); keeping it under 2000 tokens<br/>
        /// is recommended for latency and cost.<br/>
        /// `voice.voice_id` accepts any public voice model id.<br/>
        /// `voice.speaking_language` accepts any of the 52 supported ISO 639-1 codes<br/>
        /// (the same set the console offers, see the Voice &amp; language docs); anything else is 422. `voice.expressive` (default `true`) enables richer<br/>
        /// expressive delivery (emotion steering, laughter and sounds, pauses); off<br/>
        /// keeps the standard delivery. The `asr` section configures speech<br/>
        /// recognition. `asr.model` picks the model when `voice.engine` is `fish_tts`:<br/>
        /// `fish_audio:transcribe-stream-2` or `fish_audio:transcribe-stream-1` (Fish<br/>
        /// realtime recognition, which also decides end of turn and whether the caller<br/>
        /// is interrupting), or `deepgram:nova-3`. Under `live3`, speech recognition<br/>
        /// is managed automatically by the platform. Its former id<br/>
        /// `fish_audio:transcribe-1-pro-realtime` is still accepted and reads back as<br/>
        /// `fish_audio:transcribe-stream-1`.<br/>
        /// `asr.multilingual` (default `false`) lets recognition follow callers who<br/>
        /// switch language mid-call, off tells the recognizer to expect<br/>
        /// `voice.speaking_language` (models other than `deepgram:nova-3` may still<br/>
        /// transcribe clear speech in another language). `asr.strict_language`<br/>
        /// (default `false`) enforces `voice.speaking_language` whatever<br/>
        /// `asr.multilingual` says: speech recognized as another language reaches the<br/>
        /// agent as `[unintelligible speech]`. Language is detected per utterance, so<br/>
        /// a short or heavily accented phrase in the speaking language can<br/>
        /// occasionally be detected as another language and replaced too. Only<br/>
        /// enable it when you explicitly need to stop the agent from understanding<br/>
        /// other languages.<br/>
        /// `asr.keyterms` is a recognition<br/>
        /// vocabulary of up to 50 plain terms (brand names, product terms, personal<br/>
        /// names), each at most 100 characters with no commas or semicolons. `[]`<br/>
        /// clears it and 20-50 focused terms work best.<br/>
        /// `voice.background_sound` sets a looping ambience the worker mixes under<br/>
        /// the agent's voice: `preset` is `off` (default) or one of `office`,<br/>
        /// `call_center`, `restaurant`, `cafe`, `city_street`, `phone_line`, `phone_line_digital`,<br/>
        /// `custom`. `volume` (0-1, default 0.15) is the<br/>
        /// ambience's gain relative to the voice. `custom_asset_id` names a clip<br/>
        /// uploaded through `POST /v1/agent/background-sounds`; required with<br/>
        /// `preset: "custom"`, refused otherwise (422). Replaces the whole object;<br/>
        /// an explicit null resets it to off. `tool_ids` and<br/>
        /// `knowledge_source_ids` replace their attachment lists wholesale and every<br/>
        /// id must resolve, else 422. `llm.custom` points the agent at your own<br/>
        /// OpenAI-compatible endpoint; mutually exclusive with `llm.model`, cleared<br/>
        /// with an explicit null. `llm.fallback` sets what the agent tries after its<br/>
        /// model fails: `platform` (default), `manual` (`models` in order, 1 to 3)<br/>
        /// or `off`. In `manual`, each model and `primary` (the agent's own model)<br/>
        /// take optional `ttft_timeout_ms` (500-30000, default 5000 ms, i.e. 5<br/>
        /// seconds, when not set) and `total_timeout_ms` (1000-120000, at least<br/>
        /// `ttft_timeout_ms` when both are set, no limit when not set), and the<br/>
        /// first model can set<br/>
        /// `parallel.kick_in_ms` (300-10000, default 1500) to run alongside the<br/>
        /// agent's own model.<br/>
        /// The response is the draft as stored, which can differ from the request:<br/>
        /// - Every field comes back. Omitted fields keep their value or default.<br/>
        /// - `asr.keyterms` and `voice.pronunciation_dictionary_ids` are trimmed<br/>
        ///   and de-duplicated in order. `tool_ids` is de-duplicated in order.<br/>
        /// - A tool that was archived drops out of `tool_ids` at the next tools<br/>
        ///   write.<br/>
        /// - `conversation.interruption_ignore_phrases` collapses inner spaces and<br/>
        ///   drops case-insensitive duplicates.<br/>
        /// - `conversation.timezone`, transfer phone numbers and transfer text<br/>
        ///   fields are trimmed.<br/>
        /// - `conversation.eagerness` and `conversation.response_wait_ms` move<br/>
        ///   together. The wait wins when both are sent, and the tier is derived<br/>
        ///   from it.<br/>
        /// - `conversation.response_max_wait_ms: 0` reads back as `null`<br/>
        ///   (automatic).<br/>
        /// - `conversation.backchannel` keeps the fields you omit.<br/>
        ///   `strength: null` goes back to the speech engine's own setting.<br/>
        /// - `conversation.reengage` keeps the fields you omit, and<br/>
        ///   `conversation.reengage.schedule` reads back as<br/>
        ///   `conversation.reengage.steps`.<br/>
        /// - `conversation` also returns `reengage_enabled`, copied from<br/>
        ///   `reengage.enabled`. It is deprecated.<br/>
        /// - `knowledge_base.enabled` becomes `true` when you attach sources and<br/>
        ///   omit it.<br/>
        /// - `llm.custom.base_url` drops a trailing `/` and `/chat/completions`.<br/>
        ///   `llm.custom.model` is trimmed. Setting `llm.custom` resets `llm.model`<br/>
        ///   to the platform default.<br/>
        /// - Secrets read back as `has_secret`, and `llm.custom.api_key` as `null`.<br/>
        /// - `voice.voice_id` reads back as the name while the agent speaks one of<br/>
        ///   the `live3` voices. Switching `voice.engine` to `fish_tts` returns it<br/>
        ///   to the agent's Voice Library voice, and switching back to `live3`<br/>
        ///   restores the name. A new agent, and one still on the default voice<br/>
        ///   when it switches to `live3`, starts on `clara`.<br/>
        /// - `voice.live3_voice` is deprecated and mirrors that name capitalized<br/>
        ///   (`Clara`), `null` when `voice.voice_id` is a Voice Library voice.<br/>
        /// - `voice` also returns `keyterms`, `multilingual_asr` and `asr_model`<br/>
        ///   copied from `asr`. They are deprecated.<br/>
        /// - `config_hash` and `updated_at` are set by the server.<br/>
        /// Compare against this response, or against `config_hash`, rather than the<br/>
        /// request body. Publishing never rewrites these values.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="prompt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voice">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="asr">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="conversation">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="tools">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="webhooks">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="knowledgeBase">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="analysis">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="guardrails">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="context">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llm">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="variables">
        /// Default values for the {{placeholders}} in the configured text, used when the session supplies none (the map replaces as a whole), and on_missing for a placeholder with neither: keep leaves it as written (default), empty renders it as empty text, reject refuses the session.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::FishAudio.PatchAgentAgentsConfigResponse> EditAgentAgentsByAgentIdConfigAsync(
            string agentId,
            global::FishAudio.PublicAgentPromptPatch? prompt = default,
            global::FishAudio.PublicAgentVoicePatch? voice = default,
            global::FishAudio.PublicAgentAsrPatch? asr = default,
            global::FishAudio.PublicAgentConversationPatch? conversation = default,
            global::FishAudio.PublicAgentToolsPatch? tools = default,
            global::FishAudio.PublicAgentWebhooksPatch? webhooks = default,
            global::FishAudio.PublicAgentKnowledgeBasePatch? knowledgeBase = default,
            global::FishAudio.PublicAgentAnalysisPatch? analysis = default,
            global::FishAudio.PublicAgentGuardrailsPatch? guardrails = default,
            global::FishAudio.PublicAgentContextPatch? context = default,
            global::FishAudio.PublicAgentLLMPatch? llm = default,
            global::FishAudio.PublicAgentVariablesPatch? variables = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::FishAudio.PublicAgentConfigPatchPayload
            {
                Prompt = prompt,
                Voice = voice,
                Asr = asr,
                Conversation = conversation,
                Tools = tools,
                Webhooks = webhooks,
                KnowledgeBase = knowledgeBase,
                Analysis = analysis,
                Guardrails = guardrails,
                Context = context,
                Llm = llm,
                Variables = variables,
            };

            return await EditAgentAgentsByAgentIdConfigAsync(
                agentId: agentId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}