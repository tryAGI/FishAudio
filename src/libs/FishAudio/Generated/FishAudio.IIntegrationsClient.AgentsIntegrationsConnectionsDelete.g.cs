#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Delete Integration Connection<br/>
        /// Delete a connection. It is refused with 409 while any agent's draft config<br/>
        /// still has it attached; detach it from those agents first (the 409 names<br/>
        /// them). A connection that only a published version still uses can be<br/>
        /// deleted, but calls on that version can no longer use its tools, and<br/>
        /// rolling back to it is refused with 409. The provider token is not revoked<br/>
        /// for connections created with a pasted token; revoke it at the provider.<br/>
        /// Deleting is permanent.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task AgentsIntegrationsConnectionsDeleteAsync(
            string connectionId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Integration Connection<br/>
        /// Delete a connection. It is refused with 409 while any agent's draft config<br/>
        /// still has it attached; detach it from those agents first (the 409 names<br/>
        /// them). A connection that only a published version still uses can be<br/>
        /// deleted, but calls on that version can no longer use its tools, and<br/>
        /// rolling back to it is refused with 409. The provider token is not revoked<br/>
        /// for connections created with a pasted token; revoke it at the provider.<br/>
        /// Deleting is permanent.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse> AgentsIntegrationsConnectionsDeleteAsResponseAsync(
            string connectionId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}