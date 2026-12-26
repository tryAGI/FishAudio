#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Export Campaign<br/>
        /// A CSV row per contact, every contact or the ones `status`, `outcome`<br/>
        /// and `funnel_step` narrow it to: its number, status, calls, next call<br/>
        /// and outcome, its own variables as `var.` columns, and the post-call<br/>
        /// analysis of its last call a person answered (else of its last<br/>
        /// answered call).
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="status">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcome">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="funnelStep">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetAgentCampaignsByCampaignIdExportAsync(
            string campaignId,
            global::FishAudio.GetAgentCampaignsExportStatus? status = default,
            string? outcome = default,
            string? funnelStep = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export Campaign<br/>
        /// A CSV row per contact, every contact or the ones `status`, `outcome`<br/>
        /// and `funnel_step` narrow it to: its number, status, calls, next call<br/>
        /// and outcome, its own variables as `var.` columns, and the post-call<br/>
        /// analysis of its last call a person answered (else of its last<br/>
        /// answered call).
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="status">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcome">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="funnelStep">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<string>> GetAgentCampaignsByCampaignIdExportAsResponseAsync(
            string campaignId,
            global::FishAudio.GetAgentCampaignsExportStatus? status = default,
            string? outcome = default,
            string? funnelStep = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}