#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// Get Test Run<br/>
        /// Fetch one test run. Runs start `queued` and end `passed`, `failed`,<br/>
        /// `error` or `cancelled`. A simulation run takes minutes, so poll until it<br/>
        /// finishes. A `cancelled` run never started because its batch was cancelled<br/>
        /// first. It has no `started_at`, its `finished_at` is the time of the<br/>
        /// cancel, and it is not billed.
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentTestRunsResponse7> GetAgentTestRunsByRunIdAsync(
            string runId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Test Run<br/>
        /// Fetch one test run. Runs start `queued` and end `passed`, `failed`,<br/>
        /// `error` or `cancelled`. A simulation run takes minutes, so poll until it<br/>
        /// finishes. A `cancelled` run never started because its batch was cancelled<br/>
        /// first. It has no `started_at`, its `finished_at` is the time of the<br/>
        /// cancel, and it is not billed.
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentTestRunsResponse7>> GetAgentTestRunsByRunIdAsResponseAsync(
            string runId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}