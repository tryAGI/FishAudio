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
        /// `overrides` is the agent config this session runs instead of the<br/>
        /// published one, in the shape of `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// with the same rules: each section sent is laid over the published config,<br/>
        /// and a field left out keeps the agent's value. A session can override<br/>
        /// `prompt`, `voice`, `asr`, `conversation`, `guardrails`, `context`, `llm`<br/>
        /// and `tools.system_tools`. `variables`, `analysis`, `webhooks`,<br/>
        /// `knowledge_base` and the other `tools` fields are a 422: code that runs<br/>
        /// after the call reads them from the published version. Sending only<br/>
        /// `prompt.first_message` speaks it as a fixed opener, only<br/>
        /// `prompt.first_message_prompt` generates the opener.<br/>
        /// `overrides.voice.additional_voices` replaces the agent's<br/>
        /// `voice.additional_voices` for this session, same shape: the session opens<br/>
        /// in its speaking language and may switch to each listed language, speaking<br/>
        /// it in its `voice_id`; `[]` keeps it in one language. A session that sets<br/>
        /// `overrides.voice.speaking_language` (or the deprecated `language`)<br/>
        /// without `overrides.voice.additional_voices` stays in that one language:<br/>
        /// the agent's additional languages are not offered. A session that<br/>
        /// overrides `voice` or `asr` and ends up with additional languages is<br/>
        /// checked as publishing checks the agent's: 422 with reason<br/>
        /// `incompatible_languages` and `problems` when its speech model, speech<br/>
        /// recognition model or a language's voice cannot handle one of them.<br/>
        /// With an API key every section is open. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` also needs the<br/>
        /// `agents:write` scope, else 403. Without credentials only<br/>
        /// `voice.voice_id` and `voice.speaking_language` can be overridden, each<br/>
        /// while the agent's `overrides_allowed` has `voice_id` or `language`, and<br/>
        /// `record_audio` and `llm_extra_body` are a 400.<br/>
        /// The flat fields from before (`system_prompt`, `first_message*`,<br/>
        /// `voice_id`, `language`) and the top-level `timezone`, `record_audio` and<br/>
        /// `context` are deprecated and still accepted. One of them sent with the<br/>
        /// section it belongs to is a 422.<br/>
        /// The session detail returns the overrides the session ran with.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the session with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is started.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.<br/>
        /// When the session has no voice it can speak the answer is 422 with<br/>
        /// `code: voice_unavailable`: the agent's voice was deleted from the Voice<br/>
        /// Library or taken down since it was saved (the voice of one of its<br/>
        /// `voice.additional_voices` too), or `overrides.voice.voice_id` or an<br/>
        /// entry of `overrides.voice.additional_voices` names a voice the agent's<br/>
        /// workspace cannot use. Select another voice.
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
        /// `overrides` is the agent config this session runs instead of the<br/>
        /// published one, in the shape of `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// with the same rules: each section sent is laid over the published config,<br/>
        /// and a field left out keeps the agent's value. A session can override<br/>
        /// `prompt`, `voice`, `asr`, `conversation`, `guardrails`, `context`, `llm`<br/>
        /// and `tools.system_tools`. `variables`, `analysis`, `webhooks`,<br/>
        /// `knowledge_base` and the other `tools` fields are a 422: code that runs<br/>
        /// after the call reads them from the published version. Sending only<br/>
        /// `prompt.first_message` speaks it as a fixed opener, only<br/>
        /// `prompt.first_message_prompt` generates the opener.<br/>
        /// `overrides.voice.additional_voices` replaces the agent's<br/>
        /// `voice.additional_voices` for this session, same shape: the session opens<br/>
        /// in its speaking language and may switch to each listed language, speaking<br/>
        /// it in its `voice_id`; `[]` keeps it in one language. A session that sets<br/>
        /// `overrides.voice.speaking_language` (or the deprecated `language`)<br/>
        /// without `overrides.voice.additional_voices` stays in that one language:<br/>
        /// the agent's additional languages are not offered. A session that<br/>
        /// overrides `voice` or `asr` and ends up with additional languages is<br/>
        /// checked as publishing checks the agent's: 422 with reason<br/>
        /// `incompatible_languages` and `problems` when its speech model, speech<br/>
        /// recognition model or a language's voice cannot handle one of them.<br/>
        /// With an API key every section is open. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` also needs the<br/>
        /// `agents:write` scope, else 403. Without credentials only<br/>
        /// `voice.voice_id` and `voice.speaking_language` can be overridden, each<br/>
        /// while the agent's `overrides_allowed` has `voice_id` or `language`, and<br/>
        /// `record_audio` and `llm_extra_body` are a 400.<br/>
        /// The flat fields from before (`system_prompt`, `first_message*`,<br/>
        /// `voice_id`, `language`) and the top-level `timezone`, `record_audio` and<br/>
        /// `context` are deprecated and still accepted. One of them sent with the<br/>
        /// section it belongs to is a 422.<br/>
        /// The session detail returns the overrides the session ran with.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the session with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is started.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.<br/>
        /// When the session has no voice it can speak the answer is 422 with<br/>
        /// `code: voice_unavailable`: the agent's voice was deleted from the Voice<br/>
        /// Library or taken down since it was saved (the voice of one of its<br/>
        /// `voice.additional_voices` too), or `overrides.voice.voice_id` or an<br/>
        /// entry of `overrides.voice.additional_voices` names a voice the agent's<br/>
        /// workspace cannot use. Select another voice.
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
        /// `overrides` is the agent config this session runs instead of the<br/>
        /// published one, in the shape of `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// with the same rules: each section sent is laid over the published config,<br/>
        /// and a field left out keeps the agent's value. A session can override<br/>
        /// `prompt`, `voice`, `asr`, `conversation`, `guardrails`, `context`, `llm`<br/>
        /// and `tools.system_tools`. `variables`, `analysis`, `webhooks`,<br/>
        /// `knowledge_base` and the other `tools` fields are a 422: code that runs<br/>
        /// after the call reads them from the published version. Sending only<br/>
        /// `prompt.first_message` speaks it as a fixed opener, only<br/>
        /// `prompt.first_message_prompt` generates the opener.<br/>
        /// `overrides.voice.additional_voices` replaces the agent's<br/>
        /// `voice.additional_voices` for this session, same shape: the session opens<br/>
        /// in its speaking language and may switch to each listed language, speaking<br/>
        /// it in its `voice_id`; `[]` keeps it in one language. A session that sets<br/>
        /// `overrides.voice.speaking_language` (or the deprecated `language`)<br/>
        /// without `overrides.voice.additional_voices` stays in that one language:<br/>
        /// the agent's additional languages are not offered. A session that<br/>
        /// overrides `voice` or `asr` and ends up with additional languages is<br/>
        /// checked as publishing checks the agent's: 422 with reason<br/>
        /// `incompatible_languages` and `problems` when its speech model, speech<br/>
        /// recognition model or a language's voice cannot handle one of them.<br/>
        /// With an API key every section is open. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` also needs the<br/>
        /// `agents:write` scope, else 403. Without credentials only<br/>
        /// `voice.voice_id` and `voice.speaking_language` can be overridden, each<br/>
        /// while the agent's `overrides_allowed` has `voice_id` or `language`, and<br/>
        /// `record_audio` and `llm_extra_body` are a 400.<br/>
        /// The flat fields from before (`system_prompt`, `first_message*`,<br/>
        /// `voice_id`, `language`) and the top-level `timezone`, `record_audio` and<br/>
        /// `context` are deprecated and still accepted. One of them sent with the<br/>
        /// section it belongs to is a 422.<br/>
        /// The session detail returns the overrides the session ran with.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the session with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is started.<br/>
        /// When every concurrent line of your team is in use the answer is 429 with<br/>
        /// `code: concurrency_limit_exceeded`, a `retry_after` in seconds and a<br/>
        /// `Retry-After` header. The limit of a pay as you go team grows with its<br/>
        /// total top-ups, and burst admits sessions above it.<br/>
        /// When the session has no voice it can speak the answer is 422 with<br/>
        /// `code: voice_unavailable`: the agent's voice was deleted from the Voice<br/>
        /// Library or taken down since it was saved (the voice of one of its<br/>
        /// `voice.additional_voices` too), or `overrides.voice.voice_id` or an<br/>
        /// entry of `overrides.voice.additional_voices` names a voice the agent's<br/>
        /// workspace cannot use. Select another voice.
        /// </summary>
        /// <param name="origin">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="clientTimezone">
        /// The end user's device timezone as an IANA name (like `Asia/Tokyo`), used as a fallback hint: it applies only when neither `timezone` nor the agent's configured timezone is set, and invalid values are ignored rather than rejected. The Web SDK fills it automatically from the browser for public agents. When your backend creates the session, forward the value from your client.<br/>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsSessionsCreateResponse> AgentsSessionsCreateAsync(
            string agentId,
            string? origin = default,
            string? name = default,
            string? clientTimezone = default,
            global::FishAudio.AgentSessionOverridesPayload? overrides = default,
            object? dynamicVariables = default,
            string? endUserId = default,
            object? metadata = default,
            object? llmExtraBody = default,
            bool? toolEvents = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}