#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Update Agent<br/>
        /// Update agent-level fields (name, description, status, public access and<br/>
        /// session-override policy). Omitted fields keep their value. Conversation<br/>
        /// behavior — voice, prompt, recording and the rest — is draft configuration:<br/>
        /// use `PATCH /v1/agent/agents/{agent_id}/config`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsUpdateResponse> AgentsUpdateAsync(
            string agentId,

            global::FishAudio.PublicAgentUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Agent<br/>
        /// Update agent-level fields (name, description, status, public access and<br/>
        /// session-override policy). Omitted fields keep their value. Conversation<br/>
        /// behavior — voice, prompt, recording and the rest — is draft configuration:<br/>
        /// use `PATCH /v1/agent/agents/{agent_id}/config`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsUpdateResponse>> AgentsUpdateAsResponseAsync(
            string agentId,

            global::FishAudio.PublicAgentUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Agent<br/>
        /// Update agent-level fields (name, description, status, public access and<br/>
        /// session-override policy). Omitted fields keep their value. Conversation<br/>
        /// behavior — voice, prompt, recording and the rest — is draft configuration:<br/>
        /// use `PATCH /v1/agent/agents/{agent_id}/config`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="description">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="status">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="publicEnabled">
        /// Allow keyless session creation from the browser SDK. Any origin can start a session unless restrict_origins is true.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="allowedOrigins">
        /// Origins that may start public sessions while restrict_origins is true. Setting this without restrict_origins on an agent that never chose it turns the restriction on.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="restrictOrigins">
        /// Limit public access to allowed_origins. With an empty list, every public request is rejected.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="overridesAllowed">
        /// What a visitor without an API key may override when the agent is public: `voice_id` lets it pick the voice (`overrides.voice.voice_id`), `language` the language (`overrides.voice.speaking_language`). Sessions created with an API key are not limited by this list. `first_message`, `system_prompt`, `asr.model` and `llm.fallback` are deprecated: still accepted and returned, they no longer do anything.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="avatar">
        /// Custom avatar for the agent: either a two-color gradient orb or an HTTPS image URL. Omit to keep the current value; send null to reset to the default avatar.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsUpdateResponse> AgentsUpdateAsync(
            string agentId,
            string? name = default,
            string? description = default,
            global::FishAudio.PublicAgentUpdatePayloadStatus? status = default,
            bool? publicEnabled = default,
            global::System.Collections.Generic.IList<string>? allowedOrigins = default,
            bool? restrictOrigins = default,
            global::System.Collections.Generic.IList<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>? overridesAllowed = default,
            global::FishAudio.AvatarVariant18? avatar = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}