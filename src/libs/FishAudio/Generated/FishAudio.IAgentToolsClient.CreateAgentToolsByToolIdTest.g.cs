#nullable enable

namespace FishAudio
{
    public partial interface IAgentToolsClient
    {
        /// <summary>
        /// Test Tool<br/>
        /// Call a webhook tool's endpoint once, the way an agent would during a<br/>
        /// conversation: the stored method, URL, headers (credentials included),<br/>
        /// body template and request signing are applied to `arguments`, and the<br/>
        /// response comes back in the result. `{{name}}` placeholders in the URL are<br/>
        /// filled in from `arguments` too, with each value URI-encoded as in<br/>
        /// JavaScript's `encodeURIComponent`; a placeholder with no value becomes<br/>
        /// empty. The URL is checked again after that, so a host that is not allowed<br/>
        /// returns 400. **This is a real request to your<br/>
        /// endpoint and can have side effects**, such as creating a record.<br/>
        /// The body is optional; leaving it out is the same as sending `{}`. Unknown<br/>
        /// request fields return 422. Client tools have no server-side request and<br/>
        /// return 400, as does a URL or host that is not allowed or a header that does<br/>
        /// not render to a valid value.<br/>
        /// A failure to reach your endpoint is not an HTTP error: the call returns<br/>
        /// 200 and `error` says what went wrong.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/tools/&lt;tool-id&gt;/test \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "arguments": {"date": "2026-07-03"}<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentToolsTestResponse> CreateAgentToolsByToolIdTestAsync(
            string toolId,

            global::FishAudio.CreateAgentToolsTestRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Test Tool<br/>
        /// Call a webhook tool's endpoint once, the way an agent would during a<br/>
        /// conversation: the stored method, URL, headers (credentials included),<br/>
        /// body template and request signing are applied to `arguments`, and the<br/>
        /// response comes back in the result. `{{name}}` placeholders in the URL are<br/>
        /// filled in from `arguments` too, with each value URI-encoded as in<br/>
        /// JavaScript's `encodeURIComponent`; a placeholder with no value becomes<br/>
        /// empty. The URL is checked again after that, so a host that is not allowed<br/>
        /// returns 400. **This is a real request to your<br/>
        /// endpoint and can have side effects**, such as creating a record.<br/>
        /// The body is optional; leaving it out is the same as sending `{}`. Unknown<br/>
        /// request fields return 422. Client tools have no server-side request and<br/>
        /// return 400, as does a URL or host that is not allowed or a header that does<br/>
        /// not render to a valid value.<br/>
        /// A failure to reach your endpoint is not an HTTP error: the call returns<br/>
        /// 200 and `error` says what went wrong.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/tools/&lt;tool-id&gt;/test \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "arguments": {"date": "2026-07-03"}<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentToolsTestResponse>> CreateAgentToolsByToolIdTestAsResponseAsync(
            string toolId,

            global::FishAudio.CreateAgentToolsTestRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Test Tool<br/>
        /// Call a webhook tool's endpoint once, the way an agent would during a<br/>
        /// conversation: the stored method, URL, headers (credentials included),<br/>
        /// body template and request signing are applied to `arguments`, and the<br/>
        /// response comes back in the result. `{{name}}` placeholders in the URL are<br/>
        /// filled in from `arguments` too, with each value URI-encoded as in<br/>
        /// JavaScript's `encodeURIComponent`; a placeholder with no value becomes<br/>
        /// empty. The URL is checked again after that, so a host that is not allowed<br/>
        /// returns 400. **This is a real request to your<br/>
        /// endpoint and can have side effects**, such as creating a record.<br/>
        /// The body is optional; leaving it out is the same as sending `{}`. Unknown<br/>
        /// request fields return 422. Client tools have no server-side request and<br/>
        /// return 400, as does a URL or host that is not allowed or a header that does<br/>
        /// not render to a valid value.<br/>
        /// A failure to reach your endpoint is not an HTTP error: the call returns<br/>
        /// 200 and `error` says what went wrong.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="arguments">
        /// Values for the tool's arguments, as the agent would supply them during a call. Omit for none.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentToolsTestResponse> CreateAgentToolsByToolIdTestAsync(
            string toolId,
            object? arguments = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}