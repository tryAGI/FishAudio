#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// List Integration Providers<br/>
        /// List the third-party providers an agent can connect to (calendars today):<br/>
        /// how each one authenticates, what the token form asks for, the tools it adds<br/>
        /// to an agent and the options it offers. A provider with a `credential` takes<br/>
        /// a pasted token; one without it connects through OAuth in the dashboard. The<br/>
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
        /// List the third-party providers an agent can connect to (calendars today):<br/>
        /// how each one authenticates, what the token form asks for, the tools it adds<br/>
        /// to an agent and the options it offers. A provider with a `credential` takes<br/>
        /// a pasted token; one without it connects through OAuth in the dashboard. The<br/>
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