
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentSessionDeletePayload
    {
        /// <summary>
        /// IDs of the sessions to delete, between 1 and 100. One ID deletes one session. An ID listed more than once is handled once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SessionIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionDeletePayload" /> class.
        /// </summary>
        /// <param name="sessionIds">
        /// IDs of the sessions to delete, between 1 and 100. One ID deletes one session. An ID listed more than once is handled once.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionDeletePayload(
            global::System.Collections.Generic.IList<string> sessionIds)
        {
            this.SessionIds = sessionIds ?? throw new global::System.ArgumentNullException(nameof(sessionIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionDeletePayload" /> class.
        /// </summary>
        public AgentSessionDeletePayload()
        {
        }

    }
}