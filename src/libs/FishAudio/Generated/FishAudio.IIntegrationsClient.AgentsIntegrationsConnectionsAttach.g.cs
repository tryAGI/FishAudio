#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Attach Integration Connection to Agent<br/>
        /// Attach a connection to an agent, or change the settings of an attachment<br/>
        /// the agent already has. The agent must be in the connection's workspace,<br/>
        /// otherwise it is a 404 "Agent not found".<br/>
        /// A new attachment starts from defaults for the fields you leave out: the<br/>
        /// provider's default tools enabled, `confirm_before_write` true and<br/>
        /// `pre_tool_speech` `{"mode": "auto"}`. For an existing attachment only the<br/>
        /// fields you send change; `settings` is merged into the stored settings.<br/>
        /// Send `{}` to attach with all defaults. A null value is rejected (omit the<br/>
        /// field to keep it), and so are unknown tool names and<br/>
        /// `pre_tool_speech.mode: "static"`.<br/>
        /// This writes the agent's draft, like the config PATCH: calls use the<br/>
        /// attachment after you publish the agent. The draft's `config_hash` changes,<br/>
        /// so a publish that still sends the earlier `expected_config_hash` gets a<br/>
        /// 409. Read what an agent has attached from `tools.integrations` in its<br/>
        /// config.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PUT \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example/agents/&lt;agent-id&gt; \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "enabled_tools": ["get_available_slots", "create_booking"],<br/>
        ///     "confirm_before_write": true,<br/>
        ///     "pre_tool_speech": {"mode": "auto"}<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsAttachResponse> AgentsIntegrationsConnectionsAttachAsync(
            string connectionId,
            string agentId,

            global::FishAudio.PublicIntegrationAttachPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Attach Integration Connection to Agent<br/>
        /// Attach a connection to an agent, or change the settings of an attachment<br/>
        /// the agent already has. The agent must be in the connection's workspace,<br/>
        /// otherwise it is a 404 "Agent not found".<br/>
        /// A new attachment starts from defaults for the fields you leave out: the<br/>
        /// provider's default tools enabled, `confirm_before_write` true and<br/>
        /// `pre_tool_speech` `{"mode": "auto"}`. For an existing attachment only the<br/>
        /// fields you send change; `settings` is merged into the stored settings.<br/>
        /// Send `{}` to attach with all defaults. A null value is rejected (omit the<br/>
        /// field to keep it), and so are unknown tool names and<br/>
        /// `pre_tool_speech.mode: "static"`.<br/>
        /// This writes the agent's draft, like the config PATCH: calls use the<br/>
        /// attachment after you publish the agent. The draft's `config_hash` changes,<br/>
        /// so a publish that still sends the earlier `expected_config_hash` gets a<br/>
        /// 409. Read what an agent has attached from `tools.integrations` in its<br/>
        /// config.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PUT \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections/conn_example/agents/&lt;agent-id&gt; \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "enabled_tools": ["get_available_slots", "create_booking"],<br/>
        ///     "confirm_before_write": true,<br/>
        ///     "pre_tool_speech": {"mode": "auto"}<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsIntegrationsConnectionsAttachResponse>> AgentsIntegrationsConnectionsAttachAsResponseAsync(
            string connectionId,
            string agentId,

            global::FishAudio.PublicIntegrationAttachPayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Attach Integration Connection to Agent<br/>
        /// Attach a connection to an agent, or change the settings of an attachment<br/>
        /// the agent already has. The agent must be in the connection's workspace,<br/>
        /// otherwise it is a 404 "Agent not found".<br/>
        /// A new attachment starts from defaults for the fields you leave out: the<br/>
        /// provider's default tools enabled, `confirm_before_write` true and<br/>
        /// `pre_tool_speech` `{"mode": "auto"}`. For an existing attachment only the<br/>
        /// fields you send change; `settings` is merged into the stored settings.<br/>
        /// Send `{}` to attach with all defaults. A null value is rejected (omit the<br/>
        /// field to keep it), and so are unknown tool names and<br/>
        /// `pre_tool_speech.mode: "static"`.<br/>
        /// This writes the agent's draft, like the config PATCH: calls use the<br/>
        /// attachment after you publish the agent. The draft's `config_hash` changes,<br/>
        /// so a publish that still sends the earlier `expected_config_hash` gets a<br/>
        /// 409. Read what an agent has attached from `tools.integrations` in its<br/>
        /// config.
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="agentId"></param>
        /// <param name="enabledTools">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="confirmBeforeWrite">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="preToolSpeech">
        /// What the caller hears as one of this attachment's tools starts, one setting for all of them. `auto` (the default for a new attachment): the platform decides for each call whether a line is worth saying, and the model writes the line when one is said. `off`: nothing (what an attachment made before this field reads as).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="settings">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsAttachResponse> AgentsIntegrationsConnectionsAttachAsync(
            string connectionId,
            string agentId,
            global::System.Collections.Generic.IList<string>? enabledTools = default,
            bool? confirmBeforeWrite = default,
            global::FishAudio.AgentIntegrationPreToolSpeech? preToolSpeech = default,
            object? settings = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}