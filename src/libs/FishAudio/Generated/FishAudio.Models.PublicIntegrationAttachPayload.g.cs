
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The console attach payload; on this surface null never means "keep".
    /// </summary>
    public sealed partial class PublicIntegrationAttachPayload
    {
        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_tools")]
        public global::System.Collections.Generic.IList<string>? EnabledTools { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confirm_before_write")]
        public bool? ConfirmBeforeWrite { get; set; }

        /// <summary>
        /// What the caller hears as one of this attachment's tools starts, one setting for all of them. `auto` (the default for a new attachment): the platform decides for each call whether a line is worth saying, and the model writes the line when one is said. `off`: nothing (what an attachment made before this field reads as).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pre_tool_speech")]
        public global::FishAudio.AgentIntegrationPreToolSpeech? PreToolSpeech { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("settings")]
        public object? Settings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicIntegrationAttachPayload" /> class.
        /// </summary>
        /// <param name="enabledTools">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="confirmBeforeWrite">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="preToolSpeech">
        /// What the caller hears as one of this attachment's tools starts, one setting for all of them. `auto` (the default for a new attachment): the platform decides for each call whether a line is worth saying, and the model writes the line when one is said. `off`: nothing (what an attachment made before this field reads as).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="settings">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicIntegrationAttachPayload(
            global::System.Collections.Generic.IList<string>? enabledTools,
            bool? confirmBeforeWrite,
            global::FishAudio.AgentIntegrationPreToolSpeech? preToolSpeech,
            object? settings)
        {
            this.EnabledTools = enabledTools;
            this.ConfirmBeforeWrite = confirmBeforeWrite;
            this.PreToolSpeech = preToolSpeech;
            this.Settings = settings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicIntegrationAttachPayload" /> class.
        /// </summary>
        public PublicIntegrationAttachPayload()
        {
        }

    }
}