
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsKnowledgeSourcesCreateRequest
    {
        /// <summary>
        /// The file to import: plain text or Markdown, UTF-8, up to 1 MB. Send this or `url`, not both (422).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public byte[]? Source { get; set; }

        /// <summary>
        /// The file to import: plain text or Markdown, UTF-8, up to 1 MB. Send this or `url`, not both (422).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourcename")]
        public string? Sourcename { get; set; }

        /// <summary>
        /// The address of a public web page to import instead of a file. The page is fetched once, now, and its text is stored as the source's content: headings, lists and tables are kept, scripts are not run. An address without a scheme is read as https. Send this or `source`, not both (422). 400 with the reason when the page cannot be imported: it cannot be reached, needs a sign-in, is not a web page, its robots.txt does not allow `FishAudioBot`, it has almost no text without JavaScript, or its text is over 1 MB.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// How often the web page is read again by itself: `off` (the default), `daily` or `weekly`. Only for a source imported with `url`; any value but `off` with a file returns 400. While it is `daily` or `weekly`, sessions use the source's newest text without the agent being published again.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refresh_frequency")]
        public string? RefreshFrequency { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// If you pass `agent_id`, passing a folder ID returns 400. Omit `folder_id`, pass `root`, or pass an empty string to leave the source outside any folder. For a shared source, you can pass a folder ID from your default workspace. If the folder does not exist there, the request returns 404.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("folder_id")]
        public string? FolderId { get; set; }

        /// <summary>
        /// Create the source as a private knowledge source of this agent, in the agent's own workspace: it is appended to the agent's draft `knowledge_base.knowledge_source_ids` and the draft's `knowledge_base.enabled` is turned on. It reaches the live agent only after the next publish. 404 if the agent does not exist in your team; 400 if the draft already holds the maximum of 100 knowledge sources (nothing is created). Omit it to create a shared knowledge source in your default workspace.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsKnowledgeSourcesCreateRequest" /> class.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsKnowledgeSourcesCreateRequest(
            byte[]? source,
            string? sourcename,
            string? url,
            string? refreshFrequency,
            string? name,
            string? description,
            string? folderId,
            string? agentId)
        {
            this.Source = source;
            this.Sourcename = sourcename;
            this.Url = url;
            this.RefreshFrequency = refreshFrequency;
            this.Name = name;
            this.Description = description;
            this.FolderId = folderId;
            this.AgentId = agentId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsKnowledgeSourcesCreateRequest" /> class.
        /// </summary>
        public AgentsKnowledgeSourcesCreateRequest()
        {
        }

    }
}