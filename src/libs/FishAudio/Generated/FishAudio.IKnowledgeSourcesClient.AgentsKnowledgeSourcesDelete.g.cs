#nullable enable

namespace FishAudio
{
    public partial interface IKnowledgeSourcesClient
    {
        /// <summary>
        /// Delete Knowledge Source<br/>
        /// Delete a knowledge source, shared or private. It is archived: reads of it<br/>
        /// return 404, and it is taken off the draft of every agent that had it (a<br/>
        /// private one, off its own agent's draft). Agents already published keep<br/>
        /// using it until they are published again, so a live agent does not change<br/>
        /// under you; to take it off a live agent right away, publish that agent<br/>
        /// again (any other unpublished changes in its draft go live with it).<br/>
        /// `GET /v1/agent/knowledge-sources/{source_id}/agents` lists the agents using<br/>
        /// it before you delete.
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task AgentsKnowledgeSourcesDeleteAsync(
            string sourceId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Knowledge Source<br/>
        /// Delete a knowledge source, shared or private. It is archived: reads of it<br/>
        /// return 404, and it is taken off the draft of every agent that had it (a<br/>
        /// private one, off its own agent's draft). Agents already published keep<br/>
        /// using it until they are published again, so a live agent does not change<br/>
        /// under you; to take it off a live agent right away, publish that agent<br/>
        /// again (any other unpublished changes in its draft go live with it).<br/>
        /// `GET /v1/agent/knowledge-sources/{source_id}/agents` lists the agents using<br/>
        /// it before you delete.
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse> AgentsKnowledgeSourcesDeleteAsResponseAsync(
            string sourceId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}