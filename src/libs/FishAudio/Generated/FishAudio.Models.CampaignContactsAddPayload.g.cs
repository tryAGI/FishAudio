
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignContactsAddPayload
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contacts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignContactInput> Contacts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactsAddPayload" /> class.
        /// </summary>
        /// <param name="contacts"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactsAddPayload(
            global::System.Collections.Generic.IList<global::FishAudio.CampaignContactInput> contacts)
        {
            this.Contacts = contacts ?? throw new global::System.ArgumentNullException(nameof(contacts));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactsAddPayload" /> class.
        /// </summary>
        public CampaignContactsAddPayload()
        {
        }

    }
}