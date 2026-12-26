
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// What a call of the campaign can end with. Each call a person answered<br/>
    /// is sorted into one of them, or into none. It changes nothing about the<br/>
    /// calls, and may change in every status.
    /// </summary>
    public sealed partial class CampaignOutcomesInput
    {
        /// <summary>
        /// The most important first: a call that fits steps of two funnels counts for the one listed first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("funnels")]
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnelInput>? Funnels { get; set; }

        /// <summary>
        /// Outcomes that are no step of a funnel.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("others")]
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeInput>? Others { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignOutcomesInput" /> class.
        /// </summary>
        /// <param name="funnels">
        /// The most important first: a call that fits steps of two funnels counts for the one listed first.
        /// </param>
        /// <param name="others">
        /// Outcomes that are no step of a funnel.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignOutcomesInput(
            global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnelInput>? funnels,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeInput>? others)
        {
            this.Funnels = funnels;
            this.Others = others;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignOutcomesInput" /> class.
        /// </summary>
        public CampaignOutcomesInput()
        {
        }

    }
}