#nullable enable

namespace FishAudio
{
    public partial interface IAgentSessionsClient
    {
        /// <summary>
        /// Delete Agent Sessions<br/>
        /// Delete sessions of your team together with their transcript, recording<br/>
        /// and post-call analysis. Send between 1 and 100 session IDs: one ID deletes<br/>
        /// one session, several delete a batch. Deletion cannot be undone.<br/>
        /// The call returns 200 with one result per ID, in `results`. Each result<br/>
        /// carries an `outcome`: `deleted` (also for a session deleted earlier),<br/>
        /// `not_found` (your team has no session with this ID), `in_progress` (the<br/>
        /// call, or the work that follows it, is still running: end the session<br/>
        /// first or try again shortly) or `failed` (the session was left unchanged,<br/>
        /// try again). One session that cannot be deleted does not stop the others.<br/>
        /// A deleted session stays in `GET /v1/agent/sessions` and in its `total`.<br/>
        /// The list and `GET /v1/agent/sessions/{session_id}` return it with<br/>
        /// `conversation_status` `deleted` and `deleted_at` set. It keeps<br/>
        /// `session_id`, `agent_id`, `agent_name`, `status`, `source`, `direction`,<br/>
        /// `created_at` and `campaign`, and every other field is null or empty. Its recording<br/>
        /// and an analysis rerun answer 410. A list filter on a field the deleted<br/>
        /// session no longer shows (`conversation_status`, `end_reason`,<br/>
        /// `rejection_reason`, `caller_number`, `end_user_id`, `sip_call_id`,<br/>
        /// `call_sid`) does not match it. Billing and usage records are kept:<br/>
        /// deleting a session does not change what the call cost.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions/delete \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "session_ids": ["&lt;session-id&gt;"]<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentSessionsDeleteResponse> CreateAgentSessionsDeleteAsync(

            global::FishAudio.AgentSessionDeletePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Agent Sessions<br/>
        /// Delete sessions of your team together with their transcript, recording<br/>
        /// and post-call analysis. Send between 1 and 100 session IDs: one ID deletes<br/>
        /// one session, several delete a batch. Deletion cannot be undone.<br/>
        /// The call returns 200 with one result per ID, in `results`. Each result<br/>
        /// carries an `outcome`: `deleted` (also for a session deleted earlier),<br/>
        /// `not_found` (your team has no session with this ID), `in_progress` (the<br/>
        /// call, or the work that follows it, is still running: end the session<br/>
        /// first or try again shortly) or `failed` (the session was left unchanged,<br/>
        /// try again). One session that cannot be deleted does not stop the others.<br/>
        /// A deleted session stays in `GET /v1/agent/sessions` and in its `total`.<br/>
        /// The list and `GET /v1/agent/sessions/{session_id}` return it with<br/>
        /// `conversation_status` `deleted` and `deleted_at` set. It keeps<br/>
        /// `session_id`, `agent_id`, `agent_name`, `status`, `source`, `direction`,<br/>
        /// `created_at` and `campaign`, and every other field is null or empty. Its recording<br/>
        /// and an analysis rerun answer 410. A list filter on a field the deleted<br/>
        /// session no longer shows (`conversation_status`, `end_reason`,<br/>
        /// `rejection_reason`, `caller_number`, `end_user_id`, `sip_call_id`,<br/>
        /// `call_sid`) does not match it. Billing and usage records are kept:<br/>
        /// deleting a session does not change what the call cost.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/sessions/delete \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "session_ids": ["&lt;session-id&gt;"]<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentSessionsDeleteResponse>> CreateAgentSessionsDeleteAsResponseAsync(

            global::FishAudio.AgentSessionDeletePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Agent Sessions<br/>
        /// Delete sessions of your team together with their transcript, recording<br/>
        /// and post-call analysis. Send between 1 and 100 session IDs: one ID deletes<br/>
        /// one session, several delete a batch. Deletion cannot be undone.<br/>
        /// The call returns 200 with one result per ID, in `results`. Each result<br/>
        /// carries an `outcome`: `deleted` (also for a session deleted earlier),<br/>
        /// `not_found` (your team has no session with this ID), `in_progress` (the<br/>
        /// call, or the work that follows it, is still running: end the session<br/>
        /// first or try again shortly) or `failed` (the session was left unchanged,<br/>
        /// try again). One session that cannot be deleted does not stop the others.<br/>
        /// A deleted session stays in `GET /v1/agent/sessions` and in its `total`.<br/>
        /// The list and `GET /v1/agent/sessions/{session_id}` return it with<br/>
        /// `conversation_status` `deleted` and `deleted_at` set. It keeps<br/>
        /// `session_id`, `agent_id`, `agent_name`, `status`, `source`, `direction`,<br/>
        /// `created_at` and `campaign`, and every other field is null or empty. Its recording<br/>
        /// and an analysis rerun answer 410. A list filter on a field the deleted<br/>
        /// session no longer shows (`conversation_status`, `end_reason`,<br/>
        /// `rejection_reason`, `caller_number`, `end_user_id`, `sip_call_id`,<br/>
        /// `call_sid`) does not match it. Billing and usage records are kept:<br/>
        /// deleting a session does not change what the call cost.
        /// </summary>
        /// <param name="sessionIds">
        /// IDs of the sessions to delete, between 1 and 100. One ID deletes one session. An ID listed more than once is handled once.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentSessionsDeleteResponse> CreateAgentSessionsDeleteAsync(
            global::System.Collections.Generic.IList<string> sessionIds,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}