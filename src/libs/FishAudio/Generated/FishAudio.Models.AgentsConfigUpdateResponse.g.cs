
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsConfigUpdateResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        /// Opaque content hash of this configuration as stored. On a draft it is the config_hash the next publish gives the version, so it equals the live version's config_hash when nothing is unpublished. Pass it to Publish Agent as expected_config_hash.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config_hash")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConfigHash { get; set; }

        /// <summary>
        /// What runs the agent's voice calls. pipeline, the default, chains the agent's speech recognition (asr), language model (llm) and speech model (voice.engine). realtime (preview) puts Fish Audio's realtime voice model, realtime-1-mini, on the call. One model listens, takes turns, writes the replies and speaks them in the agent's voice (voice.voice_id), with the agent's prompt and tools. Under realtime the agent keeps its llm, asr, voice.engine, voice.tts_model and turn-taking settings. They do not act on a realtime call and run the agent's text conversations, its tests and the calls the realtime model does not take. It runs English sessions, so a session in another language, and a call it cannot take, runs as pipeline with the agent's text-to-speech model. Knowledge base documents are not used on realtime calls. realtime is only available to teams it has been enabled for, other teams get a 403 when they set it.<br/>
        /// Default Value: pipeline
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsConfigUpdateResponseModeJsonConverter))]
        public global::FishAudio.AgentsConfigUpdateResponseMode? Mode { get; set; }

        /// <summary>
        /// The prompt section as a read returns it: the opener's interruption choice<br/>
        /// is always `true` or `false`. Nothing is stored for it (a stored `null` and<br/>
        /// a row from before the field both read `true`), so a write and the config<br/>
        /// hash are untouched.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentPromptConfigView Prompt { get; set; }

        /// <summary>
        /// The voice section as the public API reads it: without the console-only<br/>
        /// sentence buffering switch, live-3 playout and live-3 self-ASR model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentVoiceConfig Voice { get; set; }

        /// <summary>
        /// The asr section as the public API reads it: without the console-only<br/>
        /// noise cancellation and speaker label switches.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asr")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentAsrConfig Asr { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentConversationConfig Conversation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentToolsConfig Tools { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhooks")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentWebhooksConfig Webhooks { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_base")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentKnowledgeBaseConfig KnowledgeBase { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentAnalysisConfig Analysis { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guardrails")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentGuardrailsConfig Guardrails { get; set; }

        /// <summary>
        /// Facts the platform tells the agent on its own, one switch per fact.<br/>
        /// The same mechanism as a guardrail with the opposite sign: a guardrail is<br/>
        /// a prompt addition that constrains, a context switch is one that informs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentContextConfig Context { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentLLMConfigRedacted Llm { get; set; }

        /// <summary>
        /// Defaults for `{{name}}` placeholders and what a placeholder without a value does.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("variables")]
        public global::FishAudio.AgentVariablesConfig? Variables { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsConfigUpdateResponse" /> class.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="configHash">
        /// Opaque content hash of this configuration as stored. On a draft it is the config_hash the next publish gives the version, so it equals the live version's config_hash when nothing is unpublished. Pass it to Publish Agent as expected_config_hash.
        /// </param>
        /// <param name="prompt">
        /// The prompt section as a read returns it: the opener's interruption choice<br/>
        /// is always `true` or `false`. Nothing is stored for it (a stored `null` and<br/>
        /// a row from before the field both read `true`), so a write and the config<br/>
        /// hash are untouched.
        /// </param>
        /// <param name="voice">
        /// The voice section as the public API reads it: without the console-only<br/>
        /// sentence buffering switch, live-3 playout and live-3 self-ASR model.
        /// </param>
        /// <param name="asr">
        /// The asr section as the public API reads it: without the console-only<br/>
        /// noise cancellation and speaker label switches.
        /// </param>
        /// <param name="conversation"></param>
        /// <param name="tools"></param>
        /// <param name="webhooks"></param>
        /// <param name="knowledgeBase"></param>
        /// <param name="analysis"></param>
        /// <param name="guardrails"></param>
        /// <param name="context">
        /// Facts the platform tells the agent on its own, one switch per fact.<br/>
        /// The same mechanism as a guardrail with the opposite sign: a guardrail is<br/>
        /// a prompt addition that constrains, a context switch is one that informs.
        /// </param>
        /// <param name="llm"></param>
        /// <param name="updatedAt"></param>
        /// <param name="mode">
        /// What runs the agent's voice calls. pipeline, the default, chains the agent's speech recognition (asr), language model (llm) and speech model (voice.engine). realtime (preview) puts Fish Audio's realtime voice model, realtime-1-mini, on the call. One model listens, takes turns, writes the replies and speaks them in the agent's voice (voice.voice_id), with the agent's prompt and tools. Under realtime the agent keeps its llm, asr, voice.engine, voice.tts_model and turn-taking settings. They do not act on a realtime call and run the agent's text conversations, its tests and the calls the realtime model does not take. It runs English sessions, so a session in another language, and a call it cannot take, runs as pipeline with the agent's text-to-speech model. Knowledge base documents are not used on realtime calls. realtime is only available to teams it has been enabled for, other teams get a 403 when they set it.<br/>
        /// Default Value: pipeline
        /// </param>
        /// <param name="variables">
        /// Defaults for `{{name}}` placeholders and what a placeholder without a value does.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsConfigUpdateResponse(
            string agentId,
            string configHash,
            global::FishAudio.AgentPromptConfigView prompt,
            global::FishAudio.PublicAgentVoiceConfig voice,
            global::FishAudio.PublicAgentAsrConfig asr,
            global::FishAudio.AgentConversationConfig conversation,
            global::FishAudio.PublicAgentToolsConfig tools,
            global::FishAudio.PublicAgentWebhooksConfig webhooks,
            global::FishAudio.PublicAgentKnowledgeBaseConfig knowledgeBase,
            global::FishAudio.AgentAnalysisConfig analysis,
            global::FishAudio.AgentGuardrailsConfig guardrails,
            global::FishAudio.AgentContextConfig context,
            global::FishAudio.AgentLLMConfigRedacted llm,
            global::System.DateTime updatedAt,
            global::FishAudio.AgentsConfigUpdateResponseMode? mode,
            global::FishAudio.AgentVariablesConfig? variables)
        {
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.ConfigHash = configHash ?? throw new global::System.ArgumentNullException(nameof(configHash));
            this.Mode = mode;
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.Voice = voice ?? throw new global::System.ArgumentNullException(nameof(voice));
            this.Asr = asr ?? throw new global::System.ArgumentNullException(nameof(asr));
            this.Conversation = conversation ?? throw new global::System.ArgumentNullException(nameof(conversation));
            this.Tools = tools ?? throw new global::System.ArgumentNullException(nameof(tools));
            this.Webhooks = webhooks ?? throw new global::System.ArgumentNullException(nameof(webhooks));
            this.KnowledgeBase = knowledgeBase ?? throw new global::System.ArgumentNullException(nameof(knowledgeBase));
            this.Analysis = analysis ?? throw new global::System.ArgumentNullException(nameof(analysis));
            this.Guardrails = guardrails ?? throw new global::System.ArgumentNullException(nameof(guardrails));
            this.Context = context ?? throw new global::System.ArgumentNullException(nameof(context));
            this.Llm = llm ?? throw new global::System.ArgumentNullException(nameof(llm));
            this.Variables = variables;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsConfigUpdateResponse" /> class.
        /// </summary>
        public AgentsConfigUpdateResponse()
        {
        }

    }
}