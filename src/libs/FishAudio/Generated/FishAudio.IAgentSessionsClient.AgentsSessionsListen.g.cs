#nullable enable

namespace FishAudio
{
    public partial interface IAgentSessionsClient
    {
        /// <summary>
        /// Listen to Live Agent Session<br/>
        /// Issue short-lived, hidden, subscribe-only LiveKit credentials to monitor an<br/>
        /// active phone or web session in real time. The observer cannot publish audio<br/>
        /// or data and is hidden from the caller and agent. Returns 409 if the session<br/>
        /// is not currently active.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions/&lt;session-id&gt;/listen \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsSessionsListenResponse> AgentsSessionsListenAsync(
            string sessionId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Listen to Live Agent Session<br/>
        /// Issue short-lived, hidden, subscribe-only LiveKit credentials to monitor an<br/>
        /// active phone or web session in real time. The observer cannot publish audio<br/>
        /// or data and is hidden from the caller and agent. Returns 409 if the session<br/>
        /// is not currently active.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions/&lt;session-id&gt;/listen \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsSessionsListenResponse>> AgentsSessionsListenAsResponseAsync(
            string sessionId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}