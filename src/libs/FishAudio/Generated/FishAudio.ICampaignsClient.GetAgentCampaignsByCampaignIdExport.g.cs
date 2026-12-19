#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Export Campaign<br/>
        /// Every contact as a CSV row: its number, status, calls and next call,<br/>
        /// its own variables as `var.` columns, and the post-call analysis of<br/>
        /// its last answered call.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetAgentCampaignsByCampaignIdExportAsync(
            string campaignId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export Campaign<br/>
        /// Every contact as a CSV row: its number, status, calls and next call,<br/>
        /// its own variables as `var.` columns, and the post-call analysis of<br/>
        /// its last answered call.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<string>> GetAgentCampaignsByCampaignIdExportAsResponseAsync(
            string campaignId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}