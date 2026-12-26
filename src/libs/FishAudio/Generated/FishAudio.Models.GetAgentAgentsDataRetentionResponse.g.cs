
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// An agent's data retention setting together with the team policy that bounds it.
    /// </summary>
    public sealed partial class GetAgentAgentsDataRetentionResponse
    {
        /// <summary>
        /// The agent ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        /// The agent's configured retention in hours. Null follows the team default. 0 deletes session content right after each call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hours")]
        public int? Hours { get; set; }

        /// <summary>
        /// The retention in hours applied to new sessions after enforcing the team policy. Null means content is kept indefinitely.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effective_hours")]
        public int? EffectiveHours { get; set; }

        /// <summary>
        /// The team policy that determines defaults and allowed bounds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentDataRetentionPolicy Policy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentAgentsDataRetentionResponse" /> class.
        /// </summary>
        /// <param name="agentId">
        /// The agent ID.
        /// </param>
        /// <param name="policy">
        /// The team policy that determines defaults and allowed bounds.
        /// </param>
        /// <param name="hours">
        /// The agent's configured retention in hours. Null follows the team default. 0 deletes session content right after each call.
        /// </param>
        /// <param name="effectiveHours">
        /// The retention in hours applied to new sessions after enforcing the team policy. Null means content is kept indefinitely.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAgentAgentsDataRetentionResponse(
            string agentId,
            global::FishAudio.PublicAgentDataRetentionPolicy policy,
            int? hours,
            int? effectiveHours)
        {
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.Hours = hours;
            this.EffectiveHours = effectiveHours;
            this.Policy = policy ?? throw new global::System.ArgumentNullException(nameof(policy));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentAgentsDataRetentionResponse" /> class.
        /// </summary>
        public GetAgentAgentsDataRetentionResponse()
        {
        }

    }
}