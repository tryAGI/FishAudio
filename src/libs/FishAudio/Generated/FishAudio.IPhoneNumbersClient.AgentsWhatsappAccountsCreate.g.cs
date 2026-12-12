#nullable enable

namespace FishAudio
{
    public partial interface IPhoneNumbersClient
    {
        /// <summary>
        /// Connect WhatsApp Number<br/>
        /// Connect one WhatsApp Business number through your own Meta app. The number<br/>
        /// and its account are created in your default workspace, and any `agent_id`<br/>
        /// you bind must live there too. Fish checks that the access token belongs to<br/>
        /// your app and carries both WhatsApp permissions, reads the number from<br/>
        /// Meta, subscribes your app to the WABA's webhooks and turns calling on. If<br/>
        /// Meta refuses to turn calling on (for example before Business<br/>
        /// Verification), the number is still connected with `calling_enabled: false`<br/>
        /// and the reason in its `status_detail`. A second number of the same WABA<br/>
        /// joins the existing account and replaces its stored credentials with the<br/>
        /// ones you send.<br/>
        /// The response is the account with its numbers. To finish, enter its<br/>
        /// `webhook_callback_url` and `webhook_verify_token` in your Meta app's<br/>
        /// WhatsApp webhook settings; once Meta has verified them,<br/>
        /// `webhook_verified_at` becomes non-null (poll<br/>
        /// `GET /v1/agent/whatsapp-accounts/{account_id}`). `app_secret` and<br/>
        /// `access_token` are write-only and never returned.<br/>
        /// Errors: 422 when the credentials are wrong (the app secret, a token that<br/>
        /// belongs to another app, a missing WhatsApp permission or an expired token;<br/>
        /// the message carries Meta's reason, never the token); 409 when the number is<br/>
        /// already connected to the platform or the WABA is connected in another<br/>
        /// workspace; 403 with `reason: phone_number_limit_reached` when your team<br/>
        /// holds as many numbers as it may; 404 when `agent_id` is not an agent of<br/>
        /// your default workspace; 502 when Meta cannot be reached, times out or<br/>
        /// fails (also while it checks your credentials, so nothing is known about<br/>
        /// them: retry later), or refuses a later step. Nothing is stored on any of<br/>
        /// them.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsWhatsappAccountsCreateResponse> AgentsWhatsappAccountsCreateAsync(

            global::FishAudio.PublicWhatsAppAccountConnectPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Connect WhatsApp Number<br/>
        /// Connect one WhatsApp Business number through your own Meta app. The number<br/>
        /// and its account are created in your default workspace, and any `agent_id`<br/>
        /// you bind must live there too. Fish checks that the access token belongs to<br/>
        /// your app and carries both WhatsApp permissions, reads the number from<br/>
        /// Meta, subscribes your app to the WABA's webhooks and turns calling on. If<br/>
        /// Meta refuses to turn calling on (for example before Business<br/>
        /// Verification), the number is still connected with `calling_enabled: false`<br/>
        /// and the reason in its `status_detail`. A second number of the same WABA<br/>
        /// joins the existing account and replaces its stored credentials with the<br/>
        /// ones you send.<br/>
        /// The response is the account with its numbers. To finish, enter its<br/>
        /// `webhook_callback_url` and `webhook_verify_token` in your Meta app's<br/>
        /// WhatsApp webhook settings; once Meta has verified them,<br/>
        /// `webhook_verified_at` becomes non-null (poll<br/>
        /// `GET /v1/agent/whatsapp-accounts/{account_id}`). `app_secret` and<br/>
        /// `access_token` are write-only and never returned.<br/>
        /// Errors: 422 when the credentials are wrong (the app secret, a token that<br/>
        /// belongs to another app, a missing WhatsApp permission or an expired token;<br/>
        /// the message carries Meta's reason, never the token); 409 when the number is<br/>
        /// already connected to the platform or the WABA is connected in another<br/>
        /// workspace; 403 with `reason: phone_number_limit_reached` when your team<br/>
        /// holds as many numbers as it may; 404 when `agent_id` is not an agent of<br/>
        /// your default workspace; 502 when Meta cannot be reached, times out or<br/>
        /// fails (also while it checks your credentials, so nothing is known about<br/>
        /// them: retry later), or refuses a later step. Nothing is stored on any of<br/>
        /// them.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsWhatsappAccountsCreateResponse>> AgentsWhatsappAccountsCreateAsResponseAsync(

            global::FishAudio.PublicWhatsAppAccountConnectPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Connect WhatsApp Number<br/>
        /// Connect one WhatsApp Business number through your own Meta app. The number<br/>
        /// and its account are created in your default workspace, and any `agent_id`<br/>
        /// you bind must live there too. Fish checks that the access token belongs to<br/>
        /// your app and carries both WhatsApp permissions, reads the number from<br/>
        /// Meta, subscribes your app to the WABA's webhooks and turns calling on. If<br/>
        /// Meta refuses to turn calling on (for example before Business<br/>
        /// Verification), the number is still connected with `calling_enabled: false`<br/>
        /// and the reason in its `status_detail`. A second number of the same WABA<br/>
        /// joins the existing account and replaces its stored credentials with the<br/>
        /// ones you send.<br/>
        /// The response is the account with its numbers. To finish, enter its<br/>
        /// `webhook_callback_url` and `webhook_verify_token` in your Meta app's<br/>
        /// WhatsApp webhook settings; once Meta has verified them,<br/>
        /// `webhook_verified_at` becomes non-null (poll<br/>
        /// `GET /v1/agent/whatsapp-accounts/{account_id}`). `app_secret` and<br/>
        /// `access_token` are write-only and never returned.<br/>
        /// Errors: 422 when the credentials are wrong (the app secret, a token that<br/>
        /// belongs to another app, a missing WhatsApp permission or an expired token;<br/>
        /// the message carries Meta's reason, never the token); 409 when the number is<br/>
        /// already connected to the platform or the WABA is connected in another<br/>
        /// workspace; 403 with `reason: phone_number_limit_reached` when your team<br/>
        /// holds as many numbers as it may; 404 when `agent_id` is not an agent of<br/>
        /// your default workspace; 502 when Meta cannot be reached, times out or<br/>
        /// fails (also while it checks your credentials, so nothing is known about<br/>
        /// them: retry later), or refuses a later step. Nothing is stored on any of<br/>
        /// them.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsWhatsappAccountsCreateResponse> AgentsWhatsappAccountsCreateAsync(
            string appId,
            string appSecret,
            string wabaId,
            string phoneNumberId,
            string accessToken,
            string? label = default,
            string? agentId = default,
            string? pin = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}