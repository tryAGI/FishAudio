#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Update Campaign<br/>
        /// Change the fields sent. A draft takes any of them. A scheduled,<br/>
        /// running or completed campaign takes `name`, `max_concurrency`,<br/>
        /// `voicemail_message_on` and `calling_hours.excluded_dates`. A paused<br/>
        /// one also takes `agent_id`, `phone_number_ids`, `calling_hours` and<br/>
        /// `default_dynamic_variables`.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.PatchAgentCampaignsResponse> EditAgentCampaignsByCampaignIdAsync(
            string campaignId,

            global::FishAudio.CampaignUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Campaign<br/>
        /// Change the fields sent. A draft takes any of them. A scheduled,<br/>
        /// running or completed campaign takes `name`, `max_concurrency`,<br/>
        /// `voicemail_message_on` and `calling_hours.excluded_dates`. A paused<br/>
        /// one also takes `agent_id`, `phone_number_ids`, `calling_hours` and<br/>
        /// `default_dynamic_variables`.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.PatchAgentCampaignsResponse>> EditAgentCampaignsByCampaignIdAsResponseAsync(
            string campaignId,

            global::FishAudio.CampaignUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Campaign<br/>
        /// Change the fields sent. A draft takes any of them. A scheduled,<br/>
        /// running or completed campaign takes `name`, `max_concurrency`,<br/>
        /// `voicemail_message_on` and `calling_hours.excluded_dates`. A paused<br/>
        /// one also takes `agent_id`, `phone_number_ids`, `calling_hours` and<br/>
        /// `default_dynamic_variables`.
        /// </summary>
        /// <param name="campaignId"></param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="phoneNumberIds">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="startAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callingHours">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="retries">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxConcurrency">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voicemailMessageOn">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="defaultDynamicVariables">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcomes">
        /// Replaced whole. Calls sorted before the change keep their outcome, until `POST /v1/agent/campaigns/{campaign_id}/outcomes/rejudge` sorts them again. Calls a person answered while the campaign had no outcomes are sorted now, as far as their content is still kept.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="contactFields">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.PatchAgentCampaignsResponse> EditAgentCampaignsByCampaignIdAsync(
            string campaignId,
            string? name = default,
            string? agentId = default,
            global::System.Collections.Generic.IList<string>? phoneNumberIds = default,
            global::System.DateTime? startAt = default,
            global::System.DateTime? endAt = default,
            global::FishAudio.CallingHours? callingHours = default,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>? retries = default,
            int? maxConcurrency = default,
            global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn? voicemailMessageOn = default,
            object? defaultDynamicVariables = default,
            global::FishAudio.CampaignOutcomesInput? outcomes = default,
            global::System.Collections.Generic.IList<string>? contactFields = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}