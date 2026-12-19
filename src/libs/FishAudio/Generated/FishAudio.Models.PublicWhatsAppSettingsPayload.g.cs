
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Partial update of a WhatsApp number's switches: a key you send changes,<br/>
    /// a key you omit (or send as `null`) keeps its value.
    /// </summary>
    public sealed partial class PublicWhatsAppSettingsPayload
    {
        /// <summary>
        /// Turn calling on or off. Also applied at Meta, so it can fail with 502, and returns 409 while the WhatsApp account is not `active`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calling_enabled")]
        public bool? CallingEnabled { get; set; }

        /// <summary>
        /// Turn text-message replies on or off.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messaging_enabled")]
        public bool? MessagingEnabled { get; set; }

        /// <summary>
        /// Reply with voice notes (`true`) or text (`false`).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_reply_enabled")]
        public bool? AudioReplyEnabled { get; set; }

        /// <summary>
        /// Show or hide the typing indicator.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("typing_indicator_enabled")]
        public bool? TypingIndicatorEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicWhatsAppSettingsPayload" /> class.
        /// </summary>
        /// <param name="callingEnabled">
        /// Turn calling on or off. Also applied at Meta, so it can fail with 502, and returns 409 while the WhatsApp account is not `active`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="messagingEnabled">
        /// Turn text-message replies on or off.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="audioReplyEnabled">
        /// Reply with voice notes (`true`) or text (`false`).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="typingIndicatorEnabled">
        /// Show or hide the typing indicator.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicWhatsAppSettingsPayload(
            bool? callingEnabled,
            bool? messagingEnabled,
            bool? audioReplyEnabled,
            bool? typingIndicatorEnabled)
        {
            this.CallingEnabled = callingEnabled;
            this.MessagingEnabled = messagingEnabled;
            this.AudioReplyEnabled = audioReplyEnabled;
            this.TypingIndicatorEnabled = typingIndicatorEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicWhatsAppSettingsPayload" /> class.
        /// </summary>
        public PublicWhatsAppSettingsPayload()
        {
        }

    }
}