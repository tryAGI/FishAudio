
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignHourCount
    {
        /// <summary>
        /// The hour the calls started in, on each contact's own clock.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hour")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Hour { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Calls { get; set; }

        /// <summary>
        /// The calls a person answered.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversations")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Conversations { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignHourCount" /> class.
        /// </summary>
        /// <param name="hour">
        /// The hour the calls started in, on each contact's own clock.
        /// </param>
        /// <param name="calls"></param>
        /// <param name="conversations">
        /// The calls a person answered.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignHourCount(
            int hour,
            int calls,
            int conversations)
        {
            this.Hour = hour;
            this.Calls = calls;
            this.Conversations = conversations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignHourCount" /> class.
        /// </summary>
        public CampaignHourCount()
        {
        }

    }
}