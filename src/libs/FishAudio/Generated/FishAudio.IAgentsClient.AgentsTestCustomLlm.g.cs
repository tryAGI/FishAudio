#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Test Custom LLM Endpoint<br/>
        /// Check that the agent's saved custom LLM works. Fish sends one streamed<br/>
        /// chat-completions turn to the endpoint saved in the draft's `llm.custom`,<br/>
        /// using its `base_url`, `model`, API key and headers, with the draft's<br/>
        /// system prompt, a fixed user message and the draft's tools, and reports<br/>
        /// what came back. There is no request body.<br/>
        /// With `llm.custom.send_session_context` on, the turn also carries an example<br/>
        /// `session` object, shaped like the one a call sends and filled with made-up<br/>
        /// values, so an endpoint that rejects the field fails here first. OpenAI's own<br/>
        /// and Azure OpenAI hosts never receive it.<br/>
        /// The test reads the draft, so a change saved with<br/>
        /// `PATCH /v1/agent/agents/{agent_id}/config` can be tested right away. Calls use the published version: publish once the<br/>
        /// test passes. To test a different endpoint, save it to `llm.custom` first.<br/>
        /// An agent with no custom LLM, or one saved without an API key, returns 422.<br/>
        /// Any request body field also returns 422.<br/>
        /// Problems with your endpoint (unreachable or blocked host, timeout, a<br/>
        /// non-2xx status, a reply that is not a server-sent-event stream) are not<br/>
        /// HTTP errors: the call returns 200 and `error` says what went wrong. To<br/>
        /// branch on the outcome, read `type` and `reason`: they use the same values<br/>
        /// as `llm_endpoint_errors` in the session detail, so an error found here is<br/>
        /// the one you would see on a call. `error` stays as a readable explanation.<br/>
        /// The test sends one turn and does not retry. Fish waits for the response<br/>
        /// headers for the endpoint's `llm.custom.response_timeout_ms`,<br/>
        /// 10 seconds when it is not set. The first content then has<br/>
        /// up to 10 seconds more, and the test gives up at the sum of the two,<br/>
        /// 20 seconds by default. The test does not apply `llm.fallback`: with mode<br/>
        /// `manual` a call gives the endpoint `llm.fallback.primary.ttft_timeout_ms`<br/>
        /// to produce its first token, which can be shorter than what passes here.<br/>
        /// It reads at<br/>
        /// most 256 KB of the response and does not follow redirects. The API key and<br/>
        /// your custom headers are never written to logs or echoed back; where your<br/>
        /// endpoint's reply quotes them, they are masked in `error`.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/llm/custom/test \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsTestCustomLlmResponse> AgentsTestCustomLlmAsync(
            string agentId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Test Custom LLM Endpoint<br/>
        /// Check that the agent's saved custom LLM works. Fish sends one streamed<br/>
        /// chat-completions turn to the endpoint saved in the draft's `llm.custom`,<br/>
        /// using its `base_url`, `model`, API key and headers, with the draft's<br/>
        /// system prompt, a fixed user message and the draft's tools, and reports<br/>
        /// what came back. There is no request body.<br/>
        /// With `llm.custom.send_session_context` on, the turn also carries an example<br/>
        /// `session` object, shaped like the one a call sends and filled with made-up<br/>
        /// values, so an endpoint that rejects the field fails here first. OpenAI's own<br/>
        /// and Azure OpenAI hosts never receive it.<br/>
        /// The test reads the draft, so a change saved with<br/>
        /// `PATCH /v1/agent/agents/{agent_id}/config` can be tested right away. Calls use the published version: publish once the<br/>
        /// test passes. To test a different endpoint, save it to `llm.custom` first.<br/>
        /// An agent with no custom LLM, or one saved without an API key, returns 422.<br/>
        /// Any request body field also returns 422.<br/>
        /// Problems with your endpoint (unreachable or blocked host, timeout, a<br/>
        /// non-2xx status, a reply that is not a server-sent-event stream) are not<br/>
        /// HTTP errors: the call returns 200 and `error` says what went wrong. To<br/>
        /// branch on the outcome, read `type` and `reason`: they use the same values<br/>
        /// as `llm_endpoint_errors` in the session detail, so an error found here is<br/>
        /// the one you would see on a call. `error` stays as a readable explanation.<br/>
        /// The test sends one turn and does not retry. Fish waits for the response<br/>
        /// headers for the endpoint's `llm.custom.response_timeout_ms`,<br/>
        /// 10 seconds when it is not set. The first content then has<br/>
        /// up to 10 seconds more, and the test gives up at the sum of the two,<br/>
        /// 20 seconds by default. The test does not apply `llm.fallback`: with mode<br/>
        /// `manual` a call gives the endpoint `llm.fallback.primary.ttft_timeout_ms`<br/>
        /// to produce its first token, which can be shorter than what passes here.<br/>
        /// It reads at<br/>
        /// most 256 KB of the response and does not follow redirects. The API key and<br/>
        /// your custom headers are never written to logs or echoed back; where your<br/>
        /// endpoint's reply quotes them, they are masked in `error`.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/llm/custom/test \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsTestCustomLlmResponse>> AgentsTestCustomLlmAsResponseAsync(
            string agentId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}