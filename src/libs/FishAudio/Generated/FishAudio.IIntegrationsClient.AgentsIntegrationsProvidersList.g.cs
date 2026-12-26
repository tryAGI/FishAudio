#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// List Integration Providers<br/>
        /// List the third-party providers an agent can connect to: how each one<br/>
        /// authenticates, what the token form asks for, the tools it adds to an agent<br/>
        /// and the options it offers. `auth_kind` is how a new connection is made.<br/>
        /// With `api_key` or `bearer_token` you paste a token in Create Integration<br/>
        /// Connection, and `credential` says what the token form asks for. With<br/>
        /// `oauth2_authorization_code` the user signs in at the provider, which you<br/>
        /// start with Create Integration Authorization. A remote MCP server<br/>
        /// (`auth_kind` `mcp`) connects in the dashboard, by its address, and lists<br/>
        /// its own tools, so `tools` is empty for it here. A provider that moved from<br/>
        /// a token to OAuth keeps its `credential`, for the connections that were<br/>
        /// made with a token: they keep working and can still replace it. The<br/>
        /// catalogue is short, so it comes back in one page: `has_more` is always<br/>
        /// false.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-providers \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsProvidersListResponse> AgentsIntegrationsProvidersListAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Integration Providers<br/>
        /// List the third-party providers an agent can connect to: how each one<br/>
        /// authenticates, what the token form asks for, the tools it adds to an agent<br/>
        /// and the options it offers. `auth_kind` is how a new connection is made.<br/>
        /// With `api_key` or `bearer_token` you paste a token in Create Integration<br/>
        /// Connection, and `credential` says what the token form asks for. With<br/>
        /// `oauth2_authorization_code` the user signs in at the provider, which you<br/>
        /// start with Create Integration Authorization. A remote MCP server<br/>
        /// (`auth_kind` `mcp`) connects in the dashboard, by its address, and lists<br/>
        /// its own tools, so `tools` is empty for it here. A provider that moved from<br/>
        /// a token to OAuth keeps its `credential`, for the connections that were<br/>
        /// made with a token: they keep working and can still replace it. The<br/>
        /// catalogue is short, so it comes back in one page: `has_more` is always<br/>
        /// false.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-providers \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsIntegrationsProvidersListResponse>> AgentsIntegrationsProvidersListAsResponseAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}