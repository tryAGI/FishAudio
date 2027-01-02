
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentKnowledgeSourceSnapshot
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
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_name")]
        public string? FileName { get; set; }

        /// <summary>
        /// The revision this config pins. On the draft it is the source's current revision as of the last save; on a published version it is the revision frozen at publish time, which is the one live calls retrieve from unless `follows_latest` is true.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision_number")]
        public int? RevisionNumber { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("chunk_count")]
        public int? ChunkCount { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size_bytes")]
        public long? SizeBytes { get; set; }

        /// <summary>
        /// True for a source imported from a web page whose `refresh_frequency` was `daily` or `weekly` when this config was saved. Sessions of this config then use the source's newest revision, not `revision_number`: a page that was refreshed needs no publish. A session keeps the revision it started with. Turning the automatic refresh on or off is a change to the draft like any other, and reaches live sessions with the next publish.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("follows_latest")]
        public bool? FollowsLatest { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentKnowledgeSourceSnapshot" /> class.
        /// </summary>
        /// <param name="knowledgeSourceId"></param>
        /// <param name="name"></param>
        /// <param name="fileName"></param>
        /// <param name="revisionNumber">
        /// The revision this config pins. On the draft it is the source's current revision as of the last save; on a published version it is the revision frozen at publish time, which is the one live calls retrieve from unless `follows_latest` is true.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="chunkCount">
        /// Default Value: 0
        /// </param>
        /// <param name="sizeBytes">
        /// Default Value: 0
        /// </param>
        /// <param name="followsLatest">
        /// True for a source imported from a web page whose `refresh_frequency` was `daily` or `weekly` when this config was saved. Sessions of this config then use the source's newest revision, not `revision_number`: a page that was refreshed needs no publish. A session keeps the revision it started with. Turning the automatic refresh on or off is a change to the draft like any other, and reaches live sessions with the next publish.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentKnowledgeSourceSnapshot(
            string knowledgeSourceId,
            string? name,
            string? fileName,
            int? revisionNumber,
            int? chunkCount,
            long? sizeBytes,
            bool? followsLatest)
        {
            this.KnowledgeSourceId = knowledgeSourceId ?? throw new global::System.ArgumentNullException(nameof(knowledgeSourceId));
            this.Name = name;
            this.FileName = fileName;
            this.RevisionNumber = revisionNumber;
            this.ChunkCount = chunkCount;
            this.SizeBytes = sizeBytes;
            this.FollowsLatest = followsLatest;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentKnowledgeSourceSnapshot" /> class.
        /// </summary>
        public PublicAgentKnowledgeSourceSnapshot()
        {
        }

    }
}