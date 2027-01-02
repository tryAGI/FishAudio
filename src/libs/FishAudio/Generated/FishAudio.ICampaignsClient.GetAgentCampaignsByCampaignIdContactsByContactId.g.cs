#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Get Contact<br/>
        /// One contact with every call placed to it.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="contactId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentCampaignsContactsResponse6> GetAgentCampaignsByCampaignIdContactsByContactIdAsync(
            string campaignId,
            string contactId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Contact<br/>
        /// One contact with every call placed to it.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="contactId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentCampaignsContactsResponse6>> GetAgentCampaignsByCampaignIdContactsByContactIdAsResponseAsync(
            string campaignId,
            string contactId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}