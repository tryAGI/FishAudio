
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// An integration connection mounted on the agent, as it was when it was<br/>
    /// mounted. Read-only here: mount and unmount through the connection.
    /// </summary>
    public sealed partial class PublicAgentIntegration
    {
        /// <summary>
        /// The integration connection this mount uses. Read the connection for its live status; a mount keeps listing a connection that has since failed or been revoked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connection_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConnectionId { get; set; }

        /// <summary>
        /// Which provider the connection belongs to, e.g. `calcom`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProviderKey { get; set; }

        /// <summary>
        /// The connection's name when it was mounted (a rename refreshes it on the draft). Part of the mount snapshot, not a live read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connection_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConnectionName { get; set; }

        /// <summary>
        /// The provider account's email when it was mounted. Part of the mount snapshot, not a live read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AccountEmail { get; set; }

        /// <summary>
        /// The provider tools the agent may call through this mount.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> EnabledTools { get; set; }

        /// <summary>
        /// Whether the agent confirms with the caller before a tool that creates, changes or deletes something.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confirm_before_write")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ConfirmBeforeWrite { get; set; }

        /// <summary>
        /// Whether the agent says a short line while one of this mount's tools runs. `off` is also what a mount made before the setting existed reads as.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pre_tool_speech")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentIntegrationPreToolSpeech PreToolSpeech { get; set; }

        /// <summary>
        /// This mount's overrides of the connection's settings, as set when mounted. No credentials are stored here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("settings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Settings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentIntegration" /> class.
        /// </summary>
        /// <param name="connectionId">
        /// The integration connection this mount uses. Read the connection for its live status; a mount keeps listing a connection that has since failed or been revoked.
        /// </param>
        /// <param name="providerKey">
        /// Which provider the connection belongs to, e.g. `calcom`.
        /// </param>
        /// <param name="connectionName">
        /// The connection's name when it was mounted (a rename refreshes it on the draft). Part of the mount snapshot, not a live read.
        /// </param>
        /// <param name="accountEmail">
        /// The provider account's email when it was mounted. Part of the mount snapshot, not a live read.
        /// </param>
        /// <param name="enabledTools">
        /// The provider tools the agent may call through this mount.
        /// </param>
        /// <param name="confirmBeforeWrite">
        /// Whether the agent confirms with the caller before a tool that creates, changes or deletes something.
        /// </param>
        /// <param name="preToolSpeech">
        /// Whether the agent says a short line while one of this mount's tools runs. `off` is also what a mount made before the setting existed reads as.
        /// </param>
        /// <param name="settings">
        /// This mount's overrides of the connection's settings, as set when mounted. No credentials are stored here.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentIntegration(
            string connectionId,
            string providerKey,
            string connectionName,
            string accountEmail,
            global::System.Collections.Generic.IList<string> enabledTools,
            bool confirmBeforeWrite,
            global::FishAudio.AgentIntegrationPreToolSpeech preToolSpeech,
            object settings)
        {
            this.ConnectionId = connectionId ?? throw new global::System.ArgumentNullException(nameof(connectionId));
            this.ProviderKey = providerKey ?? throw new global::System.ArgumentNullException(nameof(providerKey));
            this.ConnectionName = connectionName ?? throw new global::System.ArgumentNullException(nameof(connectionName));
            this.AccountEmail = accountEmail ?? throw new global::System.ArgumentNullException(nameof(accountEmail));
            this.EnabledTools = enabledTools ?? throw new global::System.ArgumentNullException(nameof(enabledTools));
            this.ConfirmBeforeWrite = confirmBeforeWrite;
            this.PreToolSpeech = preToolSpeech ?? throw new global::System.ArgumentNullException(nameof(preToolSpeech));
            this.Settings = settings ?? throw new global::System.ArgumentNullException(nameof(settings));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentIntegration" /> class.
        /// </summary>
        public PublicAgentIntegration()
        {
        }

    }
}