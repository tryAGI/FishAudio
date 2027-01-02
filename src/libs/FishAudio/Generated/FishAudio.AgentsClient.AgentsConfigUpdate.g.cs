
#nullable enable

namespace FishAudio
{
    public partial class AgentsClient
    {


        private static readonly global::FishAudio.EndPointSecurityRequirement s_AgentsConfigUpdateSecurityRequirement0 =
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
        private static readonly global::FishAudio.EndPointSecurityRequirement[] s_AgentsConfigUpdateSecurityRequirements =
            new global::FishAudio.EndPointSecurityRequirement[]
            {                s_AgentsConfigUpdateSecurityRequirement0,
            };
        partial void PrepareAgentsConfigUpdateArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string agentId,
            global::FishAudio.PublicAgentConfigPatchPayload request);
        partial void PrepareAgentsConfigUpdateRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string agentId,
            global::FishAudio.PublicAgentConfigPatchPayload request);
        partial void ProcessAgentsConfigUpdateResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessAgentsConfigUpdateResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Update Draft Config<br/>
        /// Patch the draft configuration section by section; omitted sections keep<br/>
        /// their value. Changes only affect live sessions after the next publish.<br/>
        /// `prompt.system_prompt` is limited to 64000 tokens, fewer on a model that<br/>
        /// lists a smaller `max_system_prompt_tokens` (see List LLM Models), and<br/>
        /// 32000 when the agent runs `realtime-1-mini` in realtime mode (422<br/>
        /// beyond). Keeping it under 2000 tokens is recommended for latency and<br/>
        /// cost.<br/>
        /// `voice.voice_id` accepts any public voice model id.<br/>
        /// `voice.speaking_language` accepts any of the 52 supported ISO 639-1 codes<br/>
        /// (the same set the console offers, see the Voice &amp; language docs); anything else is 422.<br/>
        /// `voice.additional_voices` lists the languages, from the same codes,<br/>
        /// the agent may switch to mid-call when the caller speaks or asks for one,<br/>
        /// each with the voice it speaks that language in:<br/>
        /// `{"language": "es", "voice_id": "&lt;voice-model-id&gt;"}`, both required. The<br/>
        /// agent starts in `voice.speaking_language` with `voice.voice_id`, and the<br/>
        /// voice switches with the language. `voice_id` takes what `voice.voice_id`<br/>
        /// takes; a `live3` voice name is refused while `voice.engine` is<br/>
        /// `fish_tts`. `[]` (the default) clears the list. A session created with<br/>
        /// `overrides.voice.speaking_language` and no<br/>
        /// `overrides.voice.additional_voices` speaks only that language and does<br/>
        /// not switch to these; `overrides.voice.additional_voices` replaces them<br/>
        /// for one session.<br/>
        /// While it is not empty `asr.multilingual` stays `true`, and publishing<br/>
        /// checks every language against the speech model (`live3` speaks en, ja,<br/>
        /// zh, ko, es, fr, de and pt), the speech recognition model under<br/>
        /// `fish_tts` (`deepgram:nova-3` recognizes en, es, fr, de, hi, ru, pt, ja,<br/>
        /// it and nl alongside other languages; the Fish realtime models the eight<br/>
        /// `live3` languages) and each language's voice (the `live3` voices speak<br/>
        /// English only, so on `live3` only the English entry can use one).<br/>
        /// `voice.expressive` (default `true`) enables richer<br/>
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
        /// (default `false`) enforces the agent's languages whatever<br/>
        /// `asr.multilingual` says: `voice.speaking_language`, and with<br/>
        /// `voice.additional_voices` also every additional language, all<br/>
        /// recognized as usual; a session enforces the languages of the config it<br/>
        /// runs: with `overrides.voice.speaking_language` alone that language, with<br/>
        /// `overrides.voice.additional_voices` too, those languages. Speech<br/>
        /// recognized as<br/>
        /// any other language reaches the agent as `[unintelligible speech]`.<br/>
        /// Language is detected per utterance, so a short or heavily accented phrase<br/>
        /// in one of the agent's languages can occasionally be detected as another<br/>
        /// language and replaced too. Only<br/>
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
        /// id must resolve, else 422. The `knowledge_sources` list a config read<br/>
        /// returns under `knowledge_base` is read-only (422 if sent): drop it before<br/>
        /// sending a read `knowledge_base` back. `llm.custom` points the agent at<br/>
        /// your own OpenAI-compatible endpoint; mutually exclusive with `llm.model`, cleared<br/>
        /// with an explicit null. Its `response_timeout_ms` (1000-60000, default<br/>
        /// 10000 ms, i.e. 10 seconds, when not set) is how long each request waits<br/>
        /// for the endpoint to start its response; omitted, the stored value is kept.<br/>
        /// Its `send_session_context` (default false) adds a `session` object with the<br/>
        /// session's channel, phone numbers, timezone, language, dynamic variables and<br/>
        /// metadata to each request; omitted, the stored value is kept while<br/>
        /// `base_url` stays the same, and a new `base_url` starts at false. An endpoint<br/>
        /// in `llm.fallback.models` has its own `send_session_context`.<br/>
        /// `llm.fallback` sets what the agent tries after its<br/>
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
        ///   and de-duplicated in order.<br/>
        /// - `voice.additional_voices` keeps the first entry of each language and<br/>
        ///   drops the entry in `voice.speaking_language`, also when a later write<br/>
        ///   makes one of them the speaking language, voice included. A `live3`<br/>
        ///   voice name in it reads back lowercase. `tool_ids` is de-duplicated in order.<br/>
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
        ///     "voice": {<br/>
        ///       "voice_id": "&lt;voice-model-id&gt;",<br/>
        ///       "speaking_language": "en",<br/>
        ///       "additional_voices": [<br/>
        ///         { "language": "es", "voice_id": "&lt;spanish-voice-model-id&gt;" }<br/>
        ///       ]<br/>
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
        public async global::System.Threading.Tasks.Task<global::FishAudio.AgentsConfigUpdateResponse> AgentsConfigUpdateAsync(
            string agentId,

            global::FishAudio.PublicAgentConfigPatchPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await AgentsConfigUpdateAsResponseAsync(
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
        /// `prompt.system_prompt` is limited to 64000 tokens, fewer on a model that<br/>
        /// lists a smaller `max_system_prompt_tokens` (see List LLM Models), and<br/>
        /// 32000 when the agent runs `realtime-1-mini` in realtime mode (422<br/>
        /// beyond). Keeping it under 2000 tokens is recommended for latency and<br/>
        /// cost.<br/>
        /// `voice.voice_id` accepts any public voice model id.<br/>
        /// `voice.speaking_language` accepts any of the 52 supported ISO 639-1 codes<br/>
        /// (the same set the console offers, see the Voice &amp; language docs); anything else is 422.<br/>
        /// `voice.additional_voices` lists the languages, from the same codes,<br/>
        /// the agent may switch to mid-call when the caller speaks or asks for one,<br/>
        /// each with the voice it speaks that language in:<br/>
        /// `{"language": "es", "voice_id": "&lt;voice-model-id&gt;"}`, both required. The<br/>
        /// agent starts in `voice.speaking_language` with `voice.voice_id`, and the<br/>
        /// voice switches with the language. `voice_id` takes what `voice.voice_id`<br/>
        /// takes; a `live3` voice name is refused while `voice.engine` is<br/>
        /// `fish_tts`. `[]` (the default) clears the list. A session created with<br/>
        /// `overrides.voice.speaking_language` and no<br/>
        /// `overrides.voice.additional_voices` speaks only that language and does<br/>
        /// not switch to these; `overrides.voice.additional_voices` replaces them<br/>
        /// for one session.<br/>
        /// While it is not empty `asr.multilingual` stays `true`, and publishing<br/>
        /// checks every language against the speech model (`live3` speaks en, ja,<br/>
        /// zh, ko, es, fr, de and pt), the speech recognition model under<br/>
        /// `fish_tts` (`deepgram:nova-3` recognizes en, es, fr, de, hi, ru, pt, ja,<br/>
        /// it and nl alongside other languages; the Fish realtime models the eight<br/>
        /// `live3` languages) and each language's voice (the `live3` voices speak<br/>
        /// English only, so on `live3` only the English entry can use one).<br/>
        /// `voice.expressive` (default `true`) enables richer<br/>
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
        /// (default `false`) enforces the agent's languages whatever<br/>
        /// `asr.multilingual` says: `voice.speaking_language`, and with<br/>
        /// `voice.additional_voices` also every additional language, all<br/>
        /// recognized as usual; a session enforces the languages of the config it<br/>
        /// runs: with `overrides.voice.speaking_language` alone that language, with<br/>
        /// `overrides.voice.additional_voices` too, those languages. Speech<br/>
        /// recognized as<br/>
        /// any other language reaches the agent as `[unintelligible speech]`.<br/>
        /// Language is detected per utterance, so a short or heavily accented phrase<br/>
        /// in one of the agent's languages can occasionally be detected as another<br/>
        /// language and replaced too. Only<br/>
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
        /// id must resolve, else 422. The `knowledge_sources` list a config read<br/>
        /// returns under `knowledge_base` is read-only (422 if sent): drop it before<br/>
        /// sending a read `knowledge_base` back. `llm.custom` points the agent at<br/>
        /// your own OpenAI-compatible endpoint; mutually exclusive with `llm.model`, cleared<br/>
        /// with an explicit null. Its `response_timeout_ms` (1000-60000, default<br/>
        /// 10000 ms, i.e. 10 seconds, when not set) is how long each request waits<br/>
        /// for the endpoint to start its response; omitted, the stored value is kept.<br/>
        /// Its `send_session_context` (default false) adds a `session` object with the<br/>
        /// session's channel, phone numbers, timezone, language, dynamic variables and<br/>
        /// metadata to each request; omitted, the stored value is kept while<br/>
        /// `base_url` stays the same, and a new `base_url` starts at false. An endpoint<br/>
        /// in `llm.fallback.models` has its own `send_session_context`.<br/>
        /// `llm.fallback` sets what the agent tries after its<br/>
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
        ///   and de-duplicated in order.<br/>
        /// - `voice.additional_voices` keeps the first entry of each language and<br/>
        ///   drops the entry in `voice.speaking_language`, also when a later write<br/>
        ///   makes one of them the speaking language, voice included. A `live3`<br/>
        ///   voice name in it reads back lowercase. `tool_ids` is de-duplicated in order.<br/>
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
        ///     "voice": {<br/>
        ///       "voice_id": "&lt;voice-model-id&gt;",<br/>
        ///       "speaking_language": "en",<br/>
        ///       "additional_voices": [<br/>
        ///         { "language": "es", "voice_id": "&lt;spanish-voice-model-id&gt;" }<br/>
        ///       ]<br/>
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
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsConfigUpdateResponse>> AgentsConfigUpdateAsResponseAsync(
            string agentId,

            global::FishAudio.PublicAgentConfigPatchPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareAgentsConfigUpdateArguments(
                httpClient: HttpClient,
                agentId: ref agentId,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_AgentsConfigUpdateSecurityRequirements,
                operationName: "AgentsConfigUpdateAsync");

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
                PrepareAgentsConfigUpdateRequest(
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
                                operationId: "AgentsConfigUpdate",
                                methodName: "AgentsConfigUpdateAsync",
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
                                operationId: "AgentsConfigUpdate",
                                methodName: "AgentsConfigUpdateAsync",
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
                                operationId: "AgentsConfigUpdate",
                                methodName: "AgentsConfigUpdateAsync",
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
                ProcessAgentsConfigUpdateResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsConfigUpdate",
                                methodName: "AgentsConfigUpdateAsync",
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
                                operationId: "AgentsConfigUpdate",
                                methodName: "AgentsConfigUpdateAsync",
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
                                global::FishAudio.AgentsConfigUpdateResponse2? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse2.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse2.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsConfigUpdateResponse2>.Create(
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
                                global::FishAudio.AgentsConfigUpdateResponse3? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse3.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse3.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsConfigUpdateResponse3>.Create(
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
                                global::FishAudio.AgentsConfigUpdateResponse4? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse4.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = __content_404 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse4.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsConfigUpdateResponse4>.Create(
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
                                global::FishAudio.AgentsConfigUpdateResponse5? __value_409 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse5.FromJson(__content_409, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse5.FromJson(__content_409, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_409 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsConfigUpdateResponse5>.Create(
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
                                global::FishAudio.AgentsConfigUpdateResponse6? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse6.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::FishAudio.AgentsConfigUpdateResponse6.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsConfigUpdateResponse6>.Create(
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
                                ProcessAgentsConfigUpdateResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::FishAudio.AgentsConfigUpdateResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsConfigUpdateResponse>(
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

                                    var __value = await global::FishAudio.AgentsConfigUpdateResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsConfigUpdateResponse>(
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
        /// `prompt.system_prompt` is limited to 64000 tokens, fewer on a model that<br/>
        /// lists a smaller `max_system_prompt_tokens` (see List LLM Models), and<br/>
        /// 32000 when the agent runs `realtime-1-mini` in realtime mode (422<br/>
        /// beyond). Keeping it under 2000 tokens is recommended for latency and<br/>
        /// cost.<br/>
        /// `voice.voice_id` accepts any public voice model id.<br/>
        /// `voice.speaking_language` accepts any of the 52 supported ISO 639-1 codes<br/>
        /// (the same set the console offers, see the Voice &amp; language docs); anything else is 422.<br/>
        /// `voice.additional_voices` lists the languages, from the same codes,<br/>
        /// the agent may switch to mid-call when the caller speaks or asks for one,<br/>
        /// each with the voice it speaks that language in:<br/>
        /// `{"language": "es", "voice_id": "&lt;voice-model-id&gt;"}`, both required. The<br/>
        /// agent starts in `voice.speaking_language` with `voice.voice_id`, and the<br/>
        /// voice switches with the language. `voice_id` takes what `voice.voice_id`<br/>
        /// takes; a `live3` voice name is refused while `voice.engine` is<br/>
        /// `fish_tts`. `[]` (the default) clears the list. A session created with<br/>
        /// `overrides.voice.speaking_language` and no<br/>
        /// `overrides.voice.additional_voices` speaks only that language and does<br/>
        /// not switch to these; `overrides.voice.additional_voices` replaces them<br/>
        /// for one session.<br/>
        /// While it is not empty `asr.multilingual` stays `true`, and publishing<br/>
        /// checks every language against the speech model (`live3` speaks en, ja,<br/>
        /// zh, ko, es, fr, de and pt), the speech recognition model under<br/>
        /// `fish_tts` (`deepgram:nova-3` recognizes en, es, fr, de, hi, ru, pt, ja,<br/>
        /// it and nl alongside other languages; the Fish realtime models the eight<br/>
        /// `live3` languages) and each language's voice (the `live3` voices speak<br/>
        /// English only, so on `live3` only the English entry can use one).<br/>
        /// `voice.expressive` (default `true`) enables richer<br/>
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
        /// (default `false`) enforces the agent's languages whatever<br/>
        /// `asr.multilingual` says: `voice.speaking_language`, and with<br/>
        /// `voice.additional_voices` also every additional language, all<br/>
        /// recognized as usual; a session enforces the languages of the config it<br/>
        /// runs: with `overrides.voice.speaking_language` alone that language, with<br/>
        /// `overrides.voice.additional_voices` too, those languages. Speech<br/>
        /// recognized as<br/>
        /// any other language reaches the agent as `[unintelligible speech]`.<br/>
        /// Language is detected per utterance, so a short or heavily accented phrase<br/>
        /// in one of the agent's languages can occasionally be detected as another<br/>
        /// language and replaced too. Only<br/>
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
        /// id must resolve, else 422. The `knowledge_sources` list a config read<br/>
        /// returns under `knowledge_base` is read-only (422 if sent): drop it before<br/>
        /// sending a read `knowledge_base` back. `llm.custom` points the agent at<br/>
        /// your own OpenAI-compatible endpoint; mutually exclusive with `llm.model`, cleared<br/>
        /// with an explicit null. Its `response_timeout_ms` (1000-60000, default<br/>
        /// 10000 ms, i.e. 10 seconds, when not set) is how long each request waits<br/>
        /// for the endpoint to start its response; omitted, the stored value is kept.<br/>
        /// Its `send_session_context` (default false) adds a `session` object with the<br/>
        /// session's channel, phone numbers, timezone, language, dynamic variables and<br/>
        /// metadata to each request; omitted, the stored value is kept while<br/>
        /// `base_url` stays the same, and a new `base_url` starts at false. An endpoint<br/>
        /// in `llm.fallback.models` has its own `send_session_context`.<br/>
        /// `llm.fallback` sets what the agent tries after its<br/>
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
        ///   and de-duplicated in order.<br/>
        /// - `voice.additional_voices` keeps the first entry of each language and<br/>
        ///   drops the entry in `voice.speaking_language`, also when a later write<br/>
        ///   makes one of them the speaking language, voice included. A `live3`<br/>
        ///   voice name in it reads back lowercase. `tool_ids` is de-duplicated in order.<br/>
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
        /// <param name="mode">
        /// What runs the agent's voice calls. pipeline, the default, chains the agent's speech recognition (asr), language model (llm) and speech model (voice.engine). realtime puts Fish Audio's realtime voice model, realtime-1-mini, on the call. One model listens, takes turns, writes the replies and speaks them in the agent's voice (voice.voice_id), with the agent's prompt and tools. Under realtime the agent keeps its llm, asr, voice.engine, voice.tts_model and turn-taking settings. They do not act on a realtime call and run the agent's text conversations, its tests and the calls the realtime model does not take. It runs sessions in every language. A call it cannot take runs as pipeline with the agent's text-to-speech model. Knowledge base documents are not used on realtime calls.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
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
        public async global::System.Threading.Tasks.Task<global::FishAudio.AgentsConfigUpdateResponse> AgentsConfigUpdateAsync(
            string agentId,
            global::FishAudio.PublicAgentConfigPatchPayloadMode? mode = default,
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
                Mode = mode,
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

            return await AgentsConfigUpdateAsync(
                agentId: agentId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}