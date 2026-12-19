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
        /// Without `agent_id` it creates a shared knowledge source: send `folder_id`<br/>
        /// to put it in a knowledge folder (otherwise it is created outside any<br/>
        /// folder; `folder_id=root` says so explicitly), and attach it to agents via<br/>
        /// the agent config's `knowledge_base.knowledge_source_ids`.<br/>
        /// With `agent_id` it creates a private knowledge source of that agent and<br/>
        /// mounts it on the agent's draft, so there is nothing to attach afterwards;<br/>
        /// publish the agent to put it live. Private sources cannot go in a folder.<br/>
        /// Omit `folder_id`, pass `root`, or pass an empty string.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="sourcename"></param>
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
            byte[] source,
            string sourcename,
            string? name = default,
            string? description = default,
            string? folderId = default,
            string? agentId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Knowledge Source<br/>
        /// Upload a plain-text or Markdown file (UTF-8, up to 1 MB) as a knowledge<br/>
        /// source. Send `multipart/form-data` with the file in `source`; `name`<br/>
        /// defaults to the file name.<br/>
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
        /// The stream to send as the multipart 'source' file part.
        /// </param>
        /// <param name="sourcename"></param>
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
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsKnowledgeSourcesCreateResponse> AgentsKnowledgeSourcesCreateAsync(
            global::System.IO.Stream source,
            string sourcename,
            string? name = default,
            string? description = default,
            string? folderId = default,
            string? agentId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Knowledge Source<br/>
        /// Upload a plain-text or Markdown file (UTF-8, up to 1 MB) as a knowledge<br/>
        /// source. Send `multipart/form-data` with the file in `source`; `name`<br/>
        /// defaults to the file name.<br/>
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
        /// The stream to send as the multipart 'source' file part.
        /// </param>
        /// <param name="sourcename"></param>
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
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsKnowledgeSourcesCreateResponse>> AgentsKnowledgeSourcesCreateAsResponseAsync(
            global::System.IO.Stream source,
            string sourcename,
            string? name = default,
            string? description = default,
            string? folderId = default,
            string? agentId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}