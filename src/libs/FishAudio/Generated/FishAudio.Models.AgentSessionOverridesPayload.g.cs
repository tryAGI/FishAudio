
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The agent config this session runs instead of the published one, with<br/>
    /// the shape and rules of `PATCH /v1/agent/agents/{agent_id}/config`: each<br/>
    /// section sent is laid over the published config, a field left out keeps<br/>
    /// the agent's value.<br/>
    /// The flat fields from before (`system_prompt`, `first_message*`,<br/>
    /// `voice_id`, `language`) are deprecated aliases of their `prompt` and<br/>
    /// `voice` paths. A section and an alias of it in one request is a 422.
    /// </summary>
    public sealed partial class AgentSessionOverridesPayload
    {
        /// <summary>
        /// Replaces prompt fields for this session. Sending only `first_message` speaks it as a fixed opener and only `first_message_prompt` generates the opener, unless `first_message_mode` says otherwise. Both without a mode is a 422.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        public global::FishAudio.PublicAgentPromptPatch? Prompt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        public global::FishAudio.PublicAgentVoicePatch? Voice { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asr")]
        public global::FishAudio.PublicAgentAsrPatch? Asr { get; set; }

        /// <summary>
        /// `keypad_menu` applies to inbound calls, `outbound` to outbound calls and `transfer_destinations` to phone calls.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        public global::FishAudio.PublicAgentConversationPatch? Conversation { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrails")]
        public global::FishAudio.PublicAgentGuardrailsPatch? Guardrails { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public global::FishAudio.PublicAgentContextPatch? Context { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm")]
        public global::FishAudio.PublicAgentLLMPatch? Llm { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::FishAudio.AgentSessionToolsOverridesPayload? Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionOverridesPayload" /> class.
        /// </summary>
        /// <param name="prompt">
        /// Replaces prompt fields for this session. Sending only `first_message` speaks it as a fixed opener and only `first_message_prompt` generates the opener, unless `first_message_mode` says otherwise. Both without a mode is a 422.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voice">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="asr">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="conversation">
        /// `keypad_menu` applies to inbound calls, `outbound` to outbound calls and `transfer_destinations` to phone calls.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="guardrails">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="context">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llm">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="tools">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionOverridesPayload(
            global::FishAudio.PublicAgentPromptPatch? prompt,
            global::FishAudio.PublicAgentVoicePatch? voice,
            global::FishAudio.PublicAgentAsrPatch? asr,
            global::FishAudio.PublicAgentConversationPatch? conversation,
            global::FishAudio.PublicAgentGuardrailsPatch? guardrails,
            global::FishAudio.PublicAgentContextPatch? context,
            global::FishAudio.PublicAgentLLMPatch? llm,
            global::FishAudio.AgentSessionToolsOverridesPayload? tools)
        {
            this.Prompt = prompt;
            this.Voice = voice;
            this.Asr = asr;
            this.Conversation = conversation;
            this.Guardrails = guardrails;
            this.Context = context;
            this.Llm = llm;
            this.Tools = tools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionOverridesPayload" /> class.
        /// </summary>
        public AgentSessionOverridesPayload()
        {
        }

    }
}