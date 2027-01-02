#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Detach Integration Connection from Agent<br/>
        /// Remove a connection from an agent's draft. It is a 404 when the agent does<br/>
        /// not have the connection attached ("Integration is not attached to this<br/>
        /// agent"), or when the agent is not in the connection's workspace.<br/>
        /// This writes the agent's draft: published versions keep the attachment until<br/>
        /// you publish again. The draft's `config_hash` changes, so a publish that<br/>
        /// still sends the earlier `expected_config_hash` gets a 409.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="agentId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example/agents/&lt;agent-id&gt; \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task AgentsIntegrationsConnectionsDetachAsync(
            string connectionId,
            string agentId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Detach Integration Connection from Agent<br/>
        /// Remove a connection from an agent's draft. It is a 404 when the agent does<br/>
        /// not have the connection attached ("Integration is not attached to this<br/>
        /// agent"), or when the agent is not in the connection's workspace.<br/>
        /// This writes the agent's draft: published versions keep the attachment until<br/>
        /// you publish again. The draft's `config_hash` changes, so a publish that<br/>
        /// still sends the earlier `expected_config_hash` gets a 409.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="agentId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example/agents/&lt;agent-id&gt; \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse> AgentsIntegrationsConnectionsDetachAsResponseAsync(
            string connectionId,
            string agentId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}