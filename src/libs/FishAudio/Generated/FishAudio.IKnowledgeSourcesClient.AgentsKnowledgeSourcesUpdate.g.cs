#nullable enable

namespace FishAudio
{
    public partial interface IKnowledgeSourcesClient
    {
        /// <summary>
        /// Update Knowledge Source<br/>
        /// Rename the source and/or replace its content by uploading a new file in<br/>
        /// `source` (multipart). Replacing content increments `revision_number` while<br/>
        /// the id stays stable, and every attached agent's draft picks it up<br/>
        /// immediately; published versions pin the revision they were published with,<br/>
        /// so republish each affected agent to put the new content live — that<br/>
        /// two-step (sync content, republish) is the nightly content-sync recipe.<br/>
        /// Send `folder_id` to move the source into a knowledge folder, or<br/>
        /// `folder_id=root` to take it out of its folder; a move alone does not create<br/>
        /// a revision. Works the same for a private knowledge source, except that it<br/>
        /// cannot be put in a folder. Uploading the bytes the current revision already<br/>
        /// holds does not create a new revision.<br/>
        /// A source imported from a web page (`source_url` is set) can be renamed and<br/>
        /// moved, but not given a file: sending `source` returns 400. Its content<br/>
        /// changes through Refresh Knowledge Source, or by itself when<br/>
        /// `refresh_frequency` is `daily` or `weekly`.
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsKnowledgeSourcesUpdateResponse> AgentsKnowledgeSourcesUpdateAsync(
            string sourceId,

            global::FishAudio.AgentsKnowledgeSourcesUpdateRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Knowledge Source<br/>
        /// Rename the source and/or replace its content by uploading a new file in<br/>
        /// `source` (multipart). Replacing content increments `revision_number` while<br/>
        /// the id stays stable, and every attached agent's draft picks it up<br/>
        /// immediately; published versions pin the revision they were published with,<br/>
        /// so republish each affected agent to put the new content live — that<br/>
        /// two-step (sync content, republish) is the nightly content-sync recipe.<br/>
        /// Send `folder_id` to move the source into a knowledge folder, or<br/>
        /// `folder_id=root` to take it out of its folder; a move alone does not create<br/>
        /// a revision. Works the same for a private knowledge source, except that it<br/>
        /// cannot be put in a folder. Uploading the bytes the current revision already<br/>
        /// holds does not create a new revision.<br/>
        /// A source imported from a web page (`source_url` is set) can be renamed and<br/>
        /// moved, but not given a file: sending `source` returns 400. Its content<br/>
        /// changes through Refresh Knowledge Source, or by itself when<br/>
        /// `refresh_frequency` is `daily` or `weekly`.
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsKnowledgeSourcesUpdateResponse>> AgentsKnowledgeSourcesUpdateAsResponseAsync(
            string sourceId,

            global::FishAudio.AgentsKnowledgeSourcesUpdateRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Knowledge Source<br/>
        /// Rename the source and/or replace its content by uploading a new file in<br/>
        /// `source` (multipart). Replacing content increments `revision_number` while<br/>
        /// the id stays stable, and every attached agent's draft picks it up<br/>
        /// immediately; published versions pin the revision they were published with,<br/>
        /// so republish each affected agent to put the new content live — that<br/>
        /// two-step (sync content, republish) is the nightly content-sync recipe.<br/>
        /// Send `folder_id` to move the source into a knowledge folder, or<br/>
        /// `folder_id=root` to take it out of its folder; a move alone does not create<br/>
        /// a revision. Works the same for a private knowledge source, except that it<br/>
        /// cannot be put in a folder. Uploading the bytes the current revision already<br/>
        /// holds does not create a new revision.<br/>
        /// A source imported from a web page (`source_url` is set) can be renamed and<br/>
        /// moved, but not given a file: sending `source` returns 400. Its content<br/>
        /// changes through Refresh Knowledge Source, or by itself when<br/>
        /// `refresh_frequency` is `daily` or `weekly`.
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="source">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sourcename">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="description">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="refreshFrequency">
        /// Change how often the web page is read again by itself: `off`, `daily` or `weekly`. The next read is counted from now, and a refresh that was paused after failed reads starts again. Omit to leave it as it is. Any value but `off` for a source made from a file returns 400.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="folderId">
        /// Move the source into this knowledge folder, which must be in the source's own workspace. `root` (or an empty value) takes it out of its folder; omit to leave it where it is. Moving never creates a new revision. 404 if the folder does not exist there. A private knowledge source cannot be moved into a folder (400); `root` is accepted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsKnowledgeSourcesUpdateResponse> AgentsKnowledgeSourcesUpdateAsync(
            string sourceId,
            byte[]? source = default,
            string? sourcename = default,
            string? name = default,
            string? description = default,
            string? refreshFrequency = default,
            string? folderId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}