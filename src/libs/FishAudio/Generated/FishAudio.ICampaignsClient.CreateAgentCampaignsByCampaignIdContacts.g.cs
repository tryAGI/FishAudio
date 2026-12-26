#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Add Contacts<br/>
        /// Add up to 10,000 contacts. A row that cannot be called is left out<br/>
        /// and comes back in `rejected` with its reason, and the others are<br/>
        /// added. A number already in the campaign is rejected as `duplicate`,<br/>
        /// so sending the same rows again is safe.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentCampaignsContactsResponse> CreateAgentCampaignsByCampaignIdContactsAsync(
            string campaignId,

            global::FishAudio.CampaignContactsAddPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Contacts<br/>
        /// Add up to 10,000 contacts. A row that cannot be called is left out<br/>
        /// and comes back in `rejected` with its reason, and the others are<br/>
        /// added. A number already in the campaign is rejected as `duplicate`,<br/>
        /// so sending the same rows again is safe.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentCampaignsContactsResponse>> CreateAgentCampaignsByCampaignIdContactsAsResponseAsync(
            string campaignId,

            global::FishAudio.CampaignContactsAddPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Contacts<br/>
        /// Add up to 10,000 contacts. A row that cannot be called is left out<br/>
        /// and comes back in `rejected` with its reason, and the others are<br/>
        /// added. A number already in the campaign is rejected as `duplicate`,<br/>
        /// so sending the same rows again is safe.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="contacts"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentCampaignsContactsResponse> CreateAgentCampaignsByCampaignIdContactsAsync(
            string campaignId,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignContactInput> contacts,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}