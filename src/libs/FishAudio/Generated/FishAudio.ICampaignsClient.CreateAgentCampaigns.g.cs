#nullable enable

namespace FishAudio
{
    public partial interface ICampaignsClient
    {
        /// <summary>
        /// Create Campaign<br/>
        /// Create an outbound campaign as a draft. It calls nobody until it is<br/>
        /// started. The campaign belongs to the workspace of its phone number,<br/>
        /// and its agent has to be in that workspace.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentCampaignsResponse> CreateAgentCampaignsAsync(

            global::FishAudio.CampaignCreatePayload request,
            string? idempotencyKey = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Campaign<br/>
        /// Create an outbound campaign as a draft. It calls nobody until it is<br/>
        /// started. The campaign belongs to the workspace of its phone number,<br/>
        /// and its agent has to be in that workspace.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentCampaignsResponse>> CreateAgentCampaignsAsResponseAsync(

            global::FishAudio.CampaignCreatePayload request,
            string? idempotencyKey = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Campaign<br/>
        /// Create an outbound campaign as a draft. It calls nobody until it is<br/>
        /// started. The campaign belongs to the workspace of its phone number,<br/>
        /// and its agent has to be in that workspace.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="name"></param>
        /// <param name="agentId"></param>
        /// <param name="phoneNumberIds">
        /// The number the campaign calls from. One for now.
        /// </param>
        /// <param name="startAt">
        /// The earliest call. Null starts as soon as `start` is called.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endAt">
        /// No call is placed after it, and the campaign stops.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callingHours"></param>
        /// <param name="retries">
        /// The redials after the first call, in order. Omitted: 1 hour, 1 day and 3 days. An empty list: no redial.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxConcurrency">
        /// Calls of this campaign in progress at once. Omitted: half of the team's lines.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voicemailMessageOn">
        /// Default Value: last_call
        /// </param>
        /// <param name="defaultDynamicVariables">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcomes">
        /// Omitted: none, and no call is sorted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="contactFields">
        /// Fields of the agent's post-call analysis that the contact list returns for each contact, from its last call a person answered.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentCampaignsResponse> CreateAgentCampaignsAsync(
            string name,
            string agentId,
            global::System.Collections.Generic.IList<string> phoneNumberIds,
            global::FishAudio.CallingHours callingHours,
            string? idempotencyKey = default,
            global::System.DateTime? startAt = default,
            global::System.DateTime? endAt = default,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>? retries = default,
            int? maxConcurrency = default,
            global::FishAudio.CampaignCreatePayloadVoicemailMessageOn? voicemailMessageOn = default,
            object? defaultDynamicVariables = default,
            global::FishAudio.CampaignOutcomesInput? outcomes = default,
            global::System.Collections.Generic.IList<string>? contactFields = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}