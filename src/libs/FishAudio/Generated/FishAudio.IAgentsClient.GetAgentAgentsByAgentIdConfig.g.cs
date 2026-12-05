#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Get Draft Config<br/>
        /// Read the agent's current draft configuration — the state the next publish<br/>
        /// will freeze. Sessions run the live version (`is_live: true` in the versions<br/>
        /// endpoints), not the draft, and after a rollback the live version is not<br/>
        /// necessarily the newest one. Webhook signing secrets are write-only and<br/>
        /// reported as `has_secret`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentAgentsConfigResponse> GetAgentAgentsByAgentIdConfigAsync(
            string agentId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Draft Config<br/>
        /// Read the agent's current draft configuration — the state the next publish<br/>
        /// will freeze. Sessions run the live version (`is_live: true` in the versions<br/>
        /// endpoints), not the draft, and after a rollback the live version is not<br/>
        /// necessarily the newest one. Webhook signing secrets are write-only and<br/>
        /// reported as `has_secret`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentAgentsConfigResponse>> GetAgentAgentsByAgentIdConfigAsResponseAsync(
            string agentId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}