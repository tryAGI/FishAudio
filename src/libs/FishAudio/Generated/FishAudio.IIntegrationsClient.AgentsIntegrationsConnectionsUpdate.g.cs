#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Update Integration Connection<br/>
        /// Rename a connection or change its settings. Leave a field out to keep its<br/>
        /// value; sending `null` is a 422. `settings` is merged into the stored<br/>
        /// settings key by key rather than replacing them. A setting the provider<br/>
        /// knows is checked: a value of the wrong kind or out of range is a 422. A<br/>
        /// setting key the provider does not know is not rejected; it is stored as<br/>
        /// sent and has no effect on the connection's tools. Renaming also updates<br/>
        /// the connection name shown in the draft config of every agent that has it<br/>
        /// attached; published versions keep the name they were published with. Works<br/>
        /// on any of your team's connections, including Google Calendar ones<br/>
        /// connected in the dashboard.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{"name": "Front desk calendar (new)"}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse> AgentsIntegrationsConnectionsUpdateAsync(
            string connectionId,

            global::FishAudio.PublicIntegrationConnectionUpdate request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Integration Connection<br/>
        /// Rename a connection or change its settings. Leave a field out to keep its<br/>
        /// value; sending `null` is a 422. `settings` is merged into the stored<br/>
        /// settings key by key rather than replacing them. A setting the provider<br/>
        /// knows is checked: a value of the wrong kind or out of range is a 422. A<br/>
        /// setting key the provider does not know is not rejected; it is stored as<br/>
        /// sent and has no effect on the connection's tools. Renaming also updates<br/>
        /// the connection name shown in the draft config of every agent that has it<br/>
        /// attached; published versions keep the name they were published with. Works<br/>
        /// on any of your team's connections, including Google Calendar ones<br/>
        /// connected in the dashboard.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{"name": "Front desk calendar (new)"}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse>> AgentsIntegrationsConnectionsUpdateAsResponseAsync(
            string connectionId,

            global::FishAudio.PublicIntegrationConnectionUpdate request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Integration Connection<br/>
        /// Rename a connection or change its settings. Leave a field out to keep its<br/>
        /// value; sending `null` is a 422. `settings` is merged into the stored<br/>
        /// settings key by key rather than replacing them. A setting the provider<br/>
        /// knows is checked: a value of the wrong kind or out of range is a 422. A<br/>
        /// setting key the provider does not know is not rejected; it is stored as<br/>
        /// sent and has no effect on the connection's tools. Renaming also updates<br/>
        /// the connection name shown in the draft config of every agent that has it<br/>
        /// attached; published versions keep the name they were published with. Works<br/>
        /// on any of your team's connections, including Google Calendar ones<br/>
        /// connected in the dashboard.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="settings">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse> AgentsIntegrationsConnectionsUpdateAsync(
            string connectionId,
            string? name = default,
            object? settings = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}