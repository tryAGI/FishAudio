#nullable enable

namespace FishAudio
{
    public partial interface IKnowledgeSourcesClient
    {
        /// <summary>
        /// Refresh Knowledge Source<br/>
        /// Read the web page of a source imported with `url` again and store its<br/>
        /// text. `last_fetched_at` moves every time. `revision_number` goes up only<br/>
        /// when the page's text changed: then every attached agent's draft picks the<br/>
        /// new revision up, and published versions keep the revision they pinned<br/>
        /// until the agent is published again, exactly as after replacing a file.<br/>
        /// The exception is a published version whose config has `follows_latest` true<br/>
        /// for this source: its new sessions use the new revision without a publish.<br/>
        /// When the text is the same, nothing else changes.<br/>
        /// 400 for a source made from a file (it has no page to read), and 400 with<br/>
        /// the reason when the page cannot be read now, in which case the source<br/>
        /// keeps the content it had. A refresh that works also clears<br/>
        /// `refresh_error` and restarts a paused automatic refresh. Page imports and<br/>
        /// refreshes together are limited to 120 a minute per team (429).
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse> CreateAgentKnowledgeSourcesBySourceIdRefreshAsync(
            string sourceId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Refresh Knowledge Source<br/>
        /// Read the web page of a source imported with `url` again and store its<br/>
        /// text. `last_fetched_at` moves every time. `revision_number` goes up only<br/>
        /// when the page's text changed: then every attached agent's draft picks the<br/>
        /// new revision up, and published versions keep the revision they pinned<br/>
        /// until the agent is published again, exactly as after replacing a file.<br/>
        /// The exception is a published version whose config has `follows_latest` true<br/>
        /// for this source: its new sessions use the new revision without a publish.<br/>
        /// When the text is the same, nothing else changes.<br/>
        /// 400 for a source made from a file (it has no page to read), and 400 with<br/>
        /// the reason when the page cannot be read now, in which case the source<br/>
        /// keeps the content it had. A refresh that works also clears<br/>
        /// `refresh_error` and restarts a paused automatic refresh. Page imports and<br/>
        /// refreshes together are limited to 120 a minute per team (429).
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse>> CreateAgentKnowledgeSourcesBySourceIdRefreshAsResponseAsync(
            string sourceId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}