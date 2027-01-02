#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Update Agent Data Retention<br/>
        /// Set how long this agent's session content is kept, in integer hours. Pass<br/>
        /// `0` to delete content right after each call (once post-call processing<br/>
        /// finishes), or `null` to reset the agent to the team default. Values outside<br/>
        /// `[policy.min_hours, policy.max_hours]` are rejected with 422.<br/>
        /// Data retention is an agent-level compliance setting and is not versioned:<br/>
        /// changes apply to new sessions immediately and do not move on publish or<br/>
        /// rollback. Shortening the period also shortens the agent's existing unpurged<br/>
        /// sessions (reported in `rescheduled_sessions`) and cannot be undone.<br/>
        /// Lengthening the period or resetting to indefinite only applies to new<br/>
        /// sessions.<br/>
        /// Requires an API key with the `agents:write` scope (or a classic key)<br/>
        /// created by an active team owner or admin. Calls made with a key whose<br/>
        /// creator is not currently an active owner or admin of the team return 403.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PUT \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/data-retention \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "hours": 720<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.PutAgentAgentsDataRetentionResponse> PutAgentAgentsByAgentIdDataRetentionAsync(
            string agentId,

            global::FishAudio.PublicAgentDataRetentionUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Agent Data Retention<br/>
        /// Set how long this agent's session content is kept, in integer hours. Pass<br/>
        /// `0` to delete content right after each call (once post-call processing<br/>
        /// finishes), or `null` to reset the agent to the team default. Values outside<br/>
        /// `[policy.min_hours, policy.max_hours]` are rejected with 422.<br/>
        /// Data retention is an agent-level compliance setting and is not versioned:<br/>
        /// changes apply to new sessions immediately and do not move on publish or<br/>
        /// rollback. Shortening the period also shortens the agent's existing unpurged<br/>
        /// sessions (reported in `rescheduled_sessions`) and cannot be undone.<br/>
        /// Lengthening the period or resetting to indefinite only applies to new<br/>
        /// sessions.<br/>
        /// Requires an API key with the `agents:write` scope (or a classic key)<br/>
        /// created by an active team owner or admin. Calls made with a key whose<br/>
        /// creator is not currently an active owner or admin of the team return 403.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PUT \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/data-retention \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "hours": 720<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.PutAgentAgentsDataRetentionResponse>> PutAgentAgentsByAgentIdDataRetentionAsResponseAsync(
            string agentId,

            global::FishAudio.PublicAgentDataRetentionUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Agent Data Retention<br/>
        /// Set how long this agent's session content is kept, in integer hours. Pass<br/>
        /// `0` to delete content right after each call (once post-call processing<br/>
        /// finishes), or `null` to reset the agent to the team default. Values outside<br/>
        /// `[policy.min_hours, policy.max_hours]` are rejected with 422.<br/>
        /// Data retention is an agent-level compliance setting and is not versioned:<br/>
        /// changes apply to new sessions immediately and do not move on publish or<br/>
        /// rollback. Shortening the period also shortens the agent's existing unpurged<br/>
        /// sessions (reported in `rescheduled_sessions`) and cannot be undone.<br/>
        /// Lengthening the period or resetting to indefinite only applies to new<br/>
        /// sessions.<br/>
        /// Requires an API key with the `agents:write` scope (or a classic key)<br/>
        /// created by an active team owner or admin. Calls made with a key whose<br/>
        /// creator is not currently an active owner or admin of the team return 403.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="hours">
        /// Data retention duration in integer hours, bounded by `policy.min_hours` and `policy.max_hours`. Pass `0` to delete session content right after each call, or `null` to reset the agent to the team default.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.PutAgentAgentsDataRetentionResponse> PutAgentAgentsByAgentIdDataRetentionAsync(
            string agentId,
            int? hours = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}