
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where an agent came from: the template and the template revision.
    /// </summary>
    public sealed partial class PublicAgentTemplateRef
    {
        /// <summary>
        /// Identifier of the template the agent was created from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// Template revision the agent was created from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTemplateRef" /> class.
        /// </summary>
        /// <param name="key">
        /// Identifier of the template the agent was created from.
        /// </param>
        /// <param name="version">
        /// Template revision the agent was created from.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentTemplateRef(
            string key,
            int version)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTemplateRef" /> class.
        /// </summary>
        public PublicAgentTemplateRef()
        {
        }

    }
}