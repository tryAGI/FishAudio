#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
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
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsConfigUpdateResponse> AgentsConfigUpdateAsync(
            string agentId,

            global::FishAudio.PublicAgentConfigPatchPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsConfigUpdateResponse>> AgentsConfigUpdateAsResponseAsync(
            string agentId,

            global::FishAudio.PublicAgentConfigPatchPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsConfigUpdateResponse> AgentsConfigUpdateAsync(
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
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}