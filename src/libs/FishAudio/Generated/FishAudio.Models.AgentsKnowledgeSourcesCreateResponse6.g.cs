
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsKnowledgeSourcesCreateResponse6
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"knowledge_source_url_exists"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string Reason { get; set; } = "knowledge_source_url_exists";

        /// <summary>
        /// The knowledge source that already holds this web page. Refresh it to read the page again.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_source_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string KnowledgeSourceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsKnowledgeSourcesCreateResponse6" /> class.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="message"></param>
        /// <param name="knowledgeSourceId">
        /// The knowledge source that already holds this web page. Refresh it to read the page again.
        /// </param>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsKnowledgeSourcesCreateResponse6(
            int status,
            string message,
            string knowledgeSourceId,
            string reason = "knowledge_source_url_exists")
        {
            this.Status = status;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Reason = reason;
            this.KnowledgeSourceId = knowledgeSourceId ?? throw new global::System.ArgumentNullException(nameof(knowledgeSourceId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsKnowledgeSourcesCreateResponse6" /> class.
        /// </summary>
        public AgentsKnowledgeSourcesCreateResponse6()
        {
        }

    }
}