#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// Get Test Batch<br/>
        /// One batch with its counts by run status and, unless `include_runs=false`,<br/>
        /// its runs in full. `status` is `running` until every run has finished, then<br/>
        /// `completed`. `run_count - queued - running` runs have finished so far.<br/>
        /// Once it is completed, list the runs that did not pass with<br/>
        /// `GET /v1/agent/test-runs?batch_id=&lt;batch_id&gt;` and `status=failed`,<br/>
        /// `status=error` or `status=cancelled`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="batchId"></param>
        /// <param name="includeRuns">
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url 'https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/test-batches/&lt;batch-id&gt;?include_runs=false' \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentAgentsTestBatchesResponse7> GetAgentAgentsByAgentIdTestBatchesByBatchIdAsync(
            string agentId,
            string batchId,
            bool? includeRuns = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Test Batch<br/>
        /// One batch with its counts by run status and, unless `include_runs=false`,<br/>
        /// its runs in full. `status` is `running` until every run has finished, then<br/>
        /// `completed`. `run_count - queued - running` runs have finished so far.<br/>
        /// Once it is completed, list the runs that did not pass with<br/>
        /// `GET /v1/agent/test-runs?batch_id=&lt;batch_id&gt;` and `status=failed`,<br/>
        /// `status=error` or `status=cancelled`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="batchId"></param>
        /// <param name="includeRuns">
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url 'https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/test-batches/&lt;batch-id&gt;?include_runs=false' \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentAgentsTestBatchesResponse7>> GetAgentAgentsByAgentIdTestBatchesByBatchIdAsResponseAsync(
            string agentId,
            string batchId,
            bool? includeRuns = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}