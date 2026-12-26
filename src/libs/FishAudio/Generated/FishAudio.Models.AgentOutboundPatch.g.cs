
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentOutboundPatch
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
        public global::FishAudio.AgentOutboundVoicemailPatch? Voicemail { get; set; }

        /// <summary>
        /// Voicemail detection on outbound phone calls. When it is on and the call reaches a voicemail greeting, the agent does what `action` says. A call screener, a phone menu or a hold queue is not voicemail and does not trigger it. Inbound calls and web and API sessions ignore it. Fields you leave out keep their value.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_detection")]
        public global::FishAudio.AgentVoicemailDetectionPatch? VoicemailDetection { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentOutboundPatch" /> class.
        /// </summary>
        /// <param name="amdEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="voicemail">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voicemailDetection">
        /// Voicemail detection on outbound phone calls. When it is on and the call reaches a voicemail greeting, the agent does what `action` says. A call screener, a phone menu or a hold queue is not voicemail and does not trigger it. Inbound calls and web and API sessions ignore it. Fields you leave out keep their value.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentOutboundPatch(
            bool? amdEnabled,
            global::FishAudio.AgentOutboundVoicemailPatch? voicemail,
            global::FishAudio.AgentVoicemailDetectionPatch? voicemailDetection)
        {
            this.AmdEnabled = amdEnabled;
            this.Voicemail = voicemail;
            this.VoicemailDetection = voicemailDetection;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentOutboundPatch" /> class.
        /// </summary>
        public AgentOutboundPatch()
        {
        }

    }
}