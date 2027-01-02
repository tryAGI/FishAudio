
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentVoicePatch
    {
        /// <summary>
        /// The agent's voice: a Voice Library voice or one of your clones by id, or with engine live3 one of the speech model's own voices by its lowercase name (clara, nora, owen, marco, milo, jonah, harper, patricia, and for the DT situation maddie, ethan, tyler, brianna). A name is rejected while the engine is fish_tts. When a session of an agent on one of the names runs on Fish TTS (a language other than English, or the speech model unavailable), it speaks a Voice Library counterpart of that voice. An id your workspace cannot use is rejected with 422 when it is set: one that is not in the Voice Library, is private to another workspace, was taken down, or is not a trained text-to-speech voice.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        public string? VoiceId { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaking_language")]
        public global::FishAudio.PublicAgentVoicePatchSpeakingLanguage? SpeakingLanguage { get; set; }

        /// <summary>
        /// Languages the agent may switch to mid-call besides voice.speaking_language, which it starts in, each with the voice it speaks that language in: when the call switches language, the voice switches too. Both language and voice_id are required in every entry. Written lists keep the first entry of each language and never contain voice.speaking_language: setting the speaking language to one of them takes that entry, voice included, out of the list. While the list is not empty, asr.multilingual is on, and publishing checks that the speech model and the speech recognition model handle every language and that each language's voice speaks it: the live3 speech model's own voices only for English (422 with reason `incompatible_languages` otherwise). Default `[]` leaves language as it was: on fish_tts the agent still follows a caller who speaks another language, in the same voice, and on live3 a call stays in one language. A session created with overrides.voice.speaking_language and no overrides.voice.additional_voices speaks only that language and does not switch to these; overrides.voice.additional_voices replaces them for one session. A session that overrides voice or asr is checked on the languages it ends up with.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_voices")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentAdditionalVoice>? AdditionalVoices { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expressive")]
        public bool? Expressive { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts_model")]
        public global::FishAudio.PublicAgentVoicePatchTtsModel? TtsModel { get; set; }

        /// <summary>
        /// Speech engine. live3 (the default for new agents) puts the Fish full-duplex speech model on the call: it listens while it speaks and takes turns on its own. It speaks English, and in a Voice Library voice or a clone also Japanese, Chinese, Korean, Spanish, French, German and Portuguese (ja, zh, ko, es, fr, de, pt). The speech model's own voices are English: an agent on one of them runs sessions in another language on fish_tts, and so does every agent for a session in a language outside these eight. fish_tts speaks the model's text through Fish TTS in the agent's voice, and is what agents from before the engine existed run. While the engine is live3, speech recognition is managed automatically by the platform, and switching to live3 turns asr.multilingual on unless the same patch sets it. While voice.additional_voices is not empty, asr.multilingual stays on, whatever the patch sets. An agent still on the default voice also starts on the speech model's voice Clara at the switch, unless it had one of the speech model's voices before or the same patch picks a voice. An agent with a voice of its own keeps speaking it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine")]
        public global::FishAudio.PublicAgentVoicePatchEngine? Engine { get; set; }

        /// <summary>
        /// live3 only. The situation the speech model speaks in: P2 (phone support), DT (drive-thru) or AIR (airline). Empty: the default. Ignored on fish_tts.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("live3_prompt")]
        public string? Live3Prompt { get; set; }

        /// <summary>
        /// live3 only. What happens to a session live3 cannot speak. fish_tts (default): the session runs on Fish TTS in the agent's voice, and the session lists why in engine_fallbacks. none: no Fish TTS. What can be known before the call is refused with 422: publishing, making an older version live, or creating a session (web or outbound call, the console test call too), when the language is not one live3 speaks (en, ja, zh, ko, es, fr, de, pt), when one of the speech model's own voices meets a language other than English, or when the agent's voice is not a Voice Library voice or clone the team can use. A session's overrides are checked the same way, once laid over the config. Draft saves are not checked. An inbound call's conversation-init webhook voice override that live3 cannot run is left out, and the call runs on the agent's own voice and language. A session live3 still cannot run (an inbound call, or a voice the engine refuses when the call starts) ends with conversation_status error and end_reason internal_error, and the session's engine_refusal says why. Ignored on fish_tts.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("live3_fallback")]
        public global::FishAudio.PublicAgentVoicePatchLive3Fallback? Live3Fallback { get; set; }

        /// <summary>
        /// How the agent's voice sounds on web calls (the console test call, the widget, the SDK). none (default): the clean voice. phone: a handset line, the 300 to 3400 Hz band with the codec's grain. intercom: a small overdriven speaker, as at a drive-thru order post or a door intercom. Phone and WhatsApp calls already sound like a line and ignore it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effect")]
        public global::FishAudio.PublicAgentVoicePatchEffect? Effect { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pronunciation_dictionary_ids")]
        public global::System.Collections.Generic.IList<string>? PronunciationDictionaryIds { get; set; }

        /// <summary>
        /// A looping ambience the worker mixes under the agent's voice. volume is the ambience's gain relative to the agent's voice, 0–1 (default 0.15). custom_asset_id names an uploaded clip (POST /agent/background-sounds) and is required with preset "custom", refused otherwise. Replaces the whole object; null resets to off.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background_sound")]
        public global::FishAudio.AgentBackgroundSoundPayload? BackgroundSound { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentVoicePatch" /> class.
        /// </summary>
        /// <param name="voiceId">
        /// The agent's voice: a Voice Library voice or one of your clones by id, or with engine live3 one of the speech model's own voices by its lowercase name (clara, nora, owen, marco, milo, jonah, harper, patricia, and for the DT situation maddie, ethan, tyler, brianna). A name is rejected while the engine is fish_tts. When a session of an agent on one of the names runs on Fish TTS (a language other than English, or the speech model unavailable), it speaks a Voice Library counterpart of that voice. An id your workspace cannot use is rejected with 422 when it is set: one that is not in the Voice Library, is private to another workspace, was taken down, or is not a trained text-to-speech voice.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="speakingLanguage">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="additionalVoices">
        /// Languages the agent may switch to mid-call besides voice.speaking_language, which it starts in, each with the voice it speaks that language in: when the call switches language, the voice switches too. Both language and voice_id are required in every entry. Written lists keep the first entry of each language and never contain voice.speaking_language: setting the speaking language to one of them takes that entry, voice included, out of the list. While the list is not empty, asr.multilingual is on, and publishing checks that the speech model and the speech recognition model handle every language and that each language's voice speaks it: the live3 speech model's own voices only for English (422 with reason `incompatible_languages` otherwise). Default `[]` leaves language as it was: on fish_tts the agent still follows a caller who speaks another language, in the same voice, and on live3 a call stays in one language. A session created with overrides.voice.speaking_language and no overrides.voice.additional_voices speaks only that language and does not switch to these; overrides.voice.additional_voices replaces them for one session. A session that overrides voice or asr is checked on the languages it ends up with.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="expressive">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="speed">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ttsModel">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="engine">
        /// Speech engine. live3 (the default for new agents) puts the Fish full-duplex speech model on the call: it listens while it speaks and takes turns on its own. It speaks English, and in a Voice Library voice or a clone also Japanese, Chinese, Korean, Spanish, French, German and Portuguese (ja, zh, ko, es, fr, de, pt). The speech model's own voices are English: an agent on one of them runs sessions in another language on fish_tts, and so does every agent for a session in a language outside these eight. fish_tts speaks the model's text through Fish TTS in the agent's voice, and is what agents from before the engine existed run. While the engine is live3, speech recognition is managed automatically by the platform, and switching to live3 turns asr.multilingual on unless the same patch sets it. While voice.additional_voices is not empty, asr.multilingual stays on, whatever the patch sets. An agent still on the default voice also starts on the speech model's voice Clara at the switch, unless it had one of the speech model's voices before or the same patch picks a voice. An agent with a voice of its own keeps speaking it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="live3Prompt">
        /// live3 only. The situation the speech model speaks in: P2 (phone support), DT (drive-thru) or AIR (airline). Empty: the default. Ignored on fish_tts.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="live3Fallback">
        /// live3 only. What happens to a session live3 cannot speak. fish_tts (default): the session runs on Fish TTS in the agent's voice, and the session lists why in engine_fallbacks. none: no Fish TTS. What can be known before the call is refused with 422: publishing, making an older version live, or creating a session (web or outbound call, the console test call too), when the language is not one live3 speaks (en, ja, zh, ko, es, fr, de, pt), when one of the speech model's own voices meets a language other than English, or when the agent's voice is not a Voice Library voice or clone the team can use. A session's overrides are checked the same way, once laid over the config. Draft saves are not checked. An inbound call's conversation-init webhook voice override that live3 cannot run is left out, and the call runs on the agent's own voice and language. A session live3 still cannot run (an inbound call, or a voice the engine refuses when the call starts) ends with conversation_status error and end_reason internal_error, and the session's engine_refusal says why. Ignored on fish_tts.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="effect">
        /// How the agent's voice sounds on web calls (the console test call, the widget, the SDK). none (default): the clean voice. phone: a handset line, the 300 to 3400 Hz band with the codec's grain. intercom: a small overdriven speaker, as at a drive-thru order post or a door intercom. Phone and WhatsApp calls already sound like a line and ignore it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="pronunciationDictionaryIds">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="backgroundSound">
        /// A looping ambience the worker mixes under the agent's voice. volume is the ambience's gain relative to the agent's voice, 0–1 (default 0.15). custom_asset_id names an uploaded clip (POST /agent/background-sounds) and is required with preset "custom", refused otherwise. Replaces the whole object; null resets to off.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentVoicePatch(
            string? voiceId,
            global::FishAudio.PublicAgentVoicePatchSpeakingLanguage? speakingLanguage,
            global::System.Collections.Generic.IList<global::FishAudio.AgentAdditionalVoice>? additionalVoices,
            bool? expressive,
            double? speed,
            global::FishAudio.PublicAgentVoicePatchTtsModel? ttsModel,
            global::FishAudio.PublicAgentVoicePatchEngine? engine,
            string? live3Prompt,
            global::FishAudio.PublicAgentVoicePatchLive3Fallback? live3Fallback,
            global::FishAudio.PublicAgentVoicePatchEffect? effect,
            global::System.Collections.Generic.IList<string>? pronunciationDictionaryIds,
            global::FishAudio.AgentBackgroundSoundPayload? backgroundSound)
        {
            this.VoiceId = voiceId;
            this.SpeakingLanguage = speakingLanguage;
            this.AdditionalVoices = additionalVoices;
            this.Expressive = expressive;
            this.Speed = speed;
            this.TtsModel = ttsModel;
            this.Engine = engine;
            this.Live3Prompt = live3Prompt;
            this.Live3Fallback = live3Fallback;
            this.Effect = effect;
            this.PronunciationDictionaryIds = pronunciationDictionaryIds;
            this.BackgroundSound = backgroundSound;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentVoicePatch" /> class.
        /// </summary>
        public PublicAgentVoicePatch()
        {
        }

    }
}