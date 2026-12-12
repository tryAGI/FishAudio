
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// First-response latency of one turn, in whole milliseconds; null when<br/>
    /// it could not be measured.
    /// </summary>
    public sealed partial class AgentSessionLatencySummary
    {
        /// <summary>
        /// Delay of the end-of-utterance decision.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eou_ms")]
        public int? EouMs { get; set; }

        /// <summary>
        /// LLM time to first token.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_ms")]
        public int? LlmMs { get; set; }

        /// <summary>
        /// Speech synthesis time to first audio byte.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts_ms")]
        public long? TtsMs { get; set; }

        /// <summary>
        /// From the caller finishing speaking to the first agent audio.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_to_voice_ms")]
        public int? VoiceToVoiceMs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionLatencySummary" /> class.
        /// </summary>
        /// <param name="eouMs">
        /// Delay of the end-of-utterance decision.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llmMs">
        /// LLM time to first token.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ttsMs">
        /// Speech synthesis time to first audio byte.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voiceToVoiceMs">
        /// From the caller finishing speaking to the first agent audio.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionLatencySummary(
            int? eouMs,
            int? llmMs,
            long? ttsMs,
            int? voiceToVoiceMs)
        {
            this.EouMs = eouMs;
            this.LlmMs = llmMs;
            this.TtsMs = ttsMs;
            this.VoiceToVoiceMs = voiceToVoiceMs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionLatencySummary" /> class.
        /// </summary>
        public AgentSessionLatencySummary()
        {
        }

    }
}