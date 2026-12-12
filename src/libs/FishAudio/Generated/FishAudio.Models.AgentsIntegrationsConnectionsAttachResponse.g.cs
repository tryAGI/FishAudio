
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsIntegrationsConnectionsAttachResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connection_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConnectionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProviderKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connection_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConnectionName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AccountEmail { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> EnabledTools { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confirm_before_write")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ConfirmBeforeWrite { get; set; }

        /// <summary>
        /// What the caller hears as one of this attachment's tools starts, one setting for all of them. `auto` (the default for a new attachment): the platform decides for each call whether a line is worth saying, and the model writes the line when one is said. `off`: nothing (what an attachment made before this field reads as).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pre_tool_speech")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentIntegrationPreToolSpeech PreToolSpeech { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("settings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Settings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsIntegrationsConnectionsAttachResponse" /> class.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="providerKey"></param>
        /// <param name="connectionName"></param>
        /// <param name="accountEmail"></param>
        /// <param name="enabledTools"></param>
        /// <param name="confirmBeforeWrite"></param>
        /// <param name="preToolSpeech">
        /// What the caller hears as one of this attachment's tools starts, one setting for all of them. `auto` (the default for a new attachment): the platform decides for each call whether a line is worth saying, and the model writes the line when one is said. `off`: nothing (what an attachment made before this field reads as).
        /// </param>
        /// <param name="settings"></param>
        /// <param name="agentId"></param>
        /// <param name="status">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsIntegrationsConnectionsAttachResponse(
            string connectionId,
            string providerKey,
            string connectionName,
            string accountEmail,
            global::System.Collections.Generic.IList<string> enabledTools,
            bool confirmBeforeWrite,
            global::FishAudio.AgentIntegrationPreToolSpeech preToolSpeech,
            object settings,
            string agentId,
            global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus? status)
        {
            this.ConnectionId = connectionId ?? throw new global::System.ArgumentNullException(nameof(connectionId));
            this.ProviderKey = providerKey ?? throw new global::System.ArgumentNullException(nameof(providerKey));
            this.ConnectionName = connectionName ?? throw new global::System.ArgumentNullException(nameof(connectionName));
            this.AccountEmail = accountEmail ?? throw new global::System.ArgumentNullException(nameof(accountEmail));
            this.Status = status;
            this.EnabledTools = enabledTools ?? throw new global::System.ArgumentNullException(nameof(enabledTools));
            this.ConfirmBeforeWrite = confirmBeforeWrite;
            this.PreToolSpeech = preToolSpeech ?? throw new global::System.ArgumentNullException(nameof(preToolSpeech));
            this.Settings = settings ?? throw new global::System.ArgumentNullException(nameof(settings));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsIntegrationsConnectionsAttachResponse" /> class.
        /// </summary>
        public AgentsIntegrationsConnectionsAttachResponse()
        {
        }

    }
}