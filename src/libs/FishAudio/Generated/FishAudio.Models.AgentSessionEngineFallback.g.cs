
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One time the session did not speak with the speech engine or the voice<br/>
    /// its agent is set up with. `from` is what it was set up with, `to` is what<br/>
    /// spoke instead.<br/>
    /// - unsupported_language: the speech engine does not speak the session's<br/>
    ///   language in the agent's voice, so the whole session was spoken by the<br/>
    ///   agent's text-to-speech model. live3 speaks English, and in a Voice<br/>
    ///   Library voice or a clone also Japanese, Chinese, Korean, Spanish,<br/>
    ///   French, German and Portuguese. Its own voices speak English only.<br/>
    ///   realtime, the engine of an agent in `mode` realtime, runs English<br/>
    ///   sessions. `detail` is the session's language.<br/>
    /// - invalid_config: the speech engine refused the agent's voice settings,<br/>
    ///   so the whole session was spoken by the agent's text-to-speech model.<br/>
    ///   `message` is what the engine said. A voice the engine cannot use is one<br/>
    ///   of them, and `detail` then names the cause (for example no_clip,<br/>
    ///   too_short or not_found).<br/>
    /// - engine_unavailable: the speech engine was not available, when the<br/>
    ///   session started or from `occurred_at` during it. Replies from<br/>
    ///   `occurred_at` on were spoken by the agent's text-to-speech model, which<br/>
    ///   is the whole session when the engine could not take it. A realtime<br/>
    ///   session the engine could not take ran from its start on the agent's own<br/>
    ///   llm, asr and text-to-speech model.<br/>
    /// - voice_unusable: on older sessions only. The speech engine could not<br/>
    ///   use the agent's voice, so the session stayed on the engine and spoke in<br/>
    ///   the voice `to` names. When the cause is the voice itself, `detail`<br/>
    ///   names it (for example no_transcript, too_long, text_mismatch, no_clip<br/>
    ///   or not_found) and `message` is what the engine said. Such a session is<br/>
    ///   now spoken by the agent's text-to-speech model and reported as<br/>
    ///   invalid_config.
    /// </summary>
    public sealed partial class AgentSessionEngineFallback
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
        /// What a session speaks with, in the terms of the agent's `voice`<br/>
        /// settings. The engine of an agent in `mode` realtime reads realtime.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("to")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentSessionEngineRef To { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentSessionEngineFallbackReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentSessionEngineFallbackReason Reason { get; set; }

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
        /// Initializes a new instance of the <see cref="AgentSessionEngineFallback" /> class.
        /// </summary>
        /// <param name="from">
        /// What a session speaks with, in the terms of the agent's `voice`<br/>
        /// settings. The engine of an agent in `mode` realtime reads realtime.
        /// </param>
        /// <param name="to">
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
        public AgentSessionEngineFallback(
            global::FishAudio.AgentSessionEngineRef from,
            global::FishAudio.AgentSessionEngineRef to,
            global::FishAudio.AgentSessionEngineFallbackReason reason,
            string? occurredAt,
            string? detail,
            string? message)
        {
            this.OccurredAt = occurredAt;
            this.From = from ?? throw new global::System.ArgumentNullException(nameof(from));
            this.To = to ?? throw new global::System.ArgumentNullException(nameof(to));
            this.Reason = reason;
            this.Detail = detail;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionEngineFallback" /> class.
        /// </summary>
        public AgentSessionEngineFallback()
        {
        }

    }
}