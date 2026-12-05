#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// Cancel Test Batch<br/>
        /// Cancel the runs of a batch that have not started. Send no body. Runs in<br/>
        /// status `queued` end as `cancelled`, with the time of the cancel as their<br/>
        /// `finished_at`, and are not billed. Runs in progress are not interrupted.<br/>
        /// They finish with their result and are billed, and the batch turns<br/>
        /// `completed` once they have. The answer is the batch with its counts after<br/>
        /// the cancel and an empty `runs`. Cancelling a batch that has completed, or<br/>
        /// that has no queued run left, changes nothing and answers 200.<br/>
        /// Cancelled runs are counted in the batch's `cancelled`, not in `errors`,<br/>
        /// so a gate on a batch's counts has to look at `cancelled` as well. A<br/>
        /// batch that was cancelled before anything failed has `failed` and<br/>
        /// `errors` both 0.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="batchId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse> CreateAgentAgentsByAgentIdTestBatchesByBatchIdCancelAsync(
            string agentId,
            string batchId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Cancel Test Batch<br/>
        /// Cancel the runs of a batch that have not started. Send no body. Runs in<br/>
        /// status `queued` end as `cancelled`, with the time of the cancel as their<br/>
        /// `finished_at`, and are not billed. Runs in progress are not interrupted.<br/>
        /// They finish with their result and are billed, and the batch turns<br/>
        /// `completed` once they have. The answer is the batch with its counts after<br/>
        /// the cancel and an empty `runs`. Cancelling a batch that has completed, or<br/>
        /// that has no queued run left, changes nothing and answers 200.<br/>
        /// Cancelled runs are counted in the batch's `cancelled`, not in `errors`,<br/>
        /// so a gate on a batch's counts has to look at `cancelled` as well. A<br/>
        /// batch that was cancelled before anything failed has `failed` and<br/>
        /// `errors` both 0.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="batchId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse>> CreateAgentAgentsByAgentIdTestBatchesByBatchIdCancelAsResponseAsync(
            string agentId,
            string batchId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}