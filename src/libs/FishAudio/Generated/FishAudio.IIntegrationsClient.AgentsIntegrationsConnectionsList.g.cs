#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// List Integration Connections<br/>
        /// List your team's integration connections across all workspaces, newest<br/>
        /// first. Each connection says which workspace it lives in and which agents<br/>
        /// have it attached (`used_by`, counted within the connection's own<br/>
        /// workspace). Credentials are never returned. Filter with `provider_key`.<br/>
        /// Paginate with `cursor` (follow `next_cursor` while `has_more` is true) or<br/>
        /// with `page` for offset pagination with a `total` count — the two are<br/>
        /// mutually exclusive.
        /// </summary>
        /// <param name="providerKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="page">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="includeTotal">
        /// Default Value: false
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 30
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url 'https://api.fish.audio/v1/agent/integration-connections?provider_key=calcom' \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsListResponse> AgentsIntegrationsConnectionsListAsync(
            string? providerKey = default,
            string? cursor = default,
            int? page = default,
            bool? includeTotal = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Integration Connections<br/>
        /// List your team's integration connections across all workspaces, newest<br/>
        /// first. Each connection says which workspace it lives in and which agents<br/>
        /// have it attached (`used_by`, counted within the connection's own<br/>
        /// workspace). Credentials are never returned. Filter with `provider_key`.<br/>
        /// Paginate with `cursor` (follow `next_cursor` while `has_more` is true) or<br/>
        /// with `page` for offset pagination with a `total` count — the two are<br/>
        /// mutually exclusive.
        /// </summary>
        /// <param name="providerKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="page">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="includeTotal">
        /// Default Value: false
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 30
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url 'https://api.fish.audio/v1/agent/integration-connections?provider_key=calcom' \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsIntegrationsConnectionsListResponse>> AgentsIntegrationsConnectionsListAsResponseAsync(
            string? providerKey = default,
            string? cursor = default,
            int? page = default,
            bool? includeTotal = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}