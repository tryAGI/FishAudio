#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Remove Contact<br/>
        /// Place no more calls to a contact. A contact whose call is in<br/>
        /// progress is removed when that call ends.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="contactId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAgentCampaignsByCampaignIdContactsByContactIdAsync(
            string campaignId,
            string contactId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove Contact<br/>
        /// Place no more calls to a contact. A contact whose call is in<br/>
        /// progress is removed when that call ends.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="contactId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse> DeleteAgentCampaignsByCampaignIdContactsByContactIdAsResponseAsync(
            string campaignId,
            string contactId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}