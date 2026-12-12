#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Replace Integration Connection Token<br/>
        /// Swap the token of a Cal.com or Calendly connection in place. The<br/>
        /// connection keeps its id and stays attached to its agents. Fish checks the<br/>
        /// new token with the provider first, read-only: it must belong to the same<br/>
        /// provider account, otherwise the call returns 422 with reason<br/>
        /// `account_mismatch` and the old token stays. A Google Calendar connection<br/>
        /// has no token to replace: it returns 422 with reason `oauth_connection`;<br/>
        /// reconnect it in the dashboard. A connection of another team returns 404.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PUT \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example/credentials \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{"credential": "your-new-cal-com-api-key"}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse> AgentsIntegrationsConnectionsUpdateCredentialsAsync(
            string connectionId,

            global::FishAudio.IntegrationCredentialReplacePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace Integration Connection Token<br/>
        /// Swap the token of a Cal.com or Calendly connection in place. The<br/>
        /// connection keeps its id and stays attached to its agents. Fish checks the<br/>
        /// new token with the provider first, read-only: it must belong to the same<br/>
        /// provider account, otherwise the call returns 422 with reason<br/>
        /// `account_mismatch` and the old token stays. A Google Calendar connection<br/>
        /// has no token to replace: it returns 422 with reason `oauth_connection`;<br/>
        /// reconnect it in the dashboard. A connection of another team returns 404.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PUT \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example/credentials \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{"credential": "your-new-cal-com-api-key"}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse>> AgentsIntegrationsConnectionsUpdateCredentialsAsResponseAsync(
            string connectionId,

            global::FishAudio.IntegrationCredentialReplacePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace Integration Connection Token<br/>
        /// Swap the token of a Cal.com or Calendly connection in place. The<br/>
        /// connection keeps its id and stays attached to its agents. Fish checks the<br/>
        /// new token with the provider first, read-only: it must belong to the same<br/>
        /// provider account, otherwise the call returns 422 with reason<br/>
        /// `account_mismatch` and the old token stays. A Google Calendar connection<br/>
        /// has no token to replace: it returns 422 with reason `oauth_connection`;<br/>
        /// reconnect it in the dashboard. A connection of another team returns 404.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="credential"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse> AgentsIntegrationsConnectionsUpdateCredentialsAsync(
            string connectionId,
            string credential,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}