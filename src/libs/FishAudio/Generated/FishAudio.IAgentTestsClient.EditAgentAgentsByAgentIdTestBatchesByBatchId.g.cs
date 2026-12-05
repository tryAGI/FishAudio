#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// Update Test Batch<br/>
        /// Name a batch, rename it, or remove its name with `name` set to null. The<br/>
        /// name is what the run history shows for the batch. Two batches can have the<br/>
        /// same name. A batch can be renamed while it runs and after it has<br/>
        /// completed, and a rename changes no run, no count and no charge. The answer<br/>
        /// is the batch with its current counts and an empty `runs`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="batchId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.PatchAgentAgentsTestBatchesResponse> EditAgentAgentsByAgentIdTestBatchesByBatchIdAsync(
            string agentId,
            string batchId,

            global::FishAudio.PublicAgentTestBatchUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Test Batch<br/>
        /// Name a batch, rename it, or remove its name with `name` set to null. The<br/>
        /// name is what the run history shows for the batch. Two batches can have the<br/>
        /// same name. A batch can be renamed while it runs and after it has<br/>
        /// completed, and a rename changes no run, no count and no charge. The answer<br/>
        /// is the batch with its current counts and an empty `runs`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="batchId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.PatchAgentAgentsTestBatchesResponse>> EditAgentAgentsByAgentIdTestBatchesByBatchIdAsResponseAsync(
            string agentId,
            string batchId,

            global::FishAudio.PublicAgentTestBatchUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Test Batch<br/>
        /// Name a batch, rename it, or remove its name with `name` set to null. The<br/>
        /// name is what the run history shows for the batch. Two batches can have the<br/>
        /// same name. A batch can be renamed while it runs and after it has<br/>
        /// completed, and a rename changes no run, no count and no charge. The answer<br/>
        /// is the batch with its current counts and an empty `runs`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="batchId"></param>
        /// <param name="name">
        /// The new name. 1 to 120 characters after leading and trailing whitespace is removed, and a blank name is rejected. null removes the name.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.PatchAgentAgentsTestBatchesResponse> EditAgentAgentsByAgentIdTestBatchesByBatchIdAsync(
            string agentId,
            string batchId,
            string? name = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}