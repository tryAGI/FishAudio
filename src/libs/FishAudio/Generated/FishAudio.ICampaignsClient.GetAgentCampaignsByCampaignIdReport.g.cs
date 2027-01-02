#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Get Campaign Report<br/>
        /// What a campaign's calls reached (by result, by which call to the<br/>
        /// contact it was, by the hour it started) and what came of its<br/>
        /// contacts: the ones a person answered by the outcome their last such<br/>
        /// call was sorted into, the others by whether they were called and by<br/>
        /// status.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentCampaignsReportResponse> GetAgentCampaignsByCampaignIdReportAsync(
            string campaignId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Campaign Report<br/>
        /// What a campaign's calls reached (by result, by which call to the<br/>
        /// contact it was, by the hour it started) and what came of its<br/>
        /// contacts: the ones a person answered by the outcome their last such<br/>
        /// call was sorted into, the others by whether they were called and by<br/>
        /// status.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentCampaignsReportResponse>> GetAgentCampaignsByCampaignIdReportAsResponseAsync(
            string campaignId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}