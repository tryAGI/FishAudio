#nullable enable

namespace FishAudio
{
    public partial interface IAgentSessionsClient
    {
        /// <summary>
        /// Rerun Session Analysis<br/>
        /// Run the session's post-call analysis again when the first run did not give<br/>
        /// you a usable result. There is no request body.<br/>
        /// Only an analysis that ended in `error` or `skipped`, one that finished on a<br/>
        /// transcript that was still incomplete, or one that is stuck can be rerun. An<br/>
        /// analysis is stuck when it has been `queued` for more than 5 minutes, or<br/>
        /// `running` for more than 15 minutes (its processing lease has expired). Any<br/>
        /// other analysis returns 409. A session whose content has been deleted under the data<br/>
        /// retention policy returns 410. A session with no analysis record returns<br/>
        /// 404 with `Analysis not found`.<br/>
        /// The rerun uses the analysis settings that were pinned when the session<br/>
        /// started, so changing the agent's analysis settings afterwards does not<br/>
        /// change what a rerun produces. An analysis that completed on a full<br/>
        /// transcript is rejected with 409.<br/>
        /// The call returns 201 with the analysis as it stands right after it was<br/>
        /// queued: `status` is usually `queued` and the results are empty. The run<br/>
        /// finishes in the background, so poll `GET /v1/agent/sessions/{session_id}`<br/>
        /// and read its `analysis` for the outcome. A finished rerun sends the<br/>
        /// `call.analyzed` webhook again.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions/&lt;session-id&gt;/analysis/rerun \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentSessionsAnalysisRerunResponse> CreateAgentSessionsBySessionIdAnalysisRerunAsync(
            string sessionId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rerun Session Analysis<br/>
        /// Run the session's post-call analysis again when the first run did not give<br/>
        /// you a usable result. There is no request body.<br/>
        /// Only an analysis that ended in `error` or `skipped`, one that finished on a<br/>
        /// transcript that was still incomplete, or one that is stuck can be rerun. An<br/>
        /// analysis is stuck when it has been `queued` for more than 5 minutes, or<br/>
        /// `running` for more than 15 minutes (its processing lease has expired). Any<br/>
        /// other analysis returns 409. A session whose content has been deleted under the data<br/>
        /// retention policy returns 410. A session with no analysis record returns<br/>
        /// 404 with `Analysis not found`.<br/>
        /// The rerun uses the analysis settings that were pinned when the session<br/>
        /// started, so changing the agent's analysis settings afterwards does not<br/>
        /// change what a rerun produces. An analysis that completed on a full<br/>
        /// transcript is rejected with 409.<br/>
        /// The call returns 201 with the analysis as it stands right after it was<br/>
        /// queued: `status` is usually `queued` and the results are empty. The run<br/>
        /// finishes in the background, so poll `GET /v1/agent/sessions/{session_id}`<br/>
        /// and read its `analysis` for the outcome. A finished rerun sends the<br/>
        /// `call.analyzed` webhook again.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions/&lt;session-id&gt;/analysis/rerun \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentSessionsAnalysisRerunResponse>> CreateAgentSessionsBySessionIdAnalysisRerunAsResponseAsync(
            string sessionId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}