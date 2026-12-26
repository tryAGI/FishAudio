
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Settings for outbound phone calls. `voicemail_detection` is the one in<br/>
    /// use. `amd_enabled` and `voicemail` are deprecated (2026-09-07), kept for<br/>
    /// compatibility only, and no longer change call behavior.
    /// </summary>
    public sealed partial class AgentOutboundConfig
    {
        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amd_enabled")]
        public bool? AmdEnabled { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail")]
        public global::FishAudio.AgentOutboundVoicemailConfig? Voicemail { get; set; }

        /// <summary>
        /// Voicemail detection on outbound phone calls. When it is on and the call reaches a voicemail greeting, the agent does what `action` says. A call screener, a phone menu or a hold queue is not voicemail and does not trigger it. Inbound calls and web and API sessions ignore it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_detection")]
        public global::FishAudio.AgentVoicemailDetectionConfig? VoicemailDetection { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentOutboundConfig" /> class.
        /// </summary>
        /// <param name="amdEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="voicemail">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voicemailDetection">
        /// Voicemail detection on outbound phone calls. When it is on and the call reaches a voicemail greeting, the agent does what `action` says. A call screener, a phone menu or a hold queue is not voicemail and does not trigger it. Inbound calls and web and API sessions ignore it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentOutboundConfig(
            bool? amdEnabled,
            global::FishAudio.AgentOutboundVoicemailConfig? voicemail,
            global::FishAudio.AgentVoicemailDetectionConfig? voicemailDetection)
        {
            this.AmdEnabled = amdEnabled;
            this.Voicemail = voicemail;
            this.VoicemailDetection = voicemailDetection;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentOutboundConfig" /> class.
        /// </summary>
        public AgentOutboundConfig()
        {
        }

    }
}