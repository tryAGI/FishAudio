
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// What the platform measured for one conversation turn. The turn's<br/>
    /// messages are in `items`, matched by `turn_id`.
    /// </summary>
    public sealed partial class AgentSessionTurn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TurnId { get; set; }

        /// <summary>
        /// First-response latency of one turn, in whole milliseconds; null when<br/>
        /// it could not be measured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latency_summary")]
        public global::FishAudio.AgentSessionLatencySummary? LatencySummary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionTurn" /> class.
        /// </summary>
        /// <param name="turnId"></param>
        /// <param name="latencySummary">
        /// First-response latency of one turn, in whole milliseconds; null when<br/>
        /// it could not be measured.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionTurn(
            int turnId,
            global::FishAudio.AgentSessionLatencySummary? latencySummary)
        {
            this.TurnId = turnId;
            this.LatencySummary = latencySummary;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionTurn" /> class.
        /// </summary>
        public AgentSessionTurn()
        {
        }

    }
}