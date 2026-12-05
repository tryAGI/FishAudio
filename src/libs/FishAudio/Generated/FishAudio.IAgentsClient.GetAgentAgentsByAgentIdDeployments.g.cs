#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// List Deployments<br/>
        /// Every change of the agent's live version, newest first: each publish that<br/>
        /// created a version and each rollback. Use it to see what was live when,<br/>
        /// and who or what moved it (`source`: `console`, `api`, or `unknown` for<br/>
        /// changes from before deployments were recorded).<br/>
        /// Paginate with `cursor` (from `next_cursor`) or `page`; the two are mutually<br/>
        /// exclusive.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="page">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="includeTotal">
        /// Default Value: false
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 30
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url 'https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/deployments?page_size=10' \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentAgentsDeploymentsResponse> GetAgentAgentsByAgentIdDeploymentsAsync(
            string agentId,
            string? cursor = default,
            int? page = default,
            bool? includeTotal = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Deployments<br/>
        /// Every change of the agent's live version, newest first: each publish that<br/>
        /// created a version and each rollback. Use it to see what was live when,<br/>
        /// and who or what moved it (`source`: `console`, `api`, or `unknown` for<br/>
        /// changes from before deployments were recorded).<br/>
        /// Paginate with `cursor` (from `next_cursor`) or `page`; the two are mutually<br/>
        /// exclusive.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="page">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="includeTotal">
        /// Default Value: false
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 30
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url 'https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/deployments?page_size=10' \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentAgentsDeploymentsResponse>> GetAgentAgentsByAgentIdDeploymentsAsResponseAsync(
            string agentId,
            string? cursor = default,
            int? page = default,
            bool? includeTotal = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}