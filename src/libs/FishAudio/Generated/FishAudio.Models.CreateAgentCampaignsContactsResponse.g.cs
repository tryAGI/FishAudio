
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentCampaignsContactsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("added")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Added { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rejected")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignContactRejection> Rejected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentCampaignsContactsResponse" /> class.
        /// </summary>
        /// <param name="added"></param>
        /// <param name="rejected"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentCampaignsContactsResponse(
            int added,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignContactRejection> rejected)
        {
            this.Added = added;
            this.Rejected = rejected ?? throw new global::System.ArgumentNullException(nameof(rejected));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentCampaignsContactsResponse" /> class.
        /// </summary>
        public CreateAgentCampaignsContactsResponse()
        {
        }

    }
}