
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The contacts a person answered, by what their last such call was<br/>
    /// sorted into. Each is in one place.
    /// </summary>
    public sealed partial class CampaignOutcomeCounts
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("funnels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnelCounts> Funnels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("others")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeCount> Others { get; set; }

        /// <summary>
        /// Answered contacts in none of the campaign's outcomes, the ones not sorted yet among them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("other")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Other { get; set; }

        /// <summary>
        /// Answered contacts who asked not to be called again.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("do_not_call")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int DoNotCall { get; set; }

        /// <summary>
        /// The calls sorted under other outcomes than the campaign holds now. They are sorted again by `POST /v1/agent/campaigns/{campaign_id}/outcomes/rejudge`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outdated")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CampaignOutcomesOutdated Outdated { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignOutcomeCounts" /> class.
        /// </summary>
        /// <param name="funnels"></param>
        /// <param name="others"></param>
        /// <param name="other">
        /// Answered contacts in none of the campaign's outcomes, the ones not sorted yet among them.
        /// </param>
        /// <param name="doNotCall">
        /// Answered contacts who asked not to be called again.
        /// </param>
        /// <param name="outdated">
        /// The calls sorted under other outcomes than the campaign holds now. They are sorted again by `POST /v1/agent/campaigns/{campaign_id}/outcomes/rejudge`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignOutcomeCounts(
            global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnelCounts> funnels,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeCount> others,
            int other,
            int doNotCall,
            global::FishAudio.CampaignOutcomesOutdated outdated)
        {
            this.Funnels = funnels ?? throw new global::System.ArgumentNullException(nameof(funnels));
            this.Others = others ?? throw new global::System.ArgumentNullException(nameof(others));
            this.Other = other;
            this.DoNotCall = doNotCall;
            this.Outdated = outdated ?? throw new global::System.ArgumentNullException(nameof(outdated));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignOutcomeCounts" /> class.
        /// </summary>
        public CampaignOutcomeCounts()
        {
        }

    }
}