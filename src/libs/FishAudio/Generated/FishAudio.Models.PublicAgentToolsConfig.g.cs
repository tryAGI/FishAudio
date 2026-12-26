
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentToolsConfig
    {
        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_ids")]
        public global::System.Collections.Generic.IList<string>? ToolIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_tools")]
        public global::FishAudio.AgentSystemToolsConfig? SystemTools { get; set; }

        /// <summary>
        /// Integration connections mounted on the agent. Each item is the snapshot taken when the connection was mounted: it carries no credentials and no live status, so read the connection (`connection_id`) for its current status. A published version lists what was mounted when it was published. Read-only: config updates cannot change it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("integrations")]
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentIntegration>? Integrations { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentToolsConfig" /> class.
        /// </summary>
        /// <param name="enabled">
        /// Default Value: true
        /// </param>
        /// <param name="toolIds"></param>
        /// <param name="systemTools"></param>
        /// <param name="integrations">
        /// Integration connections mounted on the agent. Each item is the snapshot taken when the connection was mounted: it carries no credentials and no live status, so read the connection (`connection_id`) for its current status. A published version lists what was mounted when it was published. Read-only: config updates cannot change it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentToolsConfig(
            bool? enabled,
            global::System.Collections.Generic.IList<string>? toolIds,
            global::FishAudio.AgentSystemToolsConfig? systemTools,
            global::System.Collections.Generic.IList<global::FishAudio.PublicAgentIntegration>? integrations)
        {
            this.Enabled = enabled;
            this.ToolIds = toolIds;
            this.SystemTools = systemTools;
            this.Integrations = integrations;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentToolsConfig" /> class.
        /// </summary>
        public PublicAgentToolsConfig()
        {
        }

    }
}