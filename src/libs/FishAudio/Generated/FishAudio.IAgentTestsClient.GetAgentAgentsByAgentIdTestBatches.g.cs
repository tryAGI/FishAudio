#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// List Test Batches<br/>
        /// The agent's test batches, newest first, with their counts by run status.<br/>
        /// Batches are ordered by their newest run. Two batches whose runs were<br/>
        /// created at the same time can come in either order of their `created_at`,<br/>
        /// which is the time of a batch's first run. Paginate with `cursor`,<br/>
        /// following `next_cursor` while `has_more` is true.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 30
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentAgentsTestBatchesResponse> GetAgentAgentsByAgentIdTestBatchesAsync(
            string agentId,
            string? cursor = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Test Batches<br/>
        /// The agent's test batches, newest first, with their counts by run status.<br/>
        /// Batches are ordered by their newest run. Two batches whose runs were<br/>
        /// created at the same time can come in either order of their `created_at`,<br/>
        /// which is the time of a batch's first run. Paginate with `cursor`,<br/>
        /// following `next_cursor` while `has_more` is true.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 30
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentAgentsTestBatchesResponse>> GetAgentAgentsByAgentIdTestBatchesAsResponseAsync(
            string agentId,
            string? cursor = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}