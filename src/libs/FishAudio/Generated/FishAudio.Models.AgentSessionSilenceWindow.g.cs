
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One stretch of a session that was billed at the silence rate.
    /// </summary>
    public sealed partial class AgentSessionSilenceWindow
    {
        /// <summary>
        /// When the discount began, as an RFC 3339 timestamp in UTC: the moment neither side had spoken for 10 seconds, or the start of the billed seconds when the silence was already running.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string StartedAt { get; set; }

        /// <summary>
        /// When it ended, as an RFC 3339 timestamp in UTC: the moment either side spoke again, or the end of the seconds billed at the agent rate (the end of the session, the agent leaving, or the moment a transfer connected the caller to a person).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EndedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionSilenceWindow" /> class.
        /// </summary>
        /// <param name="startedAt">
        /// When the discount began, as an RFC 3339 timestamp in UTC: the moment neither side had spoken for 10 seconds, or the start of the billed seconds when the silence was already running.
        /// </param>
        /// <param name="endedAt">
        /// When it ended, as an RFC 3339 timestamp in UTC: the moment either side spoke again, or the end of the seconds billed at the agent rate (the end of the session, the agent leaving, or the moment a transfer connected the caller to a person).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionSilenceWindow(
            string startedAt,
            string endedAt)
        {
            this.StartedAt = startedAt ?? throw new global::System.ArgumentNullException(nameof(startedAt));
            this.EndedAt = endedAt ?? throw new global::System.ArgumentNullException(nameof(endedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionSilenceWindow" /> class.
        /// </summary>
        public AgentSessionSilenceWindow()
        {
        }

    }
}