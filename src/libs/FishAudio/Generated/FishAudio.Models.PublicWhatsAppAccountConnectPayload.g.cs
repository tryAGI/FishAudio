
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicWhatsAppAccountConnectPayload
    {
        /// <summary>
        /// Id of your Meta app (the one whose webhook you will configure).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("app_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AppId { get; set; }

        /// <summary>
        /// Secret of your Meta app. Write-only: stored encrypted, used to verify Meta's webhook signatures, never returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("app_secret")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AppSecret { get; set; }

        /// <summary>
        /// Id of the WhatsApp Business Account (WABA) the number belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("waba_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WabaId { get; set; }

        /// <summary>
        /// Meta's id of the phone number to connect.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PhoneNumberId { get; set; }

        /// <summary>
        /// System User access token issued for your Meta app, with the `whatsapp_business_management` and `whatsapp_business_messaging` permissions. Write-only: stored encrypted, never returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AccessToken { get; set; }

        /// <summary>
        /// Label of the number. Defaults to the verified business name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Agent to bind to the number. It must live in your default workspace, where the account is created.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// Six-digit two-step verification PIN. Send it only when the number still needs to be registered for the Cloud API.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pin")]
        public string? Pin { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicWhatsAppAccountConnectPayload" /> class.
        /// </summary>
        /// <param name="appId">
        /// Id of your Meta app (the one whose webhook you will configure).
        /// </param>
        /// <param name="appSecret">
        /// Secret of your Meta app. Write-only: stored encrypted, used to verify Meta's webhook signatures, never returned.
        /// </param>
        /// <param name="wabaId">
        /// Id of the WhatsApp Business Account (WABA) the number belongs to.
        /// </param>
        /// <param name="phoneNumberId">
        /// Meta's id of the phone number to connect.
        /// </param>
        /// <param name="accessToken">
        /// System User access token issued for your Meta app, with the `whatsapp_business_management` and `whatsapp_business_messaging` permissions. Write-only: stored encrypted, never returned.
        /// </param>
        /// <param name="label">
        /// Label of the number. Defaults to the verified business name.
        /// </param>
        /// <param name="agentId">
        /// Agent to bind to the number. It must live in your default workspace, where the account is created.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="pin">
        /// Six-digit two-step verification PIN. Send it only when the number still needs to be registered for the Cloud API.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicWhatsAppAccountConnectPayload(
            string appId,
            string appSecret,
            string wabaId,
            string phoneNumberId,
            string accessToken,
            string? label,
            string? agentId,
            string? pin)
        {
            this.AppId = appId ?? throw new global::System.ArgumentNullException(nameof(appId));
            this.AppSecret = appSecret ?? throw new global::System.ArgumentNullException(nameof(appSecret));
            this.WabaId = wabaId ?? throw new global::System.ArgumentNullException(nameof(wabaId));
            this.PhoneNumberId = phoneNumberId ?? throw new global::System.ArgumentNullException(nameof(phoneNumberId));
            this.AccessToken = accessToken ?? throw new global::System.ArgumentNullException(nameof(accessToken));
            this.Label = label;
            this.AgentId = agentId;
            this.Pin = pin;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicWhatsAppAccountConnectPayload" /> class.
        /// </summary>
        public PublicWhatsAppAccountConnectPayload()
        {
        }

    }
}