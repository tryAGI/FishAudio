
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignOutcomes
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("funnels")]
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnel>? Funnels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("others")]
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcome>? Others { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignOutcomes" /> class.
        /// </summary>
        /// <param name="funnels"></param>
        /// <param name="others"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignOutcomes(
            global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnel>? funnels,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcome>? others)
        {
            this.Funnels = funnels;
            this.Others = others;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignOutcomes" /> class.
        /// </summary>
        public CampaignOutcomes()
        {
        }

    }
}