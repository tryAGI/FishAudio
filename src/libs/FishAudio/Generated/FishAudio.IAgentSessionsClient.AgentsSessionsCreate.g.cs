#nullable enable

namespace FishAudio
{
    public partial interface IAgentSessionsClient
    {
        /// <summary>
        /// Create Agent Session<br/>
        /// Start a conversation session with an agent and receive a join token for the<br/>
        /// session transport (currently LiveKit WebRTC). Authenticate with an API key to<br/>
        /// start sessions with any agent in your team; without credentials only agents<br/>
        /// published as public are reachable, and when the agent restricts origins the<br/>
        /// request `Origin` must match its allowed origins.<br/>
        /// This call only issues the join token. The conversation starts when a client<br/>
        /// (the web SDK or the widget) joins with it, so create a session when a user<br/>
        /// starts a call, one per call. A session that no client joins before<br/>
        /// `expires_at` ends as `failed`.<br/>
        /// `language` (and `overrides.language`) accepts `en`, `ja`, `zh`, `ko`, `es`,<br/>
        /// `fr`, `de`, `pt`, `it`, `nl`; anything else is 422. Omit it to use the agent's configured<br/>
        /// speaking language.<br/>
        /// `overrides.asr.model` picks the speech recognition model for this session,<br/>
        /// nested like the agent config's `asr` section and with the same values as<br/>
        /// `asr.model`. It needs an API key.<br/>
        /// `overrides.llm.fallback` replaces the agent's `llm.fallback` for this<br/>
        /// session, with the same shape and rules; each `custom` model needs its<br/>
        /// `api_key`. It needs an API key and `llm.fallback` in the agent's<br/>
        /// `overrides_allowed`.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.
        /// </summary>
        /// <param name="origin">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "agent_id": "&lt;agent-id&gt;"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsSessionsCreateResponse> AgentsSessionsCreateAsync(

            global::FishAudio.AgentSessionCreatePayload request,
            string? origin = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Agent Session<br/>
        /// Start a conversation session with an agent and receive a join token for the<br/>
        /// session transport (currently LiveKit WebRTC). Authenticate with an API key to<br/>
        /// start sessions with any agent in your team; without credentials only agents<br/>
        /// published as public are reachable, and when the agent restricts origins the<br/>
        /// request `Origin` must match its allowed origins.<br/>
        /// This call only issues the join token. The conversation starts when a client<br/>
        /// (the web SDK or the widget) joins with it, so create a session when a user<br/>
        /// starts a call, one per call. A session that no client joins before<br/>
        /// `expires_at` ends as `failed`.<br/>
        /// `language` (and `overrides.language`) accepts `en`, `ja`, `zh`, `ko`, `es`,<br/>
        /// `fr`, `de`, `pt`, `it`, `nl`; anything else is 422. Omit it to use the agent's configured<br/>
        /// speaking language.<br/>
        /// `overrides.asr.model` picks the speech recognition model for this session,<br/>
        /// nested like the agent config's `asr` section and with the same values as<br/>
        /// `asr.model`. It needs an API key.<br/>
        /// `overrides.llm.fallback` replaces the agent's `llm.fallback` for this<br/>
        /// session, with the same shape and rules; each `custom` model needs its<br/>
        /// `api_key`. It needs an API key and `llm.fallback` in the agent's<br/>
        /// `overrides_allowed`.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.
        /// </summary>
        /// <param name="origin">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "agent_id": "&lt;agent-id&gt;"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsSessionsCreateResponse>> AgentsSessionsCreateAsResponseAsync(

            global::FishAudio.AgentSessionCreatePayload request,
            string? origin = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Agent Session<br/>
        /// Start a conversation session with an agent and receive a join token for the<br/>
        /// session transport (currently LiveKit WebRTC). Authenticate with an API key to<br/>
        /// start sessions with any agent in your team; without credentials only agents<br/>
        /// published as public are reachable, and when the agent restricts origins the<br/>
        /// request `Origin` must match its allowed origins.<br/>
        /// This call only issues the join token. The conversation starts when a client<br/>
        /// (the web SDK or the widget) joins with it, so create a session when a user<br/>
        /// starts a call, one per call. A session that no client joins before<br/>
        /// `expires_at` ends as `failed`.<br/>
        /// `language` (and `overrides.language`) accepts `en`, `ja`, `zh`, `ko`, `es`,<br/>
        /// `fr`, `de`, `pt`, `it`, `nl`; anything else is 422. Omit it to use the agent's configured<br/>
        /// speaking language.<br/>
        /// `overrides.asr.model` picks the speech recognition model for this session,<br/>
        /// nested like the agent config's `asr` section and with the same values as<br/>
        /// `asr.model`. It needs an API key.<br/>
        /// `overrides.llm.fallback` replaces the agent's `llm.fallback` for this<br/>
        /// session, with the same shape and rules; each `custom` model needs its<br/>
        /// `api_key`. It needs an API key and `llm.fallback` in the agent's<br/>
        /// `overrides_allowed`.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.
        /// </summary>
        /// <param name="origin">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="timezone">
        /// IANA timezone (like `Asia/Tokyo`) for the agent's sense of local date and time in this session. Overrides the agent's configured timezone, which defaults to UTC. Invalid names are rejected with 422.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="clientTimezone">
        /// The end user's device timezone as an IANA name (like `Asia/Tokyo`), used as a fallback hint: it applies only when neither `timezone` nor the agent's configured timezone is set, and invalid values are ignored rather than rejected. The Web SDK fills it automatically from the browser for public agents. When your backend creates the session, forward the value from your client.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="context">
        /// Per-session overrides of the agent's context switches (`context.current_time` in the agent config). A switch you leave out follows the agent.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="overrides">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="dynamicVariables">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endUserId">
        /// Your identifier for the end user, stored verbatim. Returned on session reads and webhooks, and filterable with `GET /v1/agent/sessions?end_user_id=`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="metadata">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llmExtraBody">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="toolEvents">
        /// Default Value: true
        /// </param>
        /// <param name="recordAudio">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsSessionsCreateResponse> AgentsSessionsCreateAsync(
            string agentId,
            string? origin = default,
            string? name = default,
            string? timezone = default,
            string? clientTimezone = default,
            global::FishAudio.AgentSessionContextPayload? context = default,
            global::FishAudio.AgentSessionOverridesPayload? overrides = default,
            object? dynamicVariables = default,
            string? endUserId = default,
            object? metadata = default,
            object? llmExtraBody = default,
            bool? toolEvents = default,
            bool? recordAudio = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}