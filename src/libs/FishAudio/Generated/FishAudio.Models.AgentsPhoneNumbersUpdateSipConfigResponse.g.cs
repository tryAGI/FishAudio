
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsPhoneNumbersUpdateSipConfigResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PhoneNumberId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        /// E.164, e.g. +14155550123.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PhoneNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseProviderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Inbound calls route to this agent; unbound numbers ring busy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// Managed `twilio` numbers: the caller ID a transfer target sees, on cold and warm transfers alike. `agent_number` shows this number, `original_caller` shows the caller's own number (a warm transfer falls back to this number when the caller withholds theirs). `null` for imported `sip` numbers, whose carrier decides.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_caller_id")]
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId? TransferCallerId { get; set; }

        /// <summary>
        /// Deprecated, read `transfer_caller_id`. True when it is `original_caller`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cold_transfer_use_original_caller")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? ColdTransferUseOriginalCaller { get; set; }

        /// <summary>
        /// Deprecated, read `caller_id_sync_status`. Whether the carrier has confirmed the original caller policy for cold transfers, `null` while unknown.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cold_transfer_use_original_caller_effective")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? ColdTransferUseOriginalCallerEffective { get; set; }

        /// <summary>
        /// `synced` once the carrier confirmed the policy, `pending` while it is being applied, `error` when the last attempt failed (send `retry_caller_id_sync`), `carrier_managed` for imported `sip` numbers.<br/>
        /// Default Value: carrier_managed
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("caller_id_sync_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatusJsonConverter))]
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus? CallerIdSyncStatus { get; set; }

        /// <summary>
        /// Why the last synchronization failed; empty otherwise.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("caller_id_sync_error")]
        public string? CallerIdSyncError { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus Status { get; set; }

        /// <summary>
        /// Why the number is in `error`, `null` in every other status. `out_of_credit` means the API credit balance could not pay the number's monthly fee, so the number is suspended and refuses calls. Top up API credit and it resumes by itself. A number left unpaid for 30 days is released, see `unpaid_release_at`. The team's owner and admins get an email when the number is suspended, a week before its release, and once it was released. `provisioning_failed` means buying or importing the number did not finish and it cannot take calls. Release it, then buy or import the number again. `released_by_carrier` means the carrier took the number back, so it can no longer place or take calls, and its monthly fee has stopped. Release it and buy another number. More values may be added, so treat an unknown one as a generic error.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_reason")]
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason? StatusReason { get; set; }

        /// <summary>
        /// When the number is released if its fee is still unpaid, set while `status_reason` is `out_of_credit`. The first daily check after this time releases it. `null` for every other number.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unpaid_release_at")]
        public global::System.DateTime? UnpaidReleaseAt { get; set; }

        /// <summary>
        /// What failed when status is `error`; empty otherwise.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_detail")]
        public string? StatusDetail { get; set; }

        /// <summary>
        /// Whether the number can place calls (outbound and warm-transfer consult legs): managed `twilio` always, imported `sip` only when a termination was configured.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supports_outbound")]
        public bool? SupportsOutbound { get; set; }

        /// <summary>
        /// Imported `sip` numbers: the customer trunk's termination host.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("termination_uri")]
        public string? TerminationUri { get; set; }

        /// <summary>
        /// Imported `sip` numbers: the inbound digest username. Passwords are never echoed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inbound_auth_username")]
        public string? InboundAuthUsername { get; set; }

        /// <summary>
        /// Imported `sip` numbers: allowed source IPs/CIDRs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inbound_allowed_addresses")]
        public global::System.Collections.Generic.IList<string>? InboundAllowedAddresses { get; set; }

        /// <summary>
        /// Imported `sip` numbers: termination transport.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("termination_transport")]
        public string? TerminationTransport { get; set; }

        /// <summary>
        /// Imported `sip` numbers: the termination digest username. Passwords are never echoed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("termination_auth_username")]
        public string? TerminationAuthUsername { get; set; }

        /// <summary>
        /// Imported `sip` numbers: custom SIP headers added to every outbound INVITE through the termination.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("termination_headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? TerminationHeaders { get; set; }

        /// <summary>
        /// `whatsapp` numbers: the phone number id at Meta (the one in the Meta app's WhatsApp settings). `null` for every other provider.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("whatsapp_phone_number_id")]
        public string? WhatsappPhoneNumberId { get; set; }

        /// <summary>
        /// `whatsapp` numbers: id of the WhatsApp account (WABA connection) this number belongs to. `null` for every other provider.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("whatsapp_account_id")]
        public string? WhatsappAccountId { get; set; }

        /// <summary>
        /// `whatsapp` numbers: the four switches, all keys always present (a key never set reads as its default: calling, messaging and typing indicator on, audio reply off). Change them with `PATCH /v1/agent/phone-numbers/{phone_number_id}`. `null` for every other provider.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("whatsapp_settings")]
        public global::FishAudio.PublicWhatsAppSettings? WhatsappSettings { get; set; }

        /// <summary>
        /// Imported `sip` numbers: point your trunk's origination (inbound calls) at this address. `null` for other numbers.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sip_origination_uri")]
        public string? SipOriginationUri { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsPhoneNumbersUpdateSipConfigResponse" /> class.
        /// </summary>
        /// <param name="phoneNumberId"></param>
        /// <param name="workspaceId"></param>
        /// <param name="phoneNumber">
        /// E.164, e.g. +14155550123.
        /// </param>
        /// <param name="provider"></param>
        /// <param name="status"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="label"></param>
        /// <param name="agentId">
        /// Inbound calls route to this agent; unbound numbers ring busy.
        /// </param>
        /// <param name="transferCallerId">
        /// Managed `twilio` numbers: the caller ID a transfer target sees, on cold and warm transfers alike. `agent_number` shows this number, `original_caller` shows the caller's own number (a warm transfer falls back to this number when the caller withholds theirs). `null` for imported `sip` numbers, whose carrier decides.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callerIdSyncStatus">
        /// `synced` once the carrier confirmed the policy, `pending` while it is being applied, `error` when the last attempt failed (send `retry_caller_id_sync`), `carrier_managed` for imported `sip` numbers.<br/>
        /// Default Value: carrier_managed
        /// </param>
        /// <param name="callerIdSyncError">
        /// Why the last synchronization failed; empty otherwise.
        /// </param>
        /// <param name="statusReason">
        /// Why the number is in `error`, `null` in every other status. `out_of_credit` means the API credit balance could not pay the number's monthly fee, so the number is suspended and refuses calls. Top up API credit and it resumes by itself. A number left unpaid for 30 days is released, see `unpaid_release_at`. The team's owner and admins get an email when the number is suspended, a week before its release, and once it was released. `provisioning_failed` means buying or importing the number did not finish and it cannot take calls. Release it, then buy or import the number again. `released_by_carrier` means the carrier took the number back, so it can no longer place or take calls, and its monthly fee has stopped. Release it and buy another number. More values may be added, so treat an unknown one as a generic error.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="unpaidReleaseAt">
        /// When the number is released if its fee is still unpaid, set while `status_reason` is `out_of_credit`. The first daily check after this time releases it. `null` for every other number.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="statusDetail">
        /// What failed when status is `error`; empty otherwise.
        /// </param>
        /// <param name="supportsOutbound">
        /// Whether the number can place calls (outbound and warm-transfer consult legs): managed `twilio` always, imported `sip` only when a termination was configured.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="terminationUri">
        /// Imported `sip` numbers: the customer trunk's termination host.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="inboundAuthUsername">
        /// Imported `sip` numbers: the inbound digest username. Passwords are never echoed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="inboundAllowedAddresses">
        /// Imported `sip` numbers: allowed source IPs/CIDRs.
        /// </param>
        /// <param name="terminationTransport">
        /// Imported `sip` numbers: termination transport.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="terminationAuthUsername">
        /// Imported `sip` numbers: the termination digest username. Passwords are never echoed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="terminationHeaders">
        /// Imported `sip` numbers: custom SIP headers added to every outbound INVITE through the termination.
        /// </param>
        /// <param name="whatsappPhoneNumberId">
        /// `whatsapp` numbers: the phone number id at Meta (the one in the Meta app's WhatsApp settings). `null` for every other provider.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="whatsappAccountId">
        /// `whatsapp` numbers: id of the WhatsApp account (WABA connection) this number belongs to. `null` for every other provider.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="whatsappSettings">
        /// `whatsapp` numbers: the four switches, all keys always present (a key never set reads as its default: calling, messaging and typing indicator on, audio reply off). Change them with `PATCH /v1/agent/phone-numbers/{phone_number_id}`. `null` for every other provider.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sipOriginationUri">
        /// Imported `sip` numbers: point your trunk's origination (inbound calls) at this address. `null` for other numbers.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsPhoneNumbersUpdateSipConfigResponse(
            string phoneNumberId,
            string workspaceId,
            string phoneNumber,
            global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider provider,
            global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus status,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? label,
            string? agentId,
            global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId? transferCallerId,
            global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus? callerIdSyncStatus,
            string? callerIdSyncError,
            global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason? statusReason,
            global::System.DateTime? unpaidReleaseAt,
            string? statusDetail,
            bool? supportsOutbound,
            string? terminationUri,
            string? inboundAuthUsername,
            global::System.Collections.Generic.IList<string>? inboundAllowedAddresses,
            string? terminationTransport,
            string? terminationAuthUsername,
            global::System.Collections.Generic.Dictionary<string, string>? terminationHeaders,
            string? whatsappPhoneNumberId,
            string? whatsappAccountId,
            global::FishAudio.PublicWhatsAppSettings? whatsappSettings,
            string? sipOriginationUri)
        {
            this.PhoneNumberId = phoneNumberId ?? throw new global::System.ArgumentNullException(nameof(phoneNumberId));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.PhoneNumber = phoneNumber ?? throw new global::System.ArgumentNullException(nameof(phoneNumber));
            this.Provider = provider;
            this.Label = label;
            this.AgentId = agentId;
            this.TransferCallerId = transferCallerId;
            this.CallerIdSyncStatus = callerIdSyncStatus;
            this.CallerIdSyncError = callerIdSyncError;
            this.Status = status;
            this.StatusReason = statusReason;
            this.UnpaidReleaseAt = unpaidReleaseAt;
            this.StatusDetail = statusDetail;
            this.SupportsOutbound = supportsOutbound;
            this.TerminationUri = terminationUri;
            this.InboundAuthUsername = inboundAuthUsername;
            this.InboundAllowedAddresses = inboundAllowedAddresses;
            this.TerminationTransport = terminationTransport;
            this.TerminationAuthUsername = terminationAuthUsername;
            this.TerminationHeaders = terminationHeaders;
            this.WhatsappPhoneNumberId = whatsappPhoneNumberId;
            this.WhatsappAccountId = whatsappAccountId;
            this.WhatsappSettings = whatsappSettings;
            this.SipOriginationUri = sipOriginationUri;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsPhoneNumbersUpdateSipConfigResponse" /> class.
        /// </summary>
        public AgentsPhoneNumbersUpdateSipConfigResponse()
        {
        }

    }
}