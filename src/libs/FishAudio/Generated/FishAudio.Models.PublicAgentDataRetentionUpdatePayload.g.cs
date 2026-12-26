
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentDataRetentionUpdatePayload
    {
        /// <summary>
        /// Data retention duration in integer hours, bounded by `policy.min_hours` and `policy.max_hours`. Pass `0` to delete session content right after each call, or `null` to reset the agent to the team default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hours")]
        public int? Hours { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentDataRetentionUpdatePayload" /> class.
        /// </summary>
        /// <param name="hours">
        /// Data retention duration in integer hours, bounded by `policy.min_hours` and `policy.max_hours`. Pass `0` to delete session content right after each call, or `null` to reset the agent to the team default.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentDataRetentionUpdatePayload(
            int? hours)
        {
            this.Hours = hours;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentDataRetentionUpdatePayload" /> class.
        /// </summary>
        public PublicAgentDataRetentionUpdatePayload()
        {
        }

    }
}