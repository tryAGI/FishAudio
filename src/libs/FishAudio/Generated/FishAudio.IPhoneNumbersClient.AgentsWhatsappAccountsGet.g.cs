#nullable enable

namespace FishAudio
{
    public partial interface IPhoneNumbersClient
    {
        /// <summary>
        /// Get WhatsApp Account<br/>
        /// Fetch one WhatsApp account with its connected numbers. Poll it after<br/>
        /// connecting to watch `webhook_verified_at`: it turns from `null` to a<br/>
        /// timestamp once Meta has verified the callback URL and verify token you<br/>
        /// entered in your Meta app's webhook settings. 404 for an account that does<br/>
        /// not exist, belongs to another team, or was disconnected.
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsWhatsappAccountsGetResponse> AgentsWhatsappAccountsGetAsync(
            string accountId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get WhatsApp Account<br/>
        /// Fetch one WhatsApp account with its connected numbers. Poll it after<br/>
        /// connecting to watch `webhook_verified_at`: it turns from `null` to a<br/>
        /// timestamp once Meta has verified the callback URL and verify token you<br/>
        /// entered in your Meta app's webhook settings. 404 for an account that does<br/>
        /// not exist, belongs to another team, or was disconnected.
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsWhatsappAccountsGetResponse>> AgentsWhatsappAccountsGetAsResponseAsync(
            string accountId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}