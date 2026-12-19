#nullable enable

namespace FishAudio
{
    public partial interface IKnowledgeSourcesClient
    {
        /// <summary>
        /// List Knowledge Sources<br/>
        /// List your team's knowledge sources, newest first: the shared ones and the<br/>
        /// private ones that belong to a single agent, with no field telling them<br/>
        /// apart. Paginate with `cursor` (follow `next_cursor` while `has_more` is<br/>
        /// true) or with `page` for offset pagination with a `total` count — the two<br/>
        /// are mutually exclusive. Filter by folder with `folder_id=&lt;id&gt;`, which lists<br/>
        /// shared sources only (private ones are never in a folder); with<br/>
        /// `folder_id=root` or no `folder_id` you get every source, and the ones<br/>
        /// outside any folder have a null `folder_id`.
        /// </summary>
        /// <param name="search">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="folderId">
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
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsKnowledgeSourcesListResponse> AgentsKnowledgeSourcesListAsync(
            string? search = default,
            string? folderId = default,
            string? cursor = default,
            int? page = default,
            bool? includeTotal = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Knowledge Sources<br/>
        /// List your team's knowledge sources, newest first: the shared ones and the<br/>
        /// private ones that belong to a single agent, with no field telling them<br/>
        /// apart. Paginate with `cursor` (follow `next_cursor` while `has_more` is<br/>
        /// true) or with `page` for offset pagination with a `total` count — the two<br/>
        /// are mutually exclusive. Filter by folder with `folder_id=&lt;id&gt;`, which lists<br/>
        /// shared sources only (private ones are never in a folder); with<br/>
        /// `folder_id=root` or no `folder_id` you get every source, and the ones<br/>
        /// outside any folder have a null `folder_id`.
        /// </summary>
        /// <param name="search">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="folderId">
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
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsKnowledgeSourcesListResponse>> AgentsKnowledgeSourcesListAsResponseAsync(
            string? search = default,
            string? folderId = default,
            string? cursor = default,
            int? page = default,
            bool? includeTotal = default,
            int? pageSize = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}