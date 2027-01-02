
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignRetry
    {
        /// <summary>
        /// Seconds after the call before it ended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("after_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AfterSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignRetry" /> class.
        /// </summary>
        /// <param name="afterSeconds">
        /// Seconds after the call before it ended.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignRetry(
            int afterSeconds)
        {
            this.AfterSeconds = afterSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignRetry" /> class.
        /// </summary>
        public CampaignRetry()
        {
        }

    }
}