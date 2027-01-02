#nullable enable

namespace FishAudio
{
    public partial interface IPhoneNumbersClient
    {
        /// <summary>
        /// Disconnect WhatsApp Account<br/>
        /// Disconnect a WhatsApp account: every number under it is released at once<br/>
        /// and the account is revoked (its WABA subscription is cancelled and both<br/>
        /// stored secrets are erased). This cannot be undone: to use the numbers<br/>
        /// again, connect them anew. The account and its numbers disappear from this<br/>
        /// API immediately. 404 for an account that does not exist, belongs to<br/>
        /// another team, or was already disconnected.
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task AgentsWhatsappAccountsDeleteAsync(
            string accountId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Disconnect WhatsApp Account<br/>
        /// Disconnect a WhatsApp account: every number under it is released at once<br/>
        /// and the account is revoked (its WABA subscription is cancelled and both<br/>
        /// stored secrets are erased). This cannot be undone: to use the numbers<br/>
        /// again, connect them anew. The account and its numbers disappear from this<br/>
        /// API immediately. 404 for an account that does not exist, belongs to<br/>
        /// another team, or was already disconnected.
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse> AgentsWhatsappAccountsDeleteAsResponseAsync(
            string accountId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}