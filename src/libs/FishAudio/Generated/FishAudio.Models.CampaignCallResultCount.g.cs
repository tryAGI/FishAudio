
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignCallResultCount
    {
        /// <summary>
        /// `conversation`: a person answered. `voicemail_message`: a voicemail answered and the agent left its message. `voicemail`: a voicemail answered and the agent hung up. `no_conversation`: answered with nothing to read. `in_progress`: no result yet.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("result")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CampaignCallResultCountResultJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CampaignCallResultCountResult Result { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Calls { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignCallResultCount" /> class.
        /// </summary>
        /// <param name="result">
        /// `conversation`: a person answered. `voicemail_message`: a voicemail answered and the agent left its message. `voicemail`: a voicemail answered and the agent hung up. `no_conversation`: answered with nothing to read. `in_progress`: no result yet.
        /// </param>
        /// <param name="calls"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignCallResultCount(
            global::FishAudio.CampaignCallResultCountResult result,
            int calls)
        {
            this.Result = result;
            this.Calls = calls;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignCallResultCount" /> class.
        /// </summary>
        public CampaignCallResultCount()
        {
        }

    }
}