
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Something the inbound call's conversation-init webhook answered that the<br/>
    /// session left out. The call connected without it.
    /// </summary>
    public sealed partial class AgentSessionInitWebhookIgnored
    {
        /// <summary>
        /// Where it was in the answer: `overrides.&lt;section&gt;` for an override (a section is left out whole), `dynamic_variables.&lt;name&gt;` for a variable, else the field's name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// invalid: the wrong shape, or refused as a session creation would refuse it. not_supported: a section a session cannot override. conflict: a deprecated field sent beside the section it belongs to. too_large: over its size limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentSessionInitWebhookIgnoredReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentSessionInitWebhookIgnoredReason Reason { get; set; }

        /// <summary>
        /// Why, for people to read. Not a stable value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionInitWebhookIgnored" /> class.
        /// </summary>
        /// <param name="path">
        /// Where it was in the answer: `overrides.&lt;section&gt;` for an override (a section is left out whole), `dynamic_variables.&lt;name&gt;` for a variable, else the field's name.
        /// </param>
        /// <param name="reason">
        /// invalid: the wrong shape, or refused as a session creation would refuse it. not_supported: a section a session cannot override. conflict: a deprecated field sent beside the section it belongs to. too_large: over its size limit.
        /// </param>
        /// <param name="message">
        /// Why, for people to read. Not a stable value.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionInitWebhookIgnored(
            string path,
            global::FishAudio.AgentSessionInitWebhookIgnoredReason reason,
            string? message)
        {
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Reason = reason;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionInitWebhookIgnored" /> class.
        /// </summary>
        public AgentSessionInitWebhookIgnored()
        {
        }

    }
}