#nullable enable

namespace FishAudio
{
    public partial interface IPhoneNumbersClient
    {
        /// <summary>
        /// List WhatsApp Accounts<br/>
        /// The WhatsApp accounts of your team across all its workspaces, newest<br/>
        /// first, each with its connected numbers. Disconnected accounts are not<br/>
        /// listed. The list is not paginated. `webhook_callback_url` is repeated at<br/>
        /// the top level and on every account.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsWhatsappAccountsListResponse> AgentsWhatsappAccountsListAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List WhatsApp Accounts<br/>
        /// The WhatsApp accounts of your team across all its workspaces, newest<br/>
        /// first, each with its connected numbers. Disconnected accounts are not<br/>
        /// listed. The list is not paginated. `webhook_callback_url` is repeated at<br/>
        /// the top level and on every account.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsWhatsappAccountsListResponse>> AgentsWhatsappAccountsListAsResponseAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}