
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentVoicemailDetectionPatch
    {
        /// <summary>
        /// Whether the agent detects voicemail on outbound phone calls. Default false.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// What the agent does when the call reaches voicemail. `hang_up` (default) ends the call without leaving a message. `leave_message` waits for the greeting to finish, leaves a message and then ends the call. `message_mode` sets how the message is made.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public global::FishAudio.AgentVoicemailDetectionPatchAction? Action { get; set; }

        /// <summary>
        /// How the voicemail message is made. It only matters when `action` is `leave_message`. With `generated` the agent's model writes a short message when the voicemail is recognized, and follows what the system prompt says to leave on a voicemail if it says anything. With `fixed` the agent says `message` word for word. A `fixed` mode with an empty `message` leaves a generated message. Omitted means `generated`, and a read leaves the field out at `generated`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_mode")]
        public global::FishAudio.AgentVoicemailDetectionPatchMessageMode? MessageMode { get; set; }

        /// <summary>
        /// The message the agent says word for word in the `fixed` message_mode, at most 2000 characters. A `message` sent without `message_mode: "fixed"` is stored but not said. `{{variable}}` placeholders are filled in for each call. On a call where one of them has no value, or where the text is blank once they are filled in, the agent hangs up without leaving a message. Kept when `message_mode` is `generated` or `action` is `hang_up`. "" clears it, and an empty message is left out of what a read returns.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentVoicemailDetectionPatch" /> class.
        /// </summary>
        /// <param name="enabled">
        /// Whether the agent detects voicemail on outbound phone calls. Default false.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="action">
        /// What the agent does when the call reaches voicemail. `hang_up` (default) ends the call without leaving a message. `leave_message` waits for the greeting to finish, leaves a message and then ends the call. `message_mode` sets how the message is made.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="messageMode">
        /// How the voicemail message is made. It only matters when `action` is `leave_message`. With `generated` the agent's model writes a short message when the voicemail is recognized, and follows what the system prompt says to leave on a voicemail if it says anything. With `fixed` the agent says `message` word for word. A `fixed` mode with an empty `message` leaves a generated message. Omitted means `generated`, and a read leaves the field out at `generated`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="message">
        /// The message the agent says word for word in the `fixed` message_mode, at most 2000 characters. A `message` sent without `message_mode: "fixed"` is stored but not said. `{{variable}}` placeholders are filled in for each call. On a call where one of them has no value, or where the text is blank once they are filled in, the agent hangs up without leaving a message. Kept when `message_mode` is `generated` or `action` is `hang_up`. "" clears it, and an empty message is left out of what a read returns.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentVoicemailDetectionPatch(
            bool? enabled,
            global::FishAudio.AgentVoicemailDetectionPatchAction? action,
            global::FishAudio.AgentVoicemailDetectionPatchMessageMode? messageMode,
            string? message)
        {
            this.Enabled = enabled;
            this.Action = action;
            this.MessageMode = messageMode;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentVoicemailDetectionPatch" /> class.
        /// </summary>
        public AgentVoicemailDetectionPatch()
        {
        }

    }
}