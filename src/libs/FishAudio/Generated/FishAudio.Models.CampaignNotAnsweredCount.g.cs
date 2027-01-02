
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignNotAnsweredCount
    {
        /// <summary>
        /// Whether a call was placed to them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("called")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Called { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CampaignNotAnsweredCountStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CampaignNotAnsweredCountStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contacts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Contacts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNotAnsweredCount" /> class.
        /// </summary>
        /// <param name="called">
        /// Whether a call was placed to them.
        /// </param>
        /// <param name="status"></param>
        /// <param name="contacts"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignNotAnsweredCount(
            bool called,
            global::FishAudio.CampaignNotAnsweredCountStatus status,
            int contacts)
        {
            this.Called = called;
            this.Status = status;
            this.Contacts = contacts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNotAnsweredCount" /> class.
        /// </summary>
        public CampaignNotAnsweredCount()
        {
        }

    }
}