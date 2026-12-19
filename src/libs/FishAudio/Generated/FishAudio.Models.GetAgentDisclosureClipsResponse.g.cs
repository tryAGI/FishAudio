
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAgentDisclosureClipsResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disclosure_clips")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.AgentDisclosureClipEntity> DisclosureClips { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Total { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentDisclosureClipsResponse" /> class.
        /// </summary>
        /// <param name="disclosureClips"></param>
        /// <param name="total"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAgentDisclosureClipsResponse(
            global::System.Collections.Generic.IList<global::FishAudio.AgentDisclosureClipEntity> disclosureClips,
            int total)
        {
            this.DisclosureClips = disclosureClips ?? throw new global::System.ArgumentNullException(nameof(disclosureClips));
            this.Total = total;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentDisclosureClipsResponse" /> class.
        /// </summary>
        public GetAgentDisclosureClipsResponse()
        {
        }

    }
}