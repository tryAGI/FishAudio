#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Get Agent Data Retention<br/>
        /// Read how long this agent's session content (transcripts, recordings,<br/>
        /// analysis and caller details) is kept, along with the team policy that<br/>
        /// bounds it.<br/>
        /// `hours` is the agent's own setting (`null` follows the team default, `0`<br/>
        /// deletes content right after each call). `effective_hours` is the duration<br/>
        /// applied to new sessions after clamping against the team policy (`null`<br/>
        /// means content is kept indefinitely). Call duration and billing records are<br/>
        /// always kept.<br/>
        /// Requires an API key with the `agents:read` scope (or a classic key).
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/data-retention \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentAgentsDataRetentionResponse> GetAgentAgentsByAgentIdDataRetentionAsync(
            string agentId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Agent Data Retention<br/>
        /// Read how long this agent's session content (transcripts, recordings,<br/>
        /// analysis and caller details) is kept, along with the team policy that<br/>
        /// bounds it.<br/>
        /// `hours` is the agent's own setting (`null` follows the team default, `0`<br/>
        /// deletes content right after each call). `effective_hours` is the duration<br/>
        /// applied to new sessions after clamping against the team policy (`null`<br/>
        /// means content is kept indefinitely). Call duration and billing records are<br/>
        /// always kept.<br/>
        /// Requires an API key with the `agents:read` scope (or a classic key).
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/data-retention \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentAgentsDataRetentionResponse>> GetAgentAgentsByAgentIdDataRetentionAsResponseAsync(
            string agentId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}