
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Why the session ended without running: the agent's `voice.engine` is<br/>
    /// live3 with `voice.live3_fallback` set to none, and live3 could not run the<br/>
    /// session. No text-to-speech model spoke in its place, so the session<br/>
    /// ended with conversation_status error and end_reason internal_error.<br/>
    /// `from` is what the session was set up to speak with. The fields read as<br/>
    /// an `engine_fallbacks` item's.<br/>
    /// - unsupported_language: live3 does not speak the session's language, or<br/>
    ///   the session is in another language than English and uses one of<br/>
    ///   live3's own voices. `detail` is the session's language.<br/>
    /// - invalid_config: live3 refused the agent's voice. `detail` names the<br/>
    ///   cause (for example no_clip, silent, too_short or not_found) and<br/>
    ///   `message` is what the engine said.<br/>
    /// - engine_unavailable: live3 does not offer the agent's own voices to its<br/>
    ///   workspace.
    /// </summary>
    public sealed partial class AgentSessionEngineRefusal
    {
        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("occurred_at")]
        public string? OccurredAt { get; set; }

        /// <summary>
        /// What a session speaks with, in the terms of the agent's `voice`<br/>
        /// settings. The engine of an agent in `mode` realtime reads realtime.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentSessionEngineRef From { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentSessionEngineRefusalReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentSessionEngineRefusalReason Reason { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        public string? Detail { get; set; }

        /// <summary>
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
        /// Initializes a new instance of the <see cref="AgentSessionEngineRefusal" /> class.
        /// </summary>
        /// <param name="from">
        /// What a session speaks with, in the terms of the agent's `voice`<br/>
        /// settings. The engine of an agent in `mode` realtime reads realtime.
        /// </param>
        /// <param name="reason"></param>
        /// <param name="occurredAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="detail">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="message">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionEngineRefusal(
            global::FishAudio.AgentSessionEngineRef from,
            global::FishAudio.AgentSessionEngineRefusalReason reason,
            string? occurredAt,
            string? detail,
            string? message)
        {
            this.OccurredAt = occurredAt;
            this.From = from ?? throw new global::System.ArgumentNullException(nameof(from));
            this.Reason = reason;
            this.Detail = detail;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionEngineRefusal" /> class.
        /// </summary>
        public AgentSessionEngineRefusal()
        {
        }

    }
}