#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Stop Campaign<br/>
        /// End the campaign for good: contacts still waiting are canceled, and<br/>
        /// calls in progress finish. A stopped campaign cannot be resumed.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentCampaignsStopResponse> CreateAgentCampaignsByCampaignIdStopAsync(
            string campaignId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stop Campaign<br/>
        /// End the campaign for good: contacts still waiting are canceled, and<br/>
        /// calls in progress finish. A stopped campaign cannot be resumed.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentCampaignsStopResponse>> CreateAgentCampaignsByCampaignIdStopAsResponseAsync(
            string campaignId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}