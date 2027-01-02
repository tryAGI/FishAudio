
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The four switches of a WhatsApp number, always all present.
    /// </summary>
    public sealed partial class PublicWhatsAppSettings
    {
        /// <summary>
        /// Whether the number takes WhatsApp calls. Changing it also turns calling on or off at Meta, and Meta may refuse (Business Verification, messaging limit).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calling_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CallingEnabled { get; set; }

        /// <summary>
        /// Whether the agent replies to WhatsApp messages sent to this number.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messaging_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool MessagingEnabled { get; set; }

        /// <summary>
        /// Reply to messages with a voice note instead of text. Off by default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_reply_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AudioReplyEnabled { get; set; }

        /// <summary>
        /// Show the typing indicator while the agent prepares a reply.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("typing_indicator_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool TypingIndicatorEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicWhatsAppSettings" /> class.
        /// </summary>
        /// <param name="callingEnabled">
        /// Whether the number takes WhatsApp calls. Changing it also turns calling on or off at Meta, and Meta may refuse (Business Verification, messaging limit).
        /// </param>
        /// <param name="messagingEnabled">
        /// Whether the agent replies to WhatsApp messages sent to this number.
        /// </param>
        /// <param name="audioReplyEnabled">
        /// Reply to messages with a voice note instead of text. Off by default.
        /// </param>
        /// <param name="typingIndicatorEnabled">
        /// Show the typing indicator while the agent prepares a reply.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicWhatsAppSettings(
            bool callingEnabled,
            bool messagingEnabled,
            bool audioReplyEnabled,
            bool typingIndicatorEnabled)
        {
            this.CallingEnabled = callingEnabled;
            this.MessagingEnabled = messagingEnabled;
            this.AudioReplyEnabled = audioReplyEnabled;
            this.TypingIndicatorEnabled = typingIndicatorEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicWhatsAppSettings" /> class.
        /// </summary>
        public PublicWhatsAppSettings()
        {
        }

    }
}