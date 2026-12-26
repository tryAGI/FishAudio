
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One language the agent may switch to mid-call and the voice it speaks<br/>
    /// it in.
    /// </summary>
    public sealed partial class AgentAdditionalVoice
    {
        /// <summary>
        /// A language the agent may switch to mid-call. Same codes as voice.speaking_language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentAdditionalVoiceLanguageJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentAdditionalVoiceLanguage Language { get; set; }

        /// <summary>
        /// The voice the agent speaks this language in, as voice.voice_id takes it: a Voice Library voice or one of your clones by id, or with engine live3 one of the speech model's own voices by its lowercase name (clara, ...), which speak English only. A name is rejected while the engine is fish_tts. When the session runs on Fish TTS a name speaks its Voice Library counterpart. An id your workspace cannot use is rejected with 422 when it is set, as for voice.voice_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VoiceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentAdditionalVoice" /> class.
        /// </summary>
        /// <param name="language">
        /// A language the agent may switch to mid-call. Same codes as voice.speaking_language.
        /// </param>
        /// <param name="voiceId">
        /// The voice the agent speaks this language in, as voice.voice_id takes it: a Voice Library voice or one of your clones by id, or with engine live3 one of the speech model's own voices by its lowercase name (clara, ...), which speak English only. A name is rejected while the engine is fish_tts. When the session runs on Fish TTS a name speaks its Voice Library counterpart. An id your workspace cannot use is rejected with 422 when it is set, as for voice.voice_id.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentAdditionalVoice(
            global::FishAudio.AgentAdditionalVoiceLanguage language,
            string voiceId)
        {
            this.Language = language;
            this.VoiceId = voiceId ?? throw new global::System.ArgumentNullException(nameof(voiceId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentAdditionalVoice" /> class.
        /// </summary>
        public AgentAdditionalVoice()
        {
        }

    }
}