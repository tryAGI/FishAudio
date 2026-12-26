
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignOutcomeInput
    {
        /// <summary>
        /// Given by the server. Sent back, it keeps the outcome and the contacts counted under it. An outcome sent without an id of this campaign is a new one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// When a call counts for this outcome, in your own words. Empty: the outcome is read from its name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        public string? Prompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignOutcomeInput" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id">
        /// Given by the server. Sent back, it keeps the outcome and the contacts counted under it. An outcome sent without an id of this campaign is a new one.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="prompt">
        /// When a call counts for this outcome, in your own words. Empty: the outcome is read from its name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignOutcomeInput(
            string name,
            string? id,
            string? prompt)
        {
            this.Id = id;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Prompt = prompt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignOutcomeInput" /> class.
        /// </summary>
        public CampaignOutcomeInput()
        {
        }

    }
}