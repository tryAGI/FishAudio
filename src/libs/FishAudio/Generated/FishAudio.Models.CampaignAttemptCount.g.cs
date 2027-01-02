
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignAttemptCount
    {
        /// <summary>
        /// Which call to its contact, from 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Attempt { get; set; }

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
        /// Initializes a new instance of the <see cref="CampaignAttemptCount" /> class.
        /// </summary>
        /// <param name="attempt">
        /// Which call to its contact, from 1.
        /// </param>
        /// <param name="calls"></param>
        /// <param name="conversations">
        /// The calls a person answered.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignAttemptCount(
            int attempt,
            int calls,
            int conversations)
        {
            this.Attempt = attempt;
            this.Calls = calls;
            this.Conversations = conversations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignAttemptCount" /> class.
        /// </summary>
        public CampaignAttemptCount()
        {
        }

    }
}