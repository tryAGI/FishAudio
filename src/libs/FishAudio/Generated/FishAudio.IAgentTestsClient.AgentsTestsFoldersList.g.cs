#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// List Test Folders<br/>
        /// List your team's test folders across all workspaces, newest first. A<br/>
        /// folder holds tests, one level deep, and is shared by every agent of its<br/>
        /// workspace. Folder names are unique per workspace, so two workspaces can<br/>
        /// each have a "Billing" folder. Tell them apart by `workspace_id`. Paginate<br/>
        /// with `cursor` (follow `next_cursor` while `has_more` is true) or with<br/>
        /// `page` for offset pagination with a `total` count. The two are mutually<br/>
        /// exclusive. To list the tests in a folder, call<br/>
        /// `GET /v1/agent/tests?folder_id=&lt;folder_id&gt;`, and pass `include_total=true`<br/>
        /// there for a count.
        /// </summary>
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
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsTestsFoldersListResponse> AgentsTestsFoldersListAsync(
            string? cursor = default,
            int? page = default,
            bool? includeTotal = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Test Folders<br/>
        /// List your team's test folders across all workspaces, newest first. A<br/>
        /// folder holds tests, one level deep, and is shared by every agent of its<br/>
        /// workspace. Folder names are unique per workspace, so two workspaces can<br/>
        /// each have a "Billing" folder. Tell them apart by `workspace_id`. Paginate<br/>
        /// with `cursor` (follow `next_cursor` while `has_more` is true) or with<br/>
        /// `page` for offset pagination with a `total` count. The two are mutually<br/>
        /// exclusive. To list the tests in a folder, call<br/>
        /// `GET /v1/agent/tests?folder_id=&lt;folder_id&gt;`, and pass `include_total=true`<br/>
        /// there for a count.
        /// </summary>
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
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsTestsFoldersListResponse>> AgentsTestsFoldersListAsResponseAsync(
            string? cursor = default,
            int? page = default,
            bool? includeTotal = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}