#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Sort Earlier Calls Again<br/>
        /// After the campaign's outcomes change, the calls sorted before keep<br/>
        /// their outcome, and the report's `outcomes.outdated` counts them.<br/>
        /// This sorts them again under the outcomes as they are now and charges<br/>
        /// for each of them. Returns what was charged. The campaign's<br/>
        /// `outcomes_judging` is true while they are sorted. Asked twice for<br/>
        /// the same outcomes, it charges once. 402 `insufficient_credit` when<br/>
        /// the balance does not cover it, 409 `outcomes_changed` when the<br/>
        /// outcomes changed while it ran, with nothing charged.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse> CreateAgentCampaignsByCampaignIdOutcomesRejudgeAsync(
            string campaignId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Sort Earlier Calls Again<br/>
        /// After the campaign's outcomes change, the calls sorted before keep<br/>
        /// their outcome, and the report's `outcomes.outdated` counts them.<br/>
        /// This sorts them again under the outcomes as they are now and charges<br/>
        /// for each of them. Returns what was charged. The campaign's<br/>
        /// `outcomes_judging` is true while they are sorted. Asked twice for<br/>
        /// the same outcomes, it charges once. 402 `insufficient_credit` when<br/>
        /// the balance does not cover it, 409 `outcomes_changed` when the<br/>
        /// outcomes changed while it ran, with nothing charged.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse>> CreateAgentCampaignsByCampaignIdOutcomesRejudgeAsResponseAsync(
            string campaignId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}