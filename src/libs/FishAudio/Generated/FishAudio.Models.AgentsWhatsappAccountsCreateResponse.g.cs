
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsWhatsappAccountsCreateResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AccountId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        /// Id of the WhatsApp Business Account at Meta.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("waba_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WabaId { get; set; }

        /// <summary>
        /// Id of the Meta app the account was connected with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("meta_app_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MetaAppId { get; set; }

        /// <summary>
        /// The business's verified name at Meta; empty if Meta has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// `error` means the credentials stopped working (for example the access token was revoked); `status_detail` says why. Connecting another number of the same WABA with fresh credentials brings it back to `active`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsWhatsappAccountsCreateResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus Status { get; set; }

        /// <summary>
        /// Why the account is in `error`; empty otherwise.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string StatusDetail { get; set; }

        /// <summary>
        /// The callback URL to enter in your Meta app's WhatsApp webhook settings. Empty (`""`) when this deployment has no public origin configured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_callback_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WebhookCallbackUrl { get; set; }

        /// <summary>
        /// The verify token to enter next to the callback URL in your Meta app's webhook settings. Not a secret of the platform: it is the handshake value Meta sends back.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_verify_token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WebhookVerifyToken { get; set; }

        /// <summary>
        /// When Meta's webhook handshake last succeeded. `null` until you have entered the callback URL and verify token in Meta and Meta has verified them; calls cannot reach your agent before that.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_verified_at")]
        public global::System.DateTime? WebhookVerifiedAt { get; set; }

        /// <summary>
        /// The account's connected numbers, newest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_numbers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.PublicPhoneNumberEntity> PhoneNumbers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsWhatsappAccountsCreateResponse" /> class.
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="workspaceId"></param>
        /// <param name="wabaId">
        /// Id of the WhatsApp Business Account at Meta.
        /// </param>
        /// <param name="metaAppId">
        /// Id of the Meta app the account was connected with.
        /// </param>
        /// <param name="displayName">
        /// The business's verified name at Meta; empty if Meta has none.
        /// </param>
        /// <param name="status">
        /// `error` means the credentials stopped working (for example the access token was revoked); `status_detail` says why. Connecting another number of the same WABA with fresh credentials brings it back to `active`.
        /// </param>
        /// <param name="statusDetail">
        /// Why the account is in `error`; empty otherwise.
        /// </param>
        /// <param name="webhookCallbackUrl">
        /// The callback URL to enter in your Meta app's WhatsApp webhook settings. Empty (`""`) when this deployment has no public origin configured.
        /// </param>
        /// <param name="webhookVerifyToken">
        /// The verify token to enter next to the callback URL in your Meta app's webhook settings. Not a secret of the platform: it is the handshake value Meta sends back.
        /// </param>
        /// <param name="phoneNumbers">
        /// The account's connected numbers, newest first.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="webhookVerifiedAt">
        /// When Meta's webhook handshake last succeeded. `null` until you have entered the callback URL and verify token in Meta and Meta has verified them; calls cannot reach your agent before that.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsWhatsappAccountsCreateResponse(
            string accountId,
            string workspaceId,
            string wabaId,
            string metaAppId,
            string displayName,
            global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus status,
            string statusDetail,
            string webhookCallbackUrl,
            string webhookVerifyToken,
            global::System.Collections.Generic.IList<global::FishAudio.PublicPhoneNumberEntity> phoneNumbers,
            global::System.DateTime createdAt,
            global::System.DateTime? webhookVerifiedAt)
        {
            this.AccountId = accountId ?? throw new global::System.ArgumentNullException(nameof(accountId));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.WabaId = wabaId ?? throw new global::System.ArgumentNullException(nameof(wabaId));
            this.MetaAppId = metaAppId ?? throw new global::System.ArgumentNullException(nameof(metaAppId));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Status = status;
            this.StatusDetail = statusDetail ?? throw new global::System.ArgumentNullException(nameof(statusDetail));
            this.WebhookCallbackUrl = webhookCallbackUrl ?? throw new global::System.ArgumentNullException(nameof(webhookCallbackUrl));
            this.WebhookVerifyToken = webhookVerifyToken ?? throw new global::System.ArgumentNullException(nameof(webhookVerifyToken));
            this.WebhookVerifiedAt = webhookVerifiedAt;
            this.PhoneNumbers = phoneNumbers ?? throw new global::System.ArgumentNullException(nameof(phoneNumbers));
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsWhatsappAccountsCreateResponse" /> class.
        /// </summary>
        public AgentsWhatsappAccountsCreateResponse()
        {
        }

    }
}