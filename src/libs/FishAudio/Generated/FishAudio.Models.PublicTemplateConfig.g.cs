
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A template's config in the shape of the body of<br/>
    /// `PATCH /v1/agent/agents/{agent_id}/config`. Only the settings the template<br/>
    /// sets are present.
    /// </summary>
    public sealed partial class PublicTemplateConfig
    {
        /// <summary>
        /// What runs the agent's voice calls. pipeline, the default, chains the agent's speech recognition (asr), language model (llm) and speech model (voice.engine). realtime (preview) puts Fish Audio's realtime voice model, realtime-1-mini, on the call. One model listens, takes turns, writes the replies and speaks them in the agent's voice (voice.voice_id), with the agent's prompt and tools. Under realtime the agent keeps its llm, asr, voice.engine, voice.tts_model and turn-taking settings. They do not act on a realtime call and run the agent's text conversations, its tests and the calls the realtime model does not take. It runs English sessions, so a session in another language, and a call it cannot take, runs as pipeline with the agent's text-to-speech model. Knowledge base documents are not used on realtime calls. realtime is only available to teams it has been enabled for, other teams get a 403 when they set it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        public global::FishAudio.PublicTemplateConfigMode? Mode { get; set; }

        /// <summary>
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
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        public global::FishAudio.PublicAgentConversationPatch? Conversation { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::FishAudio.PublicAgentToolsPatch? Tools { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhooks")]
        public global::FishAudio.PublicAgentWebhooksPatch? Webhooks { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_base")]
        public global::FishAudio.PublicAgentKnowledgeBasePatch? KnowledgeBase { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis")]
        public global::FishAudio.PublicAgentAnalysisPatch? Analysis { get; set; }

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
        /// Default values for the {{placeholders}} in the configured text, used when the session supplies none (the map replaces as a whole), and on_missing for a placeholder with neither: keep leaves it as written (default), empty renders it as empty text, reject refuses the session.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("variables")]
        public global::FishAudio.PublicAgentVariablesPatch? Variables { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicTemplateConfig" /> class.
        /// </summary>
        /// <param name="mode">
        /// What runs the agent's voice calls. pipeline, the default, chains the agent's speech recognition (asr), language model (llm) and speech model (voice.engine). realtime (preview) puts Fish Audio's realtime voice model, realtime-1-mini, on the call. One model listens, takes turns, writes the replies and speaks them in the agent's voice (voice.voice_id), with the agent's prompt and tools. Under realtime the agent keeps its llm, asr, voice.engine, voice.tts_model and turn-taking settings. They do not act on a realtime call and run the agent's text conversations, its tests and the calls the realtime model does not take. It runs English sessions, so a session in another language, and a call it cannot take, runs as pipeline with the agent's text-to-speech model. Knowledge base documents are not used on realtime calls. realtime is only available to teams it has been enabled for, other teams get a 403 when they set it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="prompt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voice">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="asr">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="conversation">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="tools">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="webhooks">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="knowledgeBase">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="analysis">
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
        /// <param name="variables">
        /// Default values for the {{placeholders}} in the configured text, used when the session supplies none (the map replaces as a whole), and on_missing for a placeholder with neither: keep leaves it as written (default), empty renders it as empty text, reject refuses the session.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicTemplateConfig(
            global::FishAudio.PublicTemplateConfigMode? mode,
            global::FishAudio.PublicAgentPromptPatch? prompt,
            global::FishAudio.PublicAgentVoicePatch? voice,
            global::FishAudio.PublicAgentAsrPatch? asr,
            global::FishAudio.PublicAgentConversationPatch? conversation,
            global::FishAudio.PublicAgentToolsPatch? tools,
            global::FishAudio.PublicAgentWebhooksPatch? webhooks,
            global::FishAudio.PublicAgentKnowledgeBasePatch? knowledgeBase,
            global::FishAudio.PublicAgentAnalysisPatch? analysis,
            global::FishAudio.PublicAgentGuardrailsPatch? guardrails,
            global::FishAudio.PublicAgentContextPatch? context,
            global::FishAudio.PublicAgentLLMPatch? llm,
            global::FishAudio.PublicAgentVariablesPatch? variables)
        {
            this.Mode = mode;
            this.Prompt = prompt;
            this.Voice = voice;
            this.Asr = asr;
            this.Conversation = conversation;
            this.Tools = tools;
            this.Webhooks = webhooks;
            this.KnowledgeBase = knowledgeBase;
            this.Analysis = analysis;
            this.Guardrails = guardrails;
            this.Context = context;
            this.Llm = llm;
            this.Variables = variables;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicTemplateConfig" /> class.
        /// </summary>
        public PublicTemplateConfig()
        {
        }

    }
}