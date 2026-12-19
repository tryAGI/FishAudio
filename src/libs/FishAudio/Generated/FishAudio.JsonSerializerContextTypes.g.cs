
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
        public global::FishAudio.SessionCampaign? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMCustomPayload? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelPayload? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelPayloadModel? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMParallelPayload? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackPayload? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackPayloadMode? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentLLMFallbackModelPayload>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMTimeoutsPayload? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAsrOverridesPayload? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAsrOverridesPayloadModel? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionContextPayload? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionCreatePayload? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionOverridesPayload? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, int?, double?, bool?>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmOverridesPayload? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionOverridesPayloadFirstMessageStart? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionOverridesPayloadLanguage? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionDeletePayload? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionDeleteResult? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionDeleteResultOutcome? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisCriterionResult? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisCriterionResultResult? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisDataValue? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisDataValueType? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<bool?, double?, string>? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisResult? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisResultStatus? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisDataValue>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisCriterionResult>? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineFallback? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineRef? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineFallbackReason? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.AgentSessionEngineRefEngine?, string>? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineRefEngine? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLatencySummary? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmCustomRef? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointError? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointErrorType? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointErrorReason? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmFallback? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmModelRef? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmFallbackReason? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionMessageItem? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsage? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionMessageItemRole? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSilenceWindow? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolCallItem? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolErrorDetail? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolResultItem? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolResultItemStatus? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItem? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemDestinationType? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemMode? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemWarmConnect? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemOutcome? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemDialStatus? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemConsultEndReason? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemTransferredCallEndReason? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferMessage>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferMessage? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferMessageRole? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTurn? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageTokenCost? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageTokenCostCategory? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsageStatus? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsageBillingMode? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.LLMMessageTokenCost>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntity? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntityRole? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntityStatus? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferRecordingEntity? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferRecordingEntityStatus? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionRecordingTrackEntity>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentImageAvatar? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOrbAvatar? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntity? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityStatus? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityPublicationState? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntityOverridesAllowedItem>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityOverridesAllowedItem? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant16? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityAvatarVariant1Discriminator? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateRef? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackchannelPatch? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundPayload? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundPayloadPreset? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosurePatch? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosurePatchMode? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentEchoGuardPatch? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputPatch? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputPatchTerminator? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuOptionPatch? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuPatch? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOptionPatch>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundPatch? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailPatch? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatch? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailPatchAction? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengagePatch? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStepPatch>? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageStepPatch? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengagePatchExhaustedAction? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageSchedulePatch? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatch? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchType? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchMode? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchWarmConnect? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchWarmBriefingType? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferPressKeysPatch? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailurePatch? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchAnnouncementMode? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailurePatchAction? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorPatch? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorPatchModel? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatchAction? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatchMessageMode? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisCriterion? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisDataField? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisDataFieldType? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisPatch? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisSummaryPatch? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisDataField>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisCriterion>? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrPatch? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrPatchModel? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigPatchPayload? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigPatchPayloadMode? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatch? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatch? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatch? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolsPatch? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentWebhooksPatch? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeBasePatch? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentGuardrailsPatch? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentContextPatch? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMPatch? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVariablesPatch? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchEagerness? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchHangupFarewellMode? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestinationPatch>? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayload? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreateTemplate? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant17? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayloadAvatarVariant1Discriminator? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreateTemplateLanguage? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMCustomConfig? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallback? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackMode? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentLLMFallbackModel>? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackModel? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackModelModel? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMPatchModel? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatchFirstMessageMode? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatchFirstMessageStart? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSystemToolsPatch? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVariablesPatchOnMissing? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchSpeakingLanguage? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchTtsModel? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchEngine? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchEffect? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicConversationInitWebhookPayload? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhookPayload>? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPostCallWebhookPayload? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPressKeysPatch? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayload? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadStatus? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant18? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1Discriminator? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisConfig? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisSummaryConfig? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisDataField>? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisDataField? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisCriterion>? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisCriterion? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisDataFieldType? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisSummaryConfigLanguage? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackchannelConfig? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundConfig? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundConfigPreset? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentContextConfig? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfig? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigEagerness? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigInterruptionSensitivity? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageConfig? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigHangupFarewellMode? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestination>? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestination? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundConfig? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenu? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInput? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentEchoGuard? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetector? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureConfig? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureConfigMode? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentGuardrailsConfig? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentIntegrationPreToolSpeech? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentIntegrationPreToolSpeechMode? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputTerminator? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOption>? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuOption? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMConfigRedacted? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMConfigRedactedModel? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMCustomConfigRedacted? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackRedacted? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelRedacted? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelRedactedModel? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMParallel? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackRedactedMode? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentLLMFallbackModelRedacted>? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMTimeouts? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailConfig? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfig? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailConfigAction? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPressKeysConfig? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigView? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigViewFirstMessageMode? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigViewFirstMessageStart? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStep>? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageStep? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageConfigExhaustedAction? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSystemToolsConfig? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationType? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationMode? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationWarmConnect? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationWarmBriefingType? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferPressKeys? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailure? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationAnnouncementMode? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationWarmConnectedAnnouncementMode? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailureAction? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorModel? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVariablesConfig? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVariablesConfigOnMissing? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfigAction? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfigMessageMode? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrConfig? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrConfigModel? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentIntegration? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeBaseConfig? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentKnowledgeSourceSnapshot>? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeSourceSnapshot? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolsConfig? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentIntegration>? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfig? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigTtsModel? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigEngine? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigEffect? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentWebhooksConfig? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicConversationInitWebhook? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhook>? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPostCallWebhook? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigEntity? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigEntityMode? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVersionSummary? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVersionUpdatePayload? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeployment? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeploymentAction? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeploymentSource? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResult? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResultKind? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResultToolType? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestConditionResult? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestConditionResultResult? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestJudge? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestJudgeReasoningLevel? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGap? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGapToolType? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGapSource? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationResult? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestTranscriptMessage>? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestTranscriptMessage? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallRecord>? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallRecord? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestAssertionResult>? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestConditionResult>? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmEndpointError>? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmFallback>? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallRecordMockSource? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestTranscriptMessageRole? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRun? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunTestType? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunStatus? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunUsage? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunChannel? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunEndedBy? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestMockGap>? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunLLMCharge? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunLLMChargeParticipant? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunTokenCharge? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunPlatformFee? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunLLMCharge>? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestTool? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestToolType? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestToolChannel>? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestToolChannel? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummary? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummaryStatus? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummaryTriggerSource? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchUpdatePayload? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeSourceSummary? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicDependentAgent? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeFolder? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeFolderPayload? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummary? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummaryToolType? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummaryMethod? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentToolPreToolSpeech? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentToolPreToolSpeechMode? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookArgumentPayload? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookHeaderPayload? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookHeaderPayloadKind? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookMockResponsePayload? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayload? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadToolType? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookArgumentPayload>? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadParameterMode? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadMethod? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookHeaderPayload>? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadErrorHandling? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookMockResponsePayload>? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadExecutionMode? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookToolSigningStatus? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolWarning? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeader? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderKind? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayload? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadParameterMode? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadMethod? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeaderInput>? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderInput? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderInputKind? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookToolSigningSecretRotatePayload? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSummary? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSummaryTestType? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMessagePayload? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMessagePayloadRole? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestParamMatcher? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestParamMatcherType? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestReferencedTool? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestReferencedToolType? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationAssertions? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallAssertion>? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallAssertion? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestReferencedTool>? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationAssertionsEndedBy? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationConfig? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestSuccessCondition>? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSuccessCondition? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocks? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationConfigChannel? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationContext? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTestParamMatcher>? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMock? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocksStrategy? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocksFallback? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolMock>? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolParameter? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolParameterType? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayload? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayloadTestType? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestMessagePayload>? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolParameter>? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayloadChannel? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestMessage? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestMessageRole? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayload? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayloadTestType? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayloadChannel? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummary? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummaryTestType? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummaryStatus? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRun? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunTestType? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunStatus? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunChannel? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunEndedBy? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunModels? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSingleStepResult? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshot? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshotTestType? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestMessage>? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshotChannel? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSettingsPatch? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTestFolder? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTestFolderPayload? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateCardText? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummary? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummaryDirection? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummaryLanguage>? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummaryLanguage? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateCardText>? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateFieldText? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateLocaleText? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateFieldText>? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateTest? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateContent? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTemplateConfig? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTemplateTest>? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateField? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTemplateConfigMode? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntity? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityProvider? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityTransferCallerId? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityStatus? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityStatusReason? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppSettings? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberPurchasePayload? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberImportPayload? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberImportPayloadTerminationTransport? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberUpdatePayload? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppSettingsPayload? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberConfigPayload? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PhoneCallCreatePayload? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountEntity? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountEntityStatus? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPhoneNumberEntity>? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountConnectPayload? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DoNotCallEntryEntity? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DoNotCallEntryEntitySource? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DoNotCallNumbersPayload? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureClipEntity? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CallingHours? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CallingHoursContactTimezone? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CallingWindow>? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CallingWindow? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.DateTime>? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CallingWindowDay>? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CallingWindowDay? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCounts? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignEntity? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignRetry? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignEntityVoicemailMessageOn? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignEntityStatus? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignNextCall? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCreatePayload? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCreatePayloadVoicemailMessageOn? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignUpdatePayload? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCall? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactEntity? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactEntityStatus? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactInput? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactsAddPayload? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignContactInput>? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactRejection? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundEntity? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMLongContextRates? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTokenRates? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMModel? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMModelId? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudge? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicLLMTestJudgeLevel>? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudgeLevel? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudgeLevelLevel? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationCredentialEntity? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionChoiceEntity? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionEntity? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionEntityKind? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<bool?, string>? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionChoiceEntity>? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationProviderToolEntity? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationProviderToolEntityRisk? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationProvider? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationProviderToolEntity>? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity>? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationConnectionUsedByAgent? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnection? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionStatus? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationConnectionUsedByAgent>? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionCreate? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionUpdate? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationAttachPayload? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationCredentialReplacePayload? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Actor? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1ActorType? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Event? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1EventOutcome? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Target? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateEphemeralTokenRequest? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ValidationErrorItem? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ValidationErrorItemIn? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRSegment? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRSpeakerTurn? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRResponseEntity? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ASRSegment>? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ASRSpeakerTurn>? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRErrorEntity? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRRealtimeServerMessage? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRRealtimeClientMessage? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRRealtimeClientMessageType? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1Entity? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryCreatePayload? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryUpdatePayload? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1VersionEntity? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryItemPayload? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryItemPayloadType? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryVersionCreatePayload? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryItemPayload>? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1Item? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1ItemType? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRow? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowType? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowStatus? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowBaseType? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageDay? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageDaySource? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.BillingUsageItem>? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageItem? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageItemPricing? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsagePricingBasis? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageSummary? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryInline? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationItem>? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationItem? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryRef? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationItemType? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ProsodyControl? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ReferenceAudio? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequest? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequestFormat? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequestLatency? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequest? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequestFormat? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequestLatency? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSTimestampAlignment? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.TTSTimestampSegment>? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSTimestampSegment? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveErrorEvent? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFinishEvent? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFinishEventReason? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveWithTimestampAudioEvent? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFlushEvent? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveStartEvent? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveStopEvent? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveTextEvent? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.VoiceDesignRequest? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.VoiceDesignCandidate? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuthorEntity? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelAudioQualityEntity? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntity? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityType? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityTrainMode? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityState? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.SampleEntity>? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.SampleEntity? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityVisibility? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityTakedownCategory? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityPvcReleaseState? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelQualityEntity? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ModelAudioQualityEntity>? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneRequest? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishRequest? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackRequest? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateRequest? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateRequest? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateRequest? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestRequest? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsRequest? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateRequest? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillRequest? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillRequestFormat? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrRequest? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrRequestDiarize? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrRequestTextFormat? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelRequest? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelRequestVisibility? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]>? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<byte[]>? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelRequest? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelRequestVisibility? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListPublicationState? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListNumberType? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListTestType? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListStatus? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListTestType? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsStatus? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsOutcome? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrModel? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAsrRealtimeModel? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageGroupBy? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsModel? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampModel? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampModel? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelVisibility? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelSourceItem? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelSource2? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelSortBy? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse2? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse3? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse4? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponseBalanceStatus? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse2? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse3? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse4? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateKeyRevokeResponse? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponseKeyType? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponseSpendLimitReset? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse2? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse3? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse4? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSummary>? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse2? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse3? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse4? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse2? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse3? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse4? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse5? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse6? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse7? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse8? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse9? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentSessionsDeleteResponse? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionDeleteResult>? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentSessionsDeleteResponse2? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentSessionsDeleteResponse3? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentSessionsDeleteResponse4? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseStatus? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseEndReason? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseRejectionReason? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseSource? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseDirection? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseDialStatus? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseAnsweredBy? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSilenceWindow>? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.LLMMessageUsage>? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ItemsItem>? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ItemsItem? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseItemDiscriminator? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionEngineFallback>? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTurn>? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse2? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse3? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse4? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse5? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse6? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponseStatus? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferRecordingEntity>? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse2? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse3? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse4? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse5? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse6? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsEndResponse? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse2? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse3? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse4? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse5? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse6? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse7? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse2? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse3? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse4? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse5? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse6? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse7? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntity>? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse2? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse3? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse4? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseStatus? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponsePublicationState? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsCreateResponseOverridesAllowedItem>? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseOverridesAllowedItem? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant13? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseAvatarVariant1Discriminator? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse2? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse3? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse4? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse5? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseStatus? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponsePublicationState? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsGetResponseOverridesAllowedItem>? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseOverridesAllowedItem? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant1? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseAvatarVariant1Discriminator? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse2? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse3? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse4? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseStatus? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponsePublicationState? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseOverridesAllowedItem? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant15? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseAvatarVariant1Discriminator? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse2? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse3? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse4? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse5? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeleteResponse? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant12? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponseAvatarVariant1Discriminator? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse2? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse3? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseStatus? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponsePublicationState? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsCloneResponseOverridesAllowedItem>? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseOverridesAllowedItem? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant14? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseAvatarVariant1Discriminator? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse2? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse3? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse4? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse5? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponseMode? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse2? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse3? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse4? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponseMode? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse2? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse3? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse4? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse5? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse6? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponseType? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponseReason? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse2? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse3? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse4? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse5? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse6? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse2? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse3? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse4? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse5? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse6? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentVersionSummary>? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse2? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse3? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse4? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse5? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse2? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse3? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse4? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse2? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse3? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse4? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse5? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse2? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse3? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse4? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse5? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse6? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentDeployment>? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse2? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse3? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse4? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse5? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsAttachResponse? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsDetachResponse? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponseStatus? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchRun>? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse2? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse3? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse4? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse5? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse6? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse7? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestTool>? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse2? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse3? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse4? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchSummary>? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse2? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse3? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse4? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse5? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponseStatus? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse2? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse3? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse4? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponseStatus? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse2? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse3? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse4? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse5? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponseStatus? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse2? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse3? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse4? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse2? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse3? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse4? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse5? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeSourceSummary>? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse2? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse3? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse4? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse2? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse3? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse4? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse5? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse6? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse2? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse3? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse4? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse2? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse3? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse4? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse5? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse6? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesDeleteResponse? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicDependentAgent>? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse2? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse3? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse4? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeFolder>? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse2? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse3? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse4? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse2? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse3? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse4? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse5? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse2? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse3? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse4? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse5? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse6? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersDeleteResponse? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolSummary>? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse2? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse3? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse4? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse5? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseToolType? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseMethod? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseParameterMode? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeader>? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseErrorHandling? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseExecutionMode? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolWarning>? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse2? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse3? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse4? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseToolType? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseMethod? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseParameterMode? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseErrorHandling? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseExecutionMode? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse2? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse3? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse4? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseToolType? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseMethod? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseParameterMode? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseErrorHandling? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseExecutionMode? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse2? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse3? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse4? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse5? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse6? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteResponse? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse2? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse3? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse4? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse5? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse6? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse7? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse2? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse3? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse4? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse5? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse2? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse3? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse4? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse5? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse6? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse2? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse3? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse4? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse5? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse2? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse3? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse4? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestSummary>? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse2? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse3? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse4? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse5? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponseTestType? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponseChannel? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse2? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse3? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse4? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse5? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponseTestType? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponseChannel? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse2? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse3? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse4? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponseTestType? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponseChannel? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse2? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse3? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse4? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse5? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsDeleteResponse? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunSummary>? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse2? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse3? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse4? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse5? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsGetResponse? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse2? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse3? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse4? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse5? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse2? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse3? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse4? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse5? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse6? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicTestFolder>? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse2? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse3? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse4? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse? Type1040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse2? Type1041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse3? Type1042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse4? Type1043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse5? Type1044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse? Type1045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse2? Type1046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse3? Type1047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse4? Type1048 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse5? Type1049 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse6? Type1050 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersDeleteResponse? Type1051 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse? Type1052 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummary>? Type1053 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse2? Type1054 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse3? Type1055 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse? Type1056 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponseDirection? Type1057 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsTemplatesGetResponseLanguage>? Type1058 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponseLanguage? Type1059 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateLocaleText>? Type1060 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateField>? Type1061 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateContent>? Type1062 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse2? Type1063 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse3? Type1064 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse4? Type1065 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse? Type1066 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse2? Type1067 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse3? Type1068 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse4? Type1069 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse5? Type1070 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse? Type1071 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseProvider? Type1072 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId? Type1073 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus? Type1074 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseStatus? Type1075 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason? Type1076 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse2? Type1077 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse3? Type1078 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse4? Type1079 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse5? Type1080 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse6? Type1081 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse7? Type1082 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse8? Type1083 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse? Type1084 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseProvider? Type1085 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId? Type1086 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus? Type1087 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseStatus? Type1088 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason? Type1089 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse2? Type1090 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse3? Type1091 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse4? Type1092 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse? Type1093 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider? Type1094 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId? Type1095 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus? Type1096 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus? Type1097 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason? Type1098 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse2? Type1099 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse3? Type1100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse4? Type1101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse5? Type1102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse6? Type1103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse7? Type1104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersDeleteResponse? Type1105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse? Type1106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider? Type1107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId? Type1108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus? Type1109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus? Type1110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason? Type1111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse2? Type1112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse3? Type1113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse4? Type1114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse5? Type1115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse6? Type1116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse7? Type1117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse? Type1118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse2? Type1119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse3? Type1120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse4? Type1121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse5? Type1122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse6? Type1123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse7? Type1124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse8? Type1125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse9? Type1126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse? Type1127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicWhatsAppAccountEntity>? Type1128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse2? Type1129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse3? Type1130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse? Type1131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus? Type1132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse2? Type1133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse3? Type1134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse4? Type1135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse5? Type1136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse6? Type1137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse7? Type1138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse? Type1139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponseStatus? Type1140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse2? Type1141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse3? Type1142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse4? Type1143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsDeleteResponse? Type1144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse? Type1145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.DoNotCallEntryEntity>? Type1146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse2? Type1147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse3? Type1148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse4? Type1149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse5? Type1150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse? Type1151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse2? Type1152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse3? Type1153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse4? Type1154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse5? Type1155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse6? Type1156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse? Type1157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse2? Type1158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse3? Type1159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse4? Type1160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse5? Type1161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse6? Type1162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentDoNotCallResponse? Type1163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse? Type1164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentDisclosureClipEntity>? Type1165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse2? Type1166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse3? Type1167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse? Type1168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse2? Type1169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse3? Type1170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse4? Type1171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse5? Type1172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentDisclosureClipsResponse? Type1173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse? Type1174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignEntity>? Type1175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse2? Type1176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse3? Type1177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse4? Type1178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse? Type1179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponseVoicemailMessageOn? Type1180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponseStatus? Type1181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse2? Type1182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse3? Type1183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse4? Type1184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse5? Type1185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse5? Type1186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponseVoicemailMessageOn? Type1187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponseStatus? Type1188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse6? Type1189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse7? Type1190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse8? Type1191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse? Type1192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponseVoicemailMessageOn? Type1193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponseStatus? Type1194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse2? Type1195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse3? Type1196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse4? Type1197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse5? Type1198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse6? Type1199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentCampaignsResponse? Type1200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse? Type1201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponseVoicemailMessageOn? Type1202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponseStatus? Type1203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse2? Type1204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse3? Type1205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse4? Type1206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse5? Type1207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse? Type1208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponseVoicemailMessageOn? Type1209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponseStatus? Type1210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse2? Type1211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse3? Type1212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse4? Type1213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse5? Type1214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse? Type1215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponseVoicemailMessageOn? Type1216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponseStatus? Type1217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse2? Type1218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse3? Type1219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse4? Type1220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse5? Type1221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse? Type1222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn? Type1223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponseStatus? Type1224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse2? Type1225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse3? Type1226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse4? Type1227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse5? Type1228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse? Type1229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignContactEntity>? Type1230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse2? Type1231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse3? Type1232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse4? Type1233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse5? Type1234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse? Type1235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignContactRejection>? Type1236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse2? Type1237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse3? Type1238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse4? Type1239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse5? Type1240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse6? Type1241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentCampaignsContactsResponse? Type1242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse6? Type1243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponseStatus? Type1244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignCall>? Type1245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse7? Type1246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse8? Type1247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse9? Type1248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsExportResponse? Type1249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse? Type1250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentBackgroundSoundEntity>? Type1251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse2? Type1252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse3? Type1253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse? Type1254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse2? Type1255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse3? Type1256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse4? Type1257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse5? Type1258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsDeleteResponse? Type1259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse? Type1260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse2? Type1261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse3? Type1262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse4? Type1263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse? Type1264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicLLMModel>? Type1265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse2? Type1266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse3? Type1267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse? Type1268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationProvider>? Type1269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse2? Type1270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse3? Type1271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse? Type1272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationConnection>? Type1273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse2? Type1274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse3? Type1275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse4? Type1276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse? Type1277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus? Type1278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse2? Type1279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse3? Type1280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse4? Type1281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse5? Type1282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse? Type1283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus? Type1284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse2? Type1285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse3? Type1286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse4? Type1287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse? Type1288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus? Type1289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse2? Type1290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse3? Type1291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse4? Type1292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse5? Type1293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsDeleteResponse? Type1294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse? Type1295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus? Type1296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse2? Type1297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse3? Type1298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse4? Type1299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse5? Type1300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsDetachResponse? Type1301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse? Type1302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus? Type1303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse2? Type1304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse3? Type1305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse4? Type1306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse5? Type1307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse6? Type1308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse? Type1309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AuditLogV1Event>? Type1310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse2? Type1311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse3? Type1312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse4? Type1313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse5? Type1314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse6? Type1315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse7? Type1316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillResponse? Type1317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse? Type1318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse2? Type1319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse3? Type1320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse4? Type1321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse5? Type1322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse6? Type1323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ValidationErrorItem>? Type1324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse7? Type1325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse8? Type1326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrResponse? Type1327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAsrRealtimeResponse? Type1328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse? Type1329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Entity>? Type1330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse2? Type1331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse3? Type1332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse4? Type1333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse? Type1334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse2? Type1335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse3? Type1336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse5? Type1337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse6? Type1338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse7? Type1339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse? Type1340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse2? Type1341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse3? Type1342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse4? Type1343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse5? Type1344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeletePronunciationDictionariesResponse? Type1345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse? Type1346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1VersionEntity>? Type1347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse2? Type1348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse3? Type1349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse4? Type1350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse5? Type1351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse? Type1352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Item>? Type1353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse2? Type1354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse3? Type1355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse4? Type1356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse5? Type1357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse6? Type1358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse7? Type1359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse8? Type1360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeletePronunciationDictionariesVersionsResponse? Type1361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse? Type1362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1CompareRow>? Type1363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse2? Type1364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse3? Type1365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse4? Type1366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse? Type1367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.BillingUsageDay>? Type1368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse2? Type1369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse3? Type1370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse4? Type1371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse5? Type1372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse6? Type1373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse7? Type1374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse8? Type1375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsResponse? Type1376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse? Type1377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse2? Type1378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse3? Type1379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse4? Type1380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse5? Type1381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse? Type1382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminator? Type1383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent? Type1384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse2? Type1385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse3? Type1386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse4? Type1387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse5? Type1388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse? Type1389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.VoiceDesignCandidate>? Type1390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse2? Type1391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse3? Type1392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse4? Type1393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse5? Type1394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse4? Type1395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ModelEntity>? Type1396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse? Type1397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseType? Type1398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseTrainMode? Type1399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseState? Type1400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseVisibility? Type1401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseTakedownCategory? Type1402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponsePvcReleaseState? Type1403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse2? Type1404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse3? Type1405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse4? Type1406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse? Type1407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseType? Type1408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseTrainMode? Type1409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseState? Type1410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseVisibility? Type1411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseTakedownCategory? Type1412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponsePvcReleaseState? Type1413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse2? Type1414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse3? Type1415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelResponse? Type1416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteModelResponse? Type1417 { get; set; }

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
        public global::System.Collections.Generic.List<global::FishAudio.CallingWindow>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.DateTime>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CallingWindowDay>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignRetry>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignContactInput>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicLLMTestJudgeLevel>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionChoiceEntity>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationProviderToolEntity>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionEntity>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationConnectionUsedByAgent>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ASRSegment>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ASRSpeakerTurn>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryItemPayload>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.BillingUsageItem>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationItem>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>>>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, global::System.Collections.Generic.List<string>>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryInline>>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryRef>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryInline>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.TTSTimestampSegment>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.SampleEntity>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ModelAudioQualityEntity>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<byte[]>, byte[]>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<byte[]>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<string>, string>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.GetModelSourceItem>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionSummary>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionDeleteResult>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionSilenceWindow>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.LLMMessageUsage>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ItemsItem>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionEngineFallback>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionTurn>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferRecordingEntity>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntity>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsCreateResponseOverridesAllowedItem>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsGetResponseOverridesAllowedItem>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsCloneResponseOverridesAllowedItem>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentVersionSummary>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentDeployment>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchRun>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestTool>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchSummary>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeSourceSummary>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicDependentAgent>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeFolder>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolSummary>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicToolHeader>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolWarning>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestSummary>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunSummary>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicTestFolder>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummary>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsTemplatesGetResponseLanguage>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateField>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicWhatsAppAccountEntity>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.DoNotCallEntryEntity>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentDisclosureClipEntity>? ListType111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignEntity>? ListType112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignContactEntity>? ListType113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignContactRejection>? ListType114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignCall>? ListType115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentBackgroundSoundEntity>? ListType116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicLLMModel>? ListType117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationProvider>? ListType118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationConnection>? ListType119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AuditLogV1Event>? ListType120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ValidationErrorItem>? ListType121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Entity>? ListType122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1VersionEntity>? ListType123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Item>? ListType124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1CompareRow>? ListType125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.BillingUsageDay>? ListType126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.VoiceDesignCandidate>? ListType127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ModelEntity>? ListType128 { get; set; }
    }
}