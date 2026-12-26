
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SessionCampaign
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ContactId { get; set; }

        /// <summary>
        /// Which call to this contact this is, from 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Attempt { get; set; }

        /// <summary>
        /// A call to this contact before this one asked to be called back.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callback")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Callback { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionCampaign" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="contactId"></param>
        /// <param name="attempt">
        /// Which call to this contact this is, from 1.
        /// </param>
        /// <param name="callback">
        /// A call to this contact before this one asked to be called back.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionCampaign(
            string id,
            string contactId,
            int attempt,
            bool callback)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ContactId = contactId ?? throw new global::System.ArgumentNullException(nameof(contactId));
            this.Attempt = attempt;
            this.Callback = callback;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionCampaign" /> class.
        /// </summary>
        public SessionCampaign()
        {
        }

    }
}