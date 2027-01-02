
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentKnowledgeSourcesRefreshResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_source_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string KnowledgeSourceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The knowledge folder this source is in; null at the root. Folders are managed with `/v1/agent/knowledge-folders`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("folder_id")]
        public string? FolderId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FileName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SizeBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chunk_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ChunkCount { get; set; }

        /// <summary>
        /// Increments every time the content is replaced. Drafts always use the newest revision; published versions pin the revision current at publish time, except where the agent config has `follows_latest` true for this source.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int RevisionNumber { get; set; }

        /// <summary>
        /// The web page this source was imported from; null for a source made from an uploaded file. Its text is what the page held when it was last read, and Refresh Knowledge Source reads it again.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_url")]
        public string? SourceUrl { get; set; }

        /// <summary>
        /// When the web page at `source_url` was last read, whether or not its text had changed. Null for a source made from a file.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_fetched_at")]
        public global::System.DateTime? LastFetchedAt { get; set; }

        /// <summary>
        /// How often the web page at `source_url` is read again by itself. `off` (the default) reads it only when Refresh Knowledge Source is called. While it is `daily` or `weekly`, sessions use the source's newest text without the agent being published again: see `knowledge_base.knowledge_sources[].follows_latest` on the agent config. Always `off` for a source made from a file.<br/>
        /// Default Value: off
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refresh_frequency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequencyJsonConverter))]
        public global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency? RefreshFrequency { get; set; }

        /// <summary>
        /// When the page is read next by the automatic refresh. Null while `refresh_frequency` is `off`, and while the refresh is paused after five failed reads in a row (`refresh_error` then says why). Refreshing by hand, or setting `refresh_frequency` again, resumes it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_refresh_at")]
        public global::System.DateTime? NextRefreshAt { get; set; }

        /// <summary>
        /// Why the last automatic read of the page did not replace the source's text, which stays what it was. Null after a read that worked.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refresh_error")]
        public string? RefreshError { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// The full current text content.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentKnowledgeSourcesRefreshResponse" /> class.
        /// </summary>
        /// <param name="knowledgeSourceId"></param>
        /// <param name="workspaceId"></param>
        /// <param name="name"></param>
        /// <param name="fileName"></param>
        /// <param name="sizeBytes"></param>
        /// <param name="chunkCount"></param>
        /// <param name="revisionNumber">
        /// Increments every time the content is replaced. Drafts always use the newest revision; published versions pin the revision current at publish time, except where the agent config has `follows_latest` true for this source.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="content">
        /// The full current text content.
        /// </param>
        /// <param name="description"></param>
        /// <param name="folderId">
        /// The knowledge folder this source is in; null at the root. Folders are managed with `/v1/agent/knowledge-folders`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sourceUrl">
        /// The web page this source was imported from; null for a source made from an uploaded file. Its text is what the page held when it was last read, and Refresh Knowledge Source reads it again.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="lastFetchedAt">
        /// When the web page at `source_url` was last read, whether or not its text had changed. Null for a source made from a file.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="refreshFrequency">
        /// How often the web page at `source_url` is read again by itself. `off` (the default) reads it only when Refresh Knowledge Source is called. While it is `daily` or `weekly`, sessions use the source's newest text without the agent being published again: see `knowledge_base.knowledge_sources[].follows_latest` on the agent config. Always `off` for a source made from a file.<br/>
        /// Default Value: off
        /// </param>
        /// <param name="nextRefreshAt">
        /// When the page is read next by the automatic refresh. Null while `refresh_frequency` is `off`, and while the refresh is paused after five failed reads in a row (`refresh_error` then says why). Refreshing by hand, or setting `refresh_frequency` again, resumes it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="refreshError">
        /// Why the last automatic read of the page did not replace the source's text, which stays what it was. Null after a read that worked.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentKnowledgeSourcesRefreshResponse(
            string knowledgeSourceId,
            string workspaceId,
            string name,
            string fileName,
            int sizeBytes,
            int chunkCount,
            int revisionNumber,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string content,
            string? description,
            string? folderId,
            string? sourceUrl,
            global::System.DateTime? lastFetchedAt,
            global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency? refreshFrequency,
            global::System.DateTime? nextRefreshAt,
            string? refreshError)
        {
            this.KnowledgeSourceId = knowledgeSourceId ?? throw new global::System.ArgumentNullException(nameof(knowledgeSourceId));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.FolderId = folderId;
            this.FileName = fileName ?? throw new global::System.ArgumentNullException(nameof(fileName));
            this.SizeBytes = sizeBytes;
            this.ChunkCount = chunkCount;
            this.RevisionNumber = revisionNumber;
            this.SourceUrl = sourceUrl;
            this.LastFetchedAt = lastFetchedAt;
            this.RefreshFrequency = refreshFrequency;
            this.NextRefreshAt = nextRefreshAt;
            this.RefreshError = refreshError;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentKnowledgeSourcesRefreshResponse" /> class.
        /// </summary>
        public CreateAgentKnowledgeSourcesRefreshResponse()
        {
        }

    }
}