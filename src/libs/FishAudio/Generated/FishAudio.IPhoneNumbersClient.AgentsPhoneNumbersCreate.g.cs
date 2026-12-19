#nullable enable

namespace FishAudio
{
    public partial interface IPhoneNumbersClient
    {
        /// <summary>
        /// Purchase or Import Phone Number<br/>
        /// `provider` discriminates two variants. `twilio` buys a number from the<br/>
        /// managed inventory: it lands in your default workspace, any `agent_id` you<br/>
        /// bind must live there too, and its monthly fee is paid in advance. A whole<br/>
        /// month is charged before anything is bought (402 costs you nothing). From<br/>
        /// the next calendar month on the fee is charged on the 1st (UTC), the first<br/>
        /// time only for the part of that month the purchase has not paid. `sip`<br/>
        /// imports a number you already own at your carrier: point your trunk's<br/>
        /// origination at our SIP host, provide inbound authentication (digest<br/>
        /// and/or source CIDRs) and optionally a termination host so the number can<br/>
        /// place calls; nothing is rented and there is no monthly fee. Either way,<br/>
        /// 409 means the number is already on the platform, and 502 means the<br/>
        /// provider or trunk provisioning refused. Nothing is charged and no number<br/>
        /// is added, so pick another number or correct the trunk settings and try<br/>
        /// again. If the provider did not answer, the number can stay in `error`<br/>
        /// with `status_reason` `provisioning_failed`, and releasing it cleans up.<br/>
        /// 403 with<br/>
        /// `reason: phone_number_limit_reached` means your team already holds as<br/>
        /// many numbers as it may. An account that has never added credit holds one.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsPhoneNumbersCreateResponse> AgentsPhoneNumbersCreateAsync(

            global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload> request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Purchase or Import Phone Number<br/>
        /// `provider` discriminates two variants. `twilio` buys a number from the<br/>
        /// managed inventory: it lands in your default workspace, any `agent_id` you<br/>
        /// bind must live there too, and its monthly fee is paid in advance. A whole<br/>
        /// month is charged before anything is bought (402 costs you nothing). From<br/>
        /// the next calendar month on the fee is charged on the 1st (UTC), the first<br/>
        /// time only for the part of that month the purchase has not paid. `sip`<br/>
        /// imports a number you already own at your carrier: point your trunk's<br/>
        /// origination at our SIP host, provide inbound authentication (digest<br/>
        /// and/or source CIDRs) and optionally a termination host so the number can<br/>
        /// place calls; nothing is rented and there is no monthly fee. Either way,<br/>
        /// 409 means the number is already on the platform, and 502 means the<br/>
        /// provider or trunk provisioning refused. Nothing is charged and no number<br/>
        /// is added, so pick another number or correct the trunk settings and try<br/>
        /// again. If the provider did not answer, the number can stay in `error`<br/>
        /// with `status_reason` `provisioning_failed`, and releasing it cleans up.<br/>
        /// 403 with<br/>
        /// `reason: phone_number_limit_reached` means your team already holds as<br/>
        /// many numbers as it may. An account that has never added credit holds one.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsPhoneNumbersCreateResponse>> AgentsPhoneNumbersCreateAsResponseAsync(

            global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload> request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Purchase or Import Phone Number<br/>
        /// `provider` discriminates two variants. `twilio` buys a number from the<br/>
        /// managed inventory: it lands in your default workspace, any `agent_id` you<br/>
        /// bind must live there too, and its monthly fee is paid in advance. A whole<br/>
        /// month is charged before anything is bought (402 costs you nothing). From<br/>
        /// the next calendar month on the fee is charged on the 1st (UTC), the first<br/>
        /// time only for the part of that month the purchase has not paid. `sip`<br/>
        /// imports a number you already own at your carrier: point your trunk's<br/>
        /// origination at our SIP host, provide inbound authentication (digest<br/>
        /// and/or source CIDRs) and optionally a termination host so the number can<br/>
        /// place calls; nothing is rented and there is no monthly fee. Either way,<br/>
        /// 409 means the number is already on the platform, and 502 means the<br/>
        /// provider or trunk provisioning refused. Nothing is charged and no number<br/>
        /// is added, so pick another number or correct the trunk settings and try<br/>
        /// again. If the provider did not answer, the number can stay in `error`<br/>
        /// with `status_reason` `provisioning_failed`, and releasing it cleans up.<br/>
        /// 403 with<br/>
        /// `reason: phone_number_limit_reached` means your team already holds as<br/>
        /// many numbers as it may. An account that has never added credit holds one.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsPhoneNumbersCreateResponse> AgentsPhoneNumbersCreateAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}