#nullable enable

namespace FishAudio
{
    public partial interface IKnowledgeSourcesClient
    {
        /// <summary>
        /// Create Knowledge Source<br/>
        /// Upload a plain-text or Markdown file (UTF-8, up to 1 MB) as a knowledge<br/>
        /// source. Send `multipart/form-data` with the file in `source`; `name`<br/>
        /// defaults to the file name.<br/>
        /// Or import a public web page: send its address in `url` instead of a file.<br/>
        /// The page is fetched during the request and its text becomes the source's<br/>
        /// content; `name` defaults to the page's title, and `source_url` keeps the<br/>
        /// address. Send `refresh_frequency` (`daily` or `weekly`) to have the page<br/>
        /// read again by itself; without it the source changes only when Refresh<br/>
        /// Knowledge Source is called. Page imports and refreshes together are<br/>
        /// limited to 120 a minute per team (429).<br/>
        /// A web page is imported once per place: the shared sources of a workspace<br/>
        /// are one place, and the private sources of each agent another. Importing<br/>
        /// an address whose page is already a source there returns 409 with<br/>
        /// `reason: knowledge_source_url_exists` and the existing source's id in<br/>
        /// `knowledge_source_id`, and nothing is created; call Refresh Knowledge Source on<br/>
        /// that source to read the page again. Two addresses are one page when they<br/>
        /// differ only in `http`/`https`, a slash at the end, the `#` fragment,<br/>
        /// tracking parameters (`utm_*`, `gclid`, `fbclid` and the like), or<br/>
        /// capitals in the host name.<br/>
        /// To import a whole website, call this once per page, a second or so apart.<br/>
        /// Without `agent_id` it creates a shared knowledge source: send `folder_id`<br/>
        /// to put it in a knowledge folder (otherwise it is created outside any<br/>
        /// folder; `folder_id=root` says so explicitly), and attach it to agents via<br/>
        /// the agent config's `knowledge_base.knowledge_source_ids`.<br/>
        /// With `agent_id` it creates a private knowledge source of that agent and<br/>
        /// mounts it on the agent's draft, so there is nothing to attach afterwards;<br/>
        /// publish the agent to put it live. Private sources cannot go in a folder.<br/>
        /// Omit `folder_id`, pass `root`, or pass an empty string.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsKnowledgeSourcesCreateResponse> AgentsKnowledgeSourcesCreateAsync(

            global::FishAudio.AgentsKnowledgeSourcesCreateRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Knowledge Source<br/>
        /// Upload a plain-text or Markdown file (UTF-8, up to 1 MB) as a knowledge<br/>
        /// source. Send `multipart/form-data` with the file in `source`; `name`<br/>
        /// defaults to the file name.<br/>
        /// Or import a public web page: send its address in `url` instead of a file.<br/>
        /// The page is fetched during the request and its text becomes the source's<br/>
        /// content; `name` defaults to the page's title, and `source_url` keeps the<br/>
        /// address. Send `refresh_frequency` (`daily` or `weekly`) to have the page<br/>
        /// read again by itself; without it the source changes only when Refresh<br/>
        /// Knowledge Source is called. Page imports and refreshes together are<br/>
        /// limited to 120 a minute per team (429).<br/>
        /// A web page is imported once per place: the shared sources of a workspace<br/>
        /// are one place, and the private sources of each agent another. Importing<br/>
        /// an address whose page is already a source there returns 409 with<br/>
        /// `reason: knowledge_source_url_exists` and the existing source's id in<br/>
        /// `knowledge_source_id`, and nothing is created; call Refresh Knowledge Source on<br/>
        /// that source to read the page again. Two addresses are one page when they<br/>
        /// differ only in `http`/`https`, a slash at the end, the `#` fragment,<br/>
        /// tracking parameters (`utm_*`, `gclid`, `fbclid` and the like), or<br/>
        /// capitals in the host name.<br/>
        /// To import a whole website, call this once per page, a second or so apart.<br/>
        /// Without `agent_id` it creates a shared knowledge source: send `folder_id`<br/>
        /// to put it in a knowledge folder (otherwise it is created outside any<br/>
        /// folder; `folder_id=root` says so explicitly), and attach it to agents via<br/>
        /// the agent config's `knowledge_base.knowledge_source_ids`.<br/>
        /// With `agent_id` it creates a private knowledge source of that agent and<br/>
        /// mounts it on the agent's draft, so there is nothing to attach afterwards;<br/>
        /// publish the agent to put it live. Private sources cannot go in a folder.<br/>
        /// Omit `folder_id`, pass `root`, or pass an empty string.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsKnowledgeSourcesCreateResponse>> AgentsKnowledgeSourcesCreateAsResponseAsync(

            global::FishAudio.AgentsKnowledgeSourcesCreateRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Knowledge Source<br/>
        /// Upload a plain-text or Markdown file (UTF-8, up to 1 MB) as a knowledge<br/>
        /// source. Send `multipart/form-data` with the file in `source`; `name`<br/>
        /// defaults to the file name.<br/>
        /// Or import a public web page: send its address in `url` instead of a file.<br/>
        /// The page is fetched during the request and its text becomes the source's<br/>
        /// content; `name` defaults to the page's title, and `source_url` keeps the<br/>
        /// address. Send `refresh_frequency` (`daily` or `weekly`) to have the page<br/>
        /// read again by itself; without it the source changes only when Refresh<br/>
        /// Knowledge Source is called. Page imports and refreshes together are<br/>
        /// limited to 120 a minute per team (429).<br/>
        /// A web page is imported once per place: the shared sources of a workspace<br/>
        /// are one place, and the private sources of each agent another. Importing<br/>
        /// an address whose page is already a source there returns 409 with<br/>
        /// `reason: knowledge_source_url_exists` and the existing source's id in<br/>
        /// `knowledge_source_id`, and nothing is created; call Refresh Knowledge Source on<br/>
        /// that source to read the page again. Two addresses are one page when they<br/>
        /// differ only in `http`/`https`, a slash at the end, the `#` fragment,<br/>
        /// tracking parameters (`utm_*`, `gclid`, `fbclid` and the like), or<br/>
        /// capitals in the host name.<br/>
        /// To import a whole website, call this once per page, a second or so apart.<br/>
        /// Without `agent_id` it creates a shared knowledge source: send `folder_id`<br/>
        /// to put it in a knowledge folder (otherwise it is created outside any<br/>
        /// folder; `folder_id=root` says so explicitly), and attach it to agents via<br/>
        /// the agent config's `knowledge_base.knowledge_source_ids`.<br/>
        /// With `agent_id` it creates a private knowledge source of that agent and<br/>
        /// mounts it on the agent's draft, so there is nothing to attach afterwards;<br/>
        /// publish the agent to put it live. Private sources cannot go in a folder.<br/>
        /// Omit `folder_id`, pass `root`, or pass an empty string.
        /// </summary>
        /// <param name="source">
        /// The file to import: plain text or Markdown, UTF-8, up to 1 MB. Send this or `url`, not both (422).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sourcename">
        /// The file to import: plain text or Markdown, UTF-8, up to 1 MB. Send this or `url`, not both (422).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="url">
        /// The address of a public web page to import instead of a file. The page is fetched once, now, and its text is stored as the source's content: headings, lists and tables are kept, scripts are not run. An address without a scheme is read as https. Send this or `source`, not both (422). 400 with the reason when the page cannot be imported: it cannot be reached, needs a sign-in, is not a web page, its robots.txt does not allow `FishAudioBot`, it has almost no text without JavaScript, or its text is over 1 MB.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="refreshFrequency">
        /// How often the web page is read again by itself: `off` (the default), `daily` or `weekly`. Only for a source imported with `url`; any value but `off` with a file returns 400. While it is `daily` or `weekly`, sessions use the source's newest text without the agent being published again.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="description"></param>
        /// <param name="folderId">
        /// If you pass `agent_id`, passing a folder ID returns 400. Omit `folder_id`, pass `root`, or pass an empty string to leave the source outside any folder. For a shared source, you can pass a folder ID from your default workspace. If the folder does not exist there, the request returns 404.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentId">
        /// Create the source as a private knowledge source of this agent, in the agent's own workspace: it is appended to the agent's draft `knowledge_base.knowledge_source_ids` and the draft's `knowledge_base.enabled` is turned on. It reaches the live agent only after the next publish. 404 if the agent does not exist in your team; 400 if the draft already holds the maximum of 100 knowledge sources (nothing is created). Omit it to create a shared knowledge source in your default workspace.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsKnowledgeSourcesCreateResponse> AgentsKnowledgeSourcesCreateAsync(
            byte[]? source = default,
            string? sourcename = default,
            string? url = default,
            string? refreshFrequency = default,
            string? name = default,
            string? description = default,
            string? folderId = default,
            string? agentId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}