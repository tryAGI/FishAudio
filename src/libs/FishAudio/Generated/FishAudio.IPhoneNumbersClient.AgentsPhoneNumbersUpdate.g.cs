#nullable enable

namespace FishAudio
{
    public partial interface IPhoneNumbersClient
    {
        /// <summary>
        /// Update Phone Number<br/>
        /// Change the label and/or repoint the number at another agent — the<br/>
        /// deployment-pipeline move (rebind from the staging agent to the production<br/>
        /// one). Send `agent_id: null` to unbind; unbound numbers ring busy. The<br/>
        /// agent must live in the number's workspace. Rebinding is a routing-table<br/>
        /// update resolved on the next inbound call; nothing about the number itself<br/>
        /// is reprovisioned.<br/>
        /// Managed `twilio` numbers also accept `transfer_caller_id`, which picks<br/>
        /// the number a transfer target sees (cold and warm alike), and<br/>
        /// `retry_caller_id_sync` to re-apply it after a failed synchronization. Read<br/>
        /// `caller_id_sync_status` on the response. Imported `sip` numbers return 409<br/>
        /// for either field because their carrier owns the setting.<br/>
        /// Every field here is a number setting, not agent config: changes apply<br/>
        /// from the next call without publishing, and publishing or rolling back the<br/>
        /// agent never changes them. Cold-transfer caller ID applies once<br/>
        /// `caller_id_sync_status` is `synced`.<br/>
        /// `whatsapp` numbers also accept `whatsapp_settings`, a partial object of<br/>
        /// the four switches: `calling_enabled`, `messaging_enabled`,<br/>
        /// `audio_reply_enabled` and `typing_indicator_enabled`. A key you send<br/>
        /// changes, a key you omit or send as `null` stays, and the field itself<br/>
        /// cannot be `null`. Changing `calling_enabled` is also applied at Meta: 409<br/>
        /// while the WhatsApp account is not `active`, 502 when Meta refuses or<br/>
        /// cannot be reached. Other number types return 409 for `whatsapp_settings`,<br/>
        /// and an unknown key returns 422. When one request carries the switches and<br/>
        /// `label` or `agent_id`, everything is checked first and the switches are<br/>
        /// applied before the label and binding, so a failure at Meta leaves all of<br/>
        /// them unchanged.
        /// </summary>
        /// <param name="phoneNumberId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsPhoneNumbersUpdateResponse> AgentsPhoneNumbersUpdateAsync(
            string phoneNumberId,

            global::FishAudio.PublicPhoneNumberUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Phone Number<br/>
        /// Change the label and/or repoint the number at another agent — the<br/>
        /// deployment-pipeline move (rebind from the staging agent to the production<br/>
        /// one). Send `agent_id: null` to unbind; unbound numbers ring busy. The<br/>
        /// agent must live in the number's workspace. Rebinding is a routing-table<br/>
        /// update resolved on the next inbound call; nothing about the number itself<br/>
        /// is reprovisioned.<br/>
        /// Managed `twilio` numbers also accept `transfer_caller_id`, which picks<br/>
        /// the number a transfer target sees (cold and warm alike), and<br/>
        /// `retry_caller_id_sync` to re-apply it after a failed synchronization. Read<br/>
        /// `caller_id_sync_status` on the response. Imported `sip` numbers return 409<br/>
        /// for either field because their carrier owns the setting.<br/>
        /// Every field here is a number setting, not agent config: changes apply<br/>
        /// from the next call without publishing, and publishing or rolling back the<br/>
        /// agent never changes them. Cold-transfer caller ID applies once<br/>
        /// `caller_id_sync_status` is `synced`.<br/>
        /// `whatsapp` numbers also accept `whatsapp_settings`, a partial object of<br/>
        /// the four switches: `calling_enabled`, `messaging_enabled`,<br/>
        /// `audio_reply_enabled` and `typing_indicator_enabled`. A key you send<br/>
        /// changes, a key you omit or send as `null` stays, and the field itself<br/>
        /// cannot be `null`. Changing `calling_enabled` is also applied at Meta: 409<br/>
        /// while the WhatsApp account is not `active`, 502 when Meta refuses or<br/>
        /// cannot be reached. Other number types return 409 for `whatsapp_settings`,<br/>
        /// and an unknown key returns 422. When one request carries the switches and<br/>
        /// `label` or `agent_id`, everything is checked first and the switches are<br/>
        /// applied before the label and binding, so a failure at Meta leaves all of<br/>
        /// them unchanged.
        /// </summary>
        /// <param name="phoneNumberId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsPhoneNumbersUpdateResponse>> AgentsPhoneNumbersUpdateAsResponseAsync(
            string phoneNumberId,

            global::FishAudio.PublicPhoneNumberUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Phone Number<br/>
        /// Change the label and/or repoint the number at another agent — the<br/>
        /// deployment-pipeline move (rebind from the staging agent to the production<br/>
        /// one). Send `agent_id: null` to unbind; unbound numbers ring busy. The<br/>
        /// agent must live in the number's workspace. Rebinding is a routing-table<br/>
        /// update resolved on the next inbound call; nothing about the number itself<br/>
        /// is reprovisioned.<br/>
        /// Managed `twilio` numbers also accept `transfer_caller_id`, which picks<br/>
        /// the number a transfer target sees (cold and warm alike), and<br/>
        /// `retry_caller_id_sync` to re-apply it after a failed synchronization. Read<br/>
        /// `caller_id_sync_status` on the response. Imported `sip` numbers return 409<br/>
        /// for either field because their carrier owns the setting.<br/>
        /// Every field here is a number setting, not agent config: changes apply<br/>
        /// from the next call without publishing, and publishing or rolling back the<br/>
        /// agent never changes them. Cold-transfer caller ID applies once<br/>
        /// `caller_id_sync_status` is `synced`.<br/>
        /// `whatsapp` numbers also accept `whatsapp_settings`, a partial object of<br/>
        /// the four switches: `calling_enabled`, `messaging_enabled`,<br/>
        /// `audio_reply_enabled` and `typing_indicator_enabled`. A key you send<br/>
        /// changes, a key you omit or send as `null` stays, and the field itself<br/>
        /// cannot be `null`. Changing `calling_enabled` is also applied at Meta: 409<br/>
        /// while the WhatsApp account is not `active`, 502 when Meta refuses or<br/>
        /// cannot be reached. Other number types return 409 for `whatsapp_settings`,<br/>
        /// and an unknown key returns 422. When one request carries the switches and<br/>
        /// `label` or `agent_id`, everything is checked first and the switches are<br/>
        /// applied before the label and binding, so a failure at Meta leaves all of<br/>
        /// them unchanged.
        /// </summary>
        /// <param name="phoneNumberId"></param>
        /// <param name="label">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentId">
        /// Agent that answers this number's inbound calls. Explicit null unbinds; omit the field to keep the current binding.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="transferCallerId">
        /// Managed `twilio` numbers only: the caller ID a transfer target sees, `agent_number` (this number) or `original_caller` (the caller's own number). Applies to cold and warm transfers. It is a number setting, not agent config: no publish is needed and agent rollbacks leave it alone. Warm transfers follow it from the next call, cold transfers once `caller_id_sync_status` is `synced`. The deprecated boolean `cold_transfer_use_original_caller` is still accepted in its place.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="retryCallerIdSync">
        /// Re-apply the current caller ID policy after a failed synchronization.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="whatsappSettings">
        /// `whatsapp` numbers only: a partial object of switches (`calling_enabled`, `messaging_enabled`, `audio_reply_enabled`, `typing_indicator_enabled`). Keys you send change, keys you omit or send as `null` stay. Turning calling on or off is also applied at Meta. The field itself cannot be `null`; omit it to change no switch.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsPhoneNumbersUpdateResponse> AgentsPhoneNumbersUpdateAsync(
            string phoneNumberId,
            string? label = default,
            string? agentId = default,
            global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId? transferCallerId = default,
            bool? retryCallerIdSync = default,
            global::FishAudio.PublicWhatsAppSettingsPayload? whatsappSettings = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}