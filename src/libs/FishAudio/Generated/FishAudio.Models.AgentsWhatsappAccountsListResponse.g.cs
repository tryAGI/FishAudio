
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsWhatsappAccountsListResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accounts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.PublicWhatsAppAccountEntity> Accounts { get; set; }

        /// <summary>
        /// The callback URL to enter in your Meta app's webhook settings; the same value as on each account. Empty (`""`) when this deployment has no public origin configured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_callback_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WebhookCallbackUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsWhatsappAccountsListResponse" /> class.
        /// </summary>
        /// <param name="accounts"></param>
        /// <param name="webhookCallbackUrl">
        /// The callback URL to enter in your Meta app's webhook settings; the same value as on each account. Empty (`""`) when this deployment has no public origin configured.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsWhatsappAccountsListResponse(
            global::System.Collections.Generic.IList<global::FishAudio.PublicWhatsAppAccountEntity> accounts,
            string webhookCallbackUrl)
        {
            this.Accounts = accounts ?? throw new global::System.ArgumentNullException(nameof(accounts));
            this.WebhookCallbackUrl = webhookCallbackUrl ?? throw new global::System.ArgumentNullException(nameof(webhookCallbackUrl));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsWhatsappAccountsListResponse" /> class.
        /// </summary>
        public AgentsWhatsappAccountsListResponse()
        {
        }

    }
}