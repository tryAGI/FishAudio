#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Replace Integration Connection Token<br/>
        /// Send `credentials` with the fields to change, or `credential` for a single<br/>
        /// token. Omitted fields retain their values. The account, authentication<br/>
        /// method, connection ID and attachments stay the same. Rejected credentials<br/>
        /// leave the original connection intact, and the 422 carries `reason` and<br/>
        /// `field` as Create Integration Connection does. A different account returns<br/>
        /// 422 with reason `account_mismatch`. Reconnect Google Calendar in the<br/>
        /// dashboard.<br/>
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
        /// Send `credentials` with the fields to change, or `credential` for a single<br/>
        /// token. Omitted fields retain their values. The account, authentication<br/>
        /// method, connection ID and attachments stay the same. Rejected credentials<br/>
        /// leave the original connection intact, and the 422 carries `reason` and<br/>
        /// `field` as Create Integration Connection does. A different account returns<br/>
        /// 422 with reason `account_mismatch`. Reconnect Google Calendar in the<br/>
        /// dashboard.<br/>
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
        /// Send `credentials` with the fields to change, or `credential` for a single<br/>
        /// token. Omitted fields retain their values. The account, authentication<br/>
        /// method, connection ID and attachments stay the same. Rejected credentials<br/>
        /// leave the original connection intact, and the 422 carries `reason` and<br/>
        /// `field` as Create Integration Connection does. A different account returns<br/>
        /// 422 with reason `account_mismatch`. Reconnect Google Calendar in the<br/>
        /// dashboard.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="credential">
        /// The token of a provider that takes a single one. The same as sending it in `credentials` under `token`. Send `credential` or `credentials`, not both.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="credentials">
        /// The values of the provider's connect form by field key (the provider's `credential.fields`). Secret fields are stored encrypted and never returned. A field left out keeps the value the connection has.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse> AgentsIntegrationsConnectionsUpdateCredentialsAsync(
            string connectionId,
            string? credential = default,
            global::System.Collections.Generic.Dictionary<string, string>? credentials = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}