
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignFunnelInput
    {
        /// <summary>
        /// The steps a contact goes through, first step first. A contact at a later step counts for the earlier ones too.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("steps")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeInput> Steps { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignFunnelInput" /> class.
        /// </summary>
        /// <param name="steps">
        /// The steps a contact goes through, first step first. A contact at a later step counts for the earlier ones too.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignFunnelInput(
            global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeInput> steps)
        {
            this.Steps = steps ?? throw new global::System.ArgumentNullException(nameof(steps));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignFunnelInput" /> class.
        /// </summary>
        public CampaignFunnelInput()
        {
        }

    }
}