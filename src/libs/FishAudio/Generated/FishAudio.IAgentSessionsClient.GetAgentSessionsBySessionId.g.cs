#nullable enable

namespace FishAudio
{
    public partial interface IAgentSessionsClient
    {
        /// <summary>
        /// Get Agent Session<br/>
        /// Fetch one session's full detail: status, timing, and the conversation<br/>
        /// timeline (transcript turns interleaved with tool calls, in order). Add<br/>
        /// `include=turns` for each turn's latency; it is not returned by default.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="include">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentSessionsResponse6> GetAgentSessionsBySessionIdAsync(
            string sessionId,
            string? include = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Agent Session<br/>
        /// Fetch one session's full detail: status, timing, and the conversation<br/>
        /// timeline (transcript turns interleaved with tool calls, in order). Add<br/>
        /// `include=turns` for each turn's latency; it is not returned by default.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="include">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentSessionsResponse6>> GetAgentSessionsBySessionIdAsResponseAsync(
            string sessionId,
            string? include = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}