
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentSessionDeleteResult
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SessionId { get; set; }

        /// <summary>
        /// What happened to this session. `deleted`: the session is deleted, by this request or an earlier one. `not_found`: your team has no session with this ID. `in_progress`: the call, or the work that follows it, is still running, so the session was not deleted. Send the request again shortly. `failed`: the session could not be deleted this time and was left unchanged. Treat a value you do not know as not deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentSessionDeleteResultOutcomeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentSessionDeleteResultOutcome Outcome { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionDeleteResult" /> class.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="outcome">
        /// What happened to this session. `deleted`: the session is deleted, by this request or an earlier one. `not_found`: your team has no session with this ID. `in_progress`: the call, or the work that follows it, is still running, so the session was not deleted. Send the request again shortly. `failed`: the session could not be deleted this time and was left unchanged. Treat a value you do not know as not deleted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionDeleteResult(
            string sessionId,
            global::FishAudio.AgentSessionDeleteResultOutcome outcome)
        {
            this.SessionId = sessionId ?? throw new global::System.ArgumentNullException(nameof(sessionId));
            this.Outcome = outcome;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionDeleteResult" /> class.
        /// </summary>
        public AgentSessionDeleteResult()
        {
        }

    }
}