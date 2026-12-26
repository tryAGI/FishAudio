
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The team policy bounding how long an agent may keep session content.
    /// </summary>
    public sealed partial class PublicAgentDataRetentionPolicy
    {
        /// <summary>
        /// Whether the team has Zero Data Retention enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zero_data_retention")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ZeroDataRetention { get; set; }

        /// <summary>
        /// The team's default retention in hours when an agent leaves `hours` as null. Null means content is kept indefinitely.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_hours")]
        public int? DefaultHours { get; set; }

        /// <summary>
        /// Shortest retention in hours an agent may choose. 0 deletes session content right after each call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_hours")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MinHours { get; set; }

        /// <summary>
        /// Longest retention in hours an agent may choose under the team's current policy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_hours")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxHours { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentDataRetentionPolicy" /> class.
        /// </summary>
        /// <param name="zeroDataRetention">
        /// Whether the team has Zero Data Retention enabled.
        /// </param>
        /// <param name="minHours">
        /// Shortest retention in hours an agent may choose. 0 deletes session content right after each call.
        /// </param>
        /// <param name="maxHours">
        /// Longest retention in hours an agent may choose under the team's current policy.
        /// </param>
        /// <param name="defaultHours">
        /// The team's default retention in hours when an agent leaves `hours` as null. Null means content is kept indefinitely.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentDataRetentionPolicy(
            bool zeroDataRetention,
            int minHours,
            int maxHours,
            int? defaultHours)
        {
            this.ZeroDataRetention = zeroDataRetention;
            this.DefaultHours = defaultHours;
            this.MinHours = minHours;
            this.MaxHours = maxHours;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentDataRetentionPolicy" /> class.
        /// </summary>
        public PublicAgentDataRetentionPolicy()
        {
        }

    }
}