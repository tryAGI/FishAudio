
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.RevokeCredentials? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionKeypadMenu? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionKeypadMenuOutcome? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionKeypadMenuInput? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSummary? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSummaryStatus? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSummaryEndReason? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSummaryRejectionReason? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSummarySource? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSummaryDirection? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSummaryDialStatus? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSummaryAnsweredBy? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.JsonValue? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMCustomPayload? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelPayload? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelPayloadModel? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMParallelPayload? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackPayload? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackPayloadMode? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentLLMFallbackModelPayload>? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMTimeoutsPayload? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAsrOverridesPayload? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAsrOverridesPayloadModel? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionContextPayload? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionCreatePayload? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionOverridesPayload? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, int?, double?, bool?>? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmOverridesPayload? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionOverridesPayloadFirstMessageStart? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionOverridesPayloadLanguage? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisCriterionResult? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisCriterionResultResult? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisDataValue? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisDataValueType? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<bool?, double?, string>? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisResult? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisResultStatus? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisDataValue>? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisCriterionResult>? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineFallback? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineRef? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineFallbackReason? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.AgentSessionEngineRefEngine?, string>? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineRefEngine? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLatencySummary? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmCustomRef? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointError? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointErrorType? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointErrorReason? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmFallback? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmModelRef? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmFallbackReason? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionMessageItem? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsage? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionMessageItemRole? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSilenceWindow? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolCallItem? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolErrorDetail? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolResultItem? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolResultItemStatus? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItem? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemDestinationType? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemMode? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemWarmConnect? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemOutcome? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemDialStatus? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemConsultEndReason? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemTransferredCallEndReason? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferMessage>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferMessage? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferMessageRole? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTurn? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageTokenCost? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageTokenCostCategory? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsageStatus? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsageBillingMode? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.LLMMessageTokenCost>? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntity? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntityRole? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntityStatus? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferRecordingEntity? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferRecordingEntityStatus? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionRecordingTrackEntity>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentImageAvatar? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOrbAvatar? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntity? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityStatus? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityPublicationState? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntityOverridesAllowedItem>? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityOverridesAllowedItem? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant16? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityAvatarVariant1Discriminator? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateRef? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackchannelPatch? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundPayload? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundPayloadPreset? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosurePatch? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosurePatchMode? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentEchoGuardPatch? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputPatch? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputPatchTerminator? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuOptionPatch? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuPatch? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOptionPatch>? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundPatch? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailPatch? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatch? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailPatchAction? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengagePatch? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStepPatch>? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageStepPatch? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengagePatchExhaustedAction? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageSchedulePatch? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatch? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchType? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchMode? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchWarmConnect? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferPressKeysPatch? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailurePatch? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchAnnouncementMode? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailurePatchAction? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorPatch? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorPatchModel? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatchAction? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatchMessageMode? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisCriterion? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisDataField? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisDataFieldType? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisPatch? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisSummaryPatch? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisDataField>? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisCriterion>? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrPatch? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrPatchModel? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigPatchPayload? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigPatchPayloadMode? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatch? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatch? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatch? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolsPatch? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentWebhooksPatch? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeBasePatch? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentGuardrailsPatch? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentContextPatch? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMPatch? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVariablesPatch? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchEagerness? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchHangupFarewellMode? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestinationPatch>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayload? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreateTemplate? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant17? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayloadAvatarVariant1Discriminator? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreateTemplateLanguage? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMCustomConfig? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallback? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackMode? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentLLMFallbackModel>? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackModel? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackModelModel? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMPatchModel? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatchFirstMessageMode? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatchFirstMessageStart? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSystemToolsPatch? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVariablesPatchOnMissing? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchSpeakingLanguage? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchTtsModel? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchEngine? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchEffect? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicConversationInitWebhookPayload? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhookPayload>? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPostCallWebhookPayload? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPressKeysPatch? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayload? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadStatus? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant18? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1Discriminator? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisConfig? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisSummaryConfig? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisDataField>? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisDataField? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisCriterion>? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisCriterion? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisDataFieldType? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisSummaryConfigLanguage? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackchannelConfig? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundConfig? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundConfigPreset? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentContextConfig? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfig? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigEagerness? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigInterruptionSensitivity? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageConfig? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigHangupFarewellMode? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestination>? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestination? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundConfig? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenu? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInput? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentEchoGuard? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetector? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureConfig? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureConfigMode? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentGuardrailsConfig? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentIntegrationPreToolSpeech? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentIntegrationPreToolSpeechMode? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputTerminator? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOption>? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuOption? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMConfigRedacted? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMConfigRedactedModel? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMCustomConfigRedacted? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackRedacted? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelRedacted? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelRedactedModel? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMParallel? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackRedactedMode? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentLLMFallbackModelRedacted>? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMTimeouts? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailConfig? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfig? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailConfigAction? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPressKeysConfig? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigView? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigViewFirstMessageMode? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigViewFirstMessageStart? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStep>? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageStep? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageConfigExhaustedAction? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSystemToolsConfig? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationType? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationMode? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationWarmConnect? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferPressKeys? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailure? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationAnnouncementMode? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailureAction? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorModel? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVariablesConfig? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVariablesConfigOnMissing? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfigAction? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfigMessageMode? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrConfig? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrConfigModel? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentIntegration? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeBaseConfig? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentKnowledgeSourceSnapshot>? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeSourceSnapshot? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolsConfig? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentIntegration>? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfig? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigTtsModel? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigEngine? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigEffect? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentWebhooksConfig? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicConversationInitWebhook? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhook>? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPostCallWebhook? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigEntity? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigEntityMode? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVersionSummary? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVersionUpdatePayload? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeployment? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeploymentAction? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeploymentSource? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResult? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResultKind? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResultToolType? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestConditionResult? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestConditionResultResult? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestJudge? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestJudgeReasoningLevel? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGap? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGapToolType? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGapSource? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationResult? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestTranscriptMessage>? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestTranscriptMessage? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallRecord>? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallRecord? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestAssertionResult>? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestConditionResult>? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmEndpointError>? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmFallback>? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallRecordMockSource? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestTranscriptMessageRole? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRun? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunTestType? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunStatus? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunUsage? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunChannel? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunEndedBy? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestMockGap>? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunLLMCharge? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunLLMChargeParticipant? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunTokenCharge? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunPlatformFee? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunLLMCharge>? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestTool? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestToolType? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestToolChannel>? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestToolChannel? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummary? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummaryStatus? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummaryTriggerSource? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchUpdatePayload? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeSourceSummary? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicDependentAgent? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeFolder? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeFolderPayload? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummary? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummaryToolType? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummaryMethod? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentToolPreToolSpeech? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentToolPreToolSpeechMode? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookArgumentPayload? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookHeaderPayload? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookHeaderPayloadKind? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookMockResponsePayload? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayload? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadToolType? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookArgumentPayload>? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadParameterMode? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadMethod? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookHeaderPayload>? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadErrorHandling? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookMockResponsePayload>? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadExecutionMode? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookToolSigningStatus? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolWarning? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeader? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderKind? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayload? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadParameterMode? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadMethod? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeaderInput>? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderInput? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderInputKind? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookToolSigningSecretRotatePayload? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSummary? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSummaryTestType? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMessagePayload? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMessagePayloadRole? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestParamMatcher? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestParamMatcherType? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestReferencedTool? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestReferencedToolType? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationAssertions? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallAssertion>? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallAssertion? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestReferencedTool>? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationAssertionsEndedBy? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationConfig? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestSuccessCondition>? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSuccessCondition? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocks? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationConfigChannel? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationContext? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTestParamMatcher>? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMock? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocksStrategy? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocksFallback? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolMock>? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolParameter? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolParameterType? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayload? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayloadTestType? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestMessagePayload>? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolParameter>? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayloadChannel? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestMessage? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestMessageRole? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayload? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayloadTestType? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayloadChannel? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummary? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummaryTestType? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummaryStatus? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRun? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunTestType? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunStatus? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunChannel? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunEndedBy? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunModels? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSingleStepResult? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshot? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshotTestType? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestMessage>? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshotChannel? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSettingsPatch? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTestFolder? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTestFolderPayload? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateCardText? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummary? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummaryDirection? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummaryLanguage>? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummaryLanguage? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateCardText>? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateFieldText? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateLocaleText? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateFieldText>? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateTest? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateContent? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTemplateConfig? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTemplateTest>? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateField? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTemplateConfigMode? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntity? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityProvider? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityTransferCallerId? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityStatus? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityStatusReason? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppSettings? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberPurchasePayload? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberImportPayload? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberImportPayloadTerminationTransport? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberUpdatePayload? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppSettingsPayload? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberConfigPayload? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PhoneCallCreatePayload? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountEntity? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountEntityStatus? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPhoneNumberEntity>? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountConnectPayload? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundEntity? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureClipEntity? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMLongContextRates? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTokenRates? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMModel? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMModelId? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudge? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicLLMTestJudgeLevel>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudgeLevel? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudgeLevelLevel? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationCredentialEntity? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionChoiceEntity? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionEntity? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionEntityKind? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<bool?, string>? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionChoiceEntity>? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationProviderToolEntity? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationProviderToolEntityRisk? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationProvider? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationProviderToolEntity>? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity>? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationConnectionUsedByAgent? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnection? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionStatus? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationConnectionUsedByAgent>? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionCreate? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionUpdate? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationAttachPayload? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationCredentialReplacePayload? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Actor? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1ActorType? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Event? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1EventOutcome? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Target? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateEphemeralTokenRequest? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRSegment? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1Entity? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryCreatePayload? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryUpdatePayload? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1VersionEntity? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryItemPayload? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryItemPayloadType? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryVersionCreatePayload? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryItemPayload>? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1Item? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1ItemType? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRow? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowType? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowStatus? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowBaseType? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryInline? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationItem>? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationItem? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryRef? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationItemType? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ProsodyControl? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ReferenceAudio? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequest? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequestFormat? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequestLatency? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequest? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequestFormat? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequestLatency? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSTimestampAlignment? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.TTSTimestampSegment>? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSTimestampSegment? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveErrorEvent? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFinishEvent? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFinishEventReason? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveWithTimestampAudioEvent? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFlushEvent? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveStartEvent? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveStopEvent? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveTextEvent? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.VoiceDesignRequest? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.VoiceDesignCandidate? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuthorEntity? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelAudioQualityEntity? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntity? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityType? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityTrainMode? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityState? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.SampleEntity>? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.SampleEntity? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityVisibility? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityTakedownCategory? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityPvcReleaseState? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelQualityEntity? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ModelAudioQualityEntity>? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneRequest? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishRequest? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackRequest? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateRequest? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateRequest? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateRequest? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestRequest? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateRequest? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsRequest? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillRequest? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillRequestFormat? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrRequest? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelRequest? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelRequestVisibility? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]>? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<byte[]>? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelRequest? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelRequestVisibility? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListPublicationState? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListNumberType? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListTestType? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListStatus? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListTestType? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsOutcome? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrModel? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsModel? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampModel? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampModel? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelVisibility? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelSortBy? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse2? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse3? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse4? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponseBalanceStatus? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse2? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse3? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse4? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateKeyRevokeResponse? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponseKeyType? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponseSpendLimitReset? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse2? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse3? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse4? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSummary>? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse2? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse3? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse4? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse2? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse3? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse4? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse5? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse6? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse7? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse8? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse9? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseStatus? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseEndReason? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseRejectionReason? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseSource? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseDirection? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseDialStatus? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseAnsweredBy? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSilenceWindow>? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.LLMMessageUsage>? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ItemsItem>? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ItemsItem? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseItemDiscriminator? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionEngineFallback>? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTurn>? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse2? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse3? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse4? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse5? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse6? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponseStatus? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferRecordingEntity>? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse2? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse3? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse4? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse5? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse6? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsEndResponse? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse2? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse3? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse4? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse5? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse6? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse7? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse2? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse3? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse4? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse5? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse6? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse7? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntity>? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse2? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse3? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse4? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseStatus? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponsePublicationState? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsCreateResponseOverridesAllowedItem>? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseOverridesAllowedItem? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant13? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseAvatarVariant1Discriminator? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse2? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse3? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse4? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse5? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseStatus? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponsePublicationState? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsGetResponseOverridesAllowedItem>? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseOverridesAllowedItem? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant1? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseAvatarVariant1Discriminator? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse2? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse3? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse4? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseStatus? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponsePublicationState? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseOverridesAllowedItem? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant15? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseAvatarVariant1Discriminator? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse2? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse3? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse4? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse5? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeleteResponse? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant12? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponseAvatarVariant1Discriminator? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse2? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse3? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseStatus? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponsePublicationState? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsCloneResponseOverridesAllowedItem>? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseOverridesAllowedItem? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant14? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseAvatarVariant1Discriminator? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse2? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse3? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse4? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse5? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponseMode? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse2? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse3? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse4? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponseMode? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse2? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse3? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse4? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse5? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse6? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponseType? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponseReason? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse2? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse3? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse4? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse5? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse6? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse2? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse3? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse4? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse5? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse6? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentVersionSummary>? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse2? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse3? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse4? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse5? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse2? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse3? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse4? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse2? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse3? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse4? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse5? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse2? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse3? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse4? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse5? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse6? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentDeployment>? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse2? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse3? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse4? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse5? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsAttachResponse? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsDetachResponse? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponseStatus? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchRun>? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse2? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse3? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse4? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse5? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse6? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse7? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestTool>? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse2? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse3? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse4? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchSummary>? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse2? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse3? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse4? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse5? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponseStatus? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse2? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse3? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse4? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponseStatus? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse2? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse3? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse4? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse5? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponseStatus? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse2? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse3? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse4? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse2? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse3? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse4? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse5? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeSourceSummary>? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse2? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse3? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse4? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse2? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse3? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse4? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse5? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse6? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse2? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse3? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse4? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse2? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse3? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse4? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse5? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse6? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesDeleteResponse? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicDependentAgent>? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse2? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse3? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse4? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeFolder>? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse2? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse3? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse4? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse2? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse3? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse4? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse5? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse2? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse3? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse4? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse5? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse6? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersDeleteResponse? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolSummary>? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse2? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse3? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse4? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse5? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseToolType? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseMethod? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseParameterMode? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeader>? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseErrorHandling? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseExecutionMode? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolWarning>? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse2? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse3? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse4? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseToolType? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseMethod? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseParameterMode? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseErrorHandling? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseExecutionMode? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse2? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse3? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse4? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseToolType? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseMethod? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseParameterMode? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseErrorHandling? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseExecutionMode? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse2? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse3? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse4? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse5? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse6? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteResponse? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse2? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse3? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse4? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse5? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse6? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse7? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse2? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse3? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse4? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse5? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse2? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse3? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse4? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse5? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse6? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse2? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse3? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse4? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse5? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse2? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse3? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse4? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestSummary>? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse2? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse3? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse4? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse5? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponseTestType? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponseChannel? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse2? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse3? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse4? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse5? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponseTestType? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponseChannel? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse2? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse3? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse4? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponseTestType? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponseChannel? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse2? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse3? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse4? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse5? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsDeleteResponse? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunSummary>? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse2? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse3? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse4? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse5? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsGetResponse? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse2? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse3? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse4? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse5? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse2? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse3? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse4? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse5? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse6? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicTestFolder>? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse2? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse3? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse4? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse2? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse3? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse4? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse5? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse2? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse3? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse4? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse5? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse6? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersDeleteResponse? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummary>? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse2? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse3? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponseDirection? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsTemplatesGetResponseLanguage>? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponseLanguage? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateLocaleText>? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateField>? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateContent>? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse2? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse3? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse4? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse2? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse3? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse4? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse5? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseProvider? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseStatus? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse2? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse3? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse4? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse5? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse6? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse7? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse8? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseProvider? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseStatus? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse2? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse3? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse4? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse2? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse3? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse4? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse5? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse6? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse7? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersDeleteResponse? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId? Type1040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus? Type1041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus? Type1042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason? Type1043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse2? Type1044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse3? Type1045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse4? Type1046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse5? Type1047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse6? Type1048 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse7? Type1049 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse? Type1050 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse2? Type1051 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse3? Type1052 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse4? Type1053 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse5? Type1054 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse6? Type1055 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse7? Type1056 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse8? Type1057 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse9? Type1058 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse? Type1059 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicWhatsAppAccountEntity>? Type1060 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse2? Type1061 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse3? Type1062 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse? Type1063 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus? Type1064 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse2? Type1065 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse3? Type1066 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse4? Type1067 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse5? Type1068 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse6? Type1069 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse7? Type1070 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse? Type1071 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponseStatus? Type1072 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse2? Type1073 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse3? Type1074 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse4? Type1075 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsDeleteResponse? Type1076 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse? Type1077 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentBackgroundSoundEntity>? Type1078 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse2? Type1079 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse3? Type1080 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse? Type1081 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse2? Type1082 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse3? Type1083 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse4? Type1084 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse5? Type1085 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsDeleteResponse? Type1086 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse? Type1087 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse2? Type1088 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse3? Type1089 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse4? Type1090 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse? Type1091 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentDisclosureClipEntity>? Type1092 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse2? Type1093 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse3? Type1094 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse? Type1095 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse2? Type1096 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse3? Type1097 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse4? Type1098 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse5? Type1099 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentDisclosureClipsResponse? Type1100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse? Type1101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicLLMModel>? Type1102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse2? Type1103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse3? Type1104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse? Type1105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationProvider>? Type1106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse2? Type1107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse3? Type1108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse? Type1109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationConnection>? Type1110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse2? Type1111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse3? Type1112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse4? Type1113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse? Type1114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus? Type1115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse2? Type1116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse3? Type1117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse4? Type1118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse5? Type1119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse? Type1120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus? Type1121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse2? Type1122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse3? Type1123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse4? Type1124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse? Type1125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus? Type1126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse2? Type1127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse3? Type1128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse4? Type1129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse5? Type1130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsDeleteResponse? Type1131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse? Type1132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus? Type1133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse2? Type1134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse3? Type1135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse4? Type1136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse5? Type1137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsDetachResponse? Type1138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse? Type1139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus? Type1140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse2? Type1141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse3? Type1142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse4? Type1143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse5? Type1144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse6? Type1145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse? Type1146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AuditLogV1Event>? Type1147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse2? Type1148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse3? Type1149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse4? Type1150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse5? Type1151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse6? Type1152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse7? Type1153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillResponse? Type1154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse? Type1155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse2? Type1156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse3? Type1157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse4? Type1158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse5? Type1159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse6? Type1160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse7? Type1161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse8? Type1162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrResponse? Type1163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ASRSegment>? Type1164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrResponse2? Type1165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrResponse3? Type1166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrResponse4? Type1167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrResponse5? Type1168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse? Type1169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Entity>? Type1170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse2? Type1171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse3? Type1172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse4? Type1173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse? Type1174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse2? Type1175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse3? Type1176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse5? Type1177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse6? Type1178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse7? Type1179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse? Type1180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse2? Type1181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse3? Type1182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse4? Type1183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse5? Type1184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeletePronunciationDictionariesResponse? Type1185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse? Type1186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1VersionEntity>? Type1187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse2? Type1188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse3? Type1189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse4? Type1190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse5? Type1191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse? Type1192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Item>? Type1193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse2? Type1194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse3? Type1195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse4? Type1196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse5? Type1197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse6? Type1198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse7? Type1199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse8? Type1200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeletePronunciationDictionariesVersionsResponse? Type1201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse? Type1202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1CompareRow>? Type1203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse2? Type1204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse3? Type1205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse4? Type1206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsResponse? Type1207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse? Type1208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse2? Type1209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse3? Type1210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse4? Type1211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse5? Type1212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse? Type1213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminator? Type1214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent? Type1215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse2? Type1216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse3? Type1217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse4? Type1218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse5? Type1219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse? Type1220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.VoiceDesignCandidate>? Type1221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse2? Type1222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse3? Type1223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse4? Type1224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse5? Type1225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse4? Type1226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ModelEntity>? Type1227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse? Type1228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseType? Type1229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseTrainMode? Type1230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseState? Type1231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseVisibility? Type1232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseTakedownCategory? Type1233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponsePvcReleaseState? Type1234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse2? Type1235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse3? Type1236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse4? Type1237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse? Type1238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseType? Type1239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseTrainMode? Type1240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseState? Type1241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseVisibility? Type1242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseTakedownCategory? Type1243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponsePvcReleaseState? Type1244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse2? Type1245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse3? Type1246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelResponse? Type1247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteModelResponse? Type1248 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentLLMFallbackModelPayload>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisDataValue>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisCriterionResult>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferMessage>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.LLMMessageTokenCost>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionRecordingTrackEntity>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntityOverridesAllowedItem>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOptionPatch>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentReengageStepPatch>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisDataField>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisCriterion>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestinationPatch>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentLLMFallbackModel>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicPostCallWebhookPayload>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisDataField>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisCriterion>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestination>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOption>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentLLMFallbackModelRedacted>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentReengageStep>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentKnowledgeSourceSnapshot>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentIntegration>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicPostCallWebhook>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestTranscriptMessage>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallRecord>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestAssertionResult>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestConditionResult>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmEndpointError>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmFallback>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestMockGap>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunLLMCharge>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestToolChannel>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentWebhookArgumentPayload>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentWebhookHeaderPayload>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentWebhookMockResponsePayload>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicToolHeaderInput>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallAssertion>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestReferencedTool>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestSuccessCondition>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestToolMock>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestMessagePayload>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestToolParameter>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestMessage>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummaryLanguage>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTemplateTest>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicPhoneNumberEntity>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicLLMTestJudgeLevel>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionChoiceEntity>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationProviderToolEntity>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionEntity>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationConnectionUsedByAgent>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryItemPayload>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationItem>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>>>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, global::System.Collections.Generic.List<string>>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryInline>>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryRef>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryInline>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.TTSTimestampSegment>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.SampleEntity>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ModelAudioQualityEntity>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<byte[]>, byte[]>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<byte[]>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<string>, string>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionSummary>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionSilenceWindow>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.LLMMessageUsage>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ItemsItem>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionEngineFallback>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionTurn>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferRecordingEntity>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntity>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsCreateResponseOverridesAllowedItem>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsGetResponseOverridesAllowedItem>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsCloneResponseOverridesAllowedItem>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentVersionSummary>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentDeployment>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchRun>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestTool>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchSummary>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeSourceSummary>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicDependentAgent>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeFolder>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolSummary>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicToolHeader>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolWarning>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestSummary>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunSummary>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicTestFolder>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummary>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsTemplatesGetResponseLanguage>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateField>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicWhatsAppAccountEntity>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentBackgroundSoundEntity>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentDisclosureClipEntity>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicLLMModel>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationProvider>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationConnection>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AuditLogV1Event>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ASRSegment>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Entity>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1VersionEntity>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Item>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1CompareRow>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.VoiceDesignCandidate>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ModelEntity>? ListType111 { get; set; }
    }
}