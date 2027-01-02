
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
        public global::FishAudio.AgentAdditionalVoice? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAdditionalVoiceLanguage? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackchannelPatch? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundPayload? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundPayloadPreset? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosurePatch? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosurePatchMode? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentEchoGuardPatch? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputPatch? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputPatchTerminator? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuOptionPatch? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuPatch? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOptionPatch>? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMParallelPayload? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMTimeoutsPayload? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundPatch? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailPatch? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatch? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailPatchAction? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengagePatch? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStepPatch>? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageStepPatch? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengagePatchExhaustedAction? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageSchedulePatch? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionContextPayload? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionCreatePayload? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionOverridesPayload? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, int?, double?, bool?>? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatch? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatch? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrPatch? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatch? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentGuardrailsPatch? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentContextPatch? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMPatch? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolsOverridesPayload? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSystemToolsPatch? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatch? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchType? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchMode? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchWarmConnect? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchWarmBriefingType? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferPressKeysPatch? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailurePatch? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchAnnouncementMode? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailurePatchAction? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorPatch? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorPatchModel? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatchAction? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionPatchMessageMode? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrPatchModel? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchEagerness? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConversationPatchHangupFarewellMode? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestinationPatch>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMCustomConfig? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallback? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackMode? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentLLMFallbackModel>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackModel? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMFallbackModelModel? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentLLMPatchModel? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatchFirstMessageMode? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentPromptPatchFirstMessageStart? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchSpeakingLanguage? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentAdditionalVoice>? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchTtsModel? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchEngine? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchLive3Fallback? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoicePatchEffect? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPressKeysPatch? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ErrorMessage? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IncompatibleLanguagesEntity? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.LanguageProblem>? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LanguageProblem? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LanguageProblemField? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LanguageProblemLanguage? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LanguageProblemBlockedBy? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.Live3SetupMismatchEntity? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.Live3SetupMismatchEntityReason? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.Live3SetupUnsupportedMessage? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.Live3SetupMismatchEntity>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionDeletePayload? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionDeleteResult? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionDeleteResultOutcome? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisCriterionResult? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisCriterionResultResult? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisDataValue? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisDataValueType? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<bool?, double?, string>? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisResult? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionAnalysisResultStatus? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisDataValue>? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisCriterionResult>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineFallback? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineRef? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineFallbackReason? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.AgentSessionEngineRefEngine?, string>? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineRefEngine? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineRefusal? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionEngineRefusalReason? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionInitWebhookIgnored? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionInitWebhookIgnoredReason? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLatencySummary? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmCustomRef? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointError? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointErrorType? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmEndpointErrorReason? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmFallback? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmModelRef? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionLlmFallbackReason? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionMessageItem? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsage? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionMessageItemRole? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionSilenceWindow? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolCallItem? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolErrorDetail? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolResultItem? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionToolResultItemStatus? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItem? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemDestinationType? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemMode? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemWarmConnect? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemOutcome? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemDialStatus? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemConsultEndReason? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferItemTransferredCallEndReason? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferMessage>? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferMessage? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferMessageRole? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTurn? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageTokenCost? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageTokenCostCategory? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsageStatus? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.LLMMessageUsageBillingMode? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.LLMMessageTokenCost>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntity? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntityRole? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionRecordingTrackEntityStatus? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferRecordingEntity? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSessionTransferRecordingEntityStatus? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionRecordingTrackEntity>? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentImageAvatar? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOrbAvatar? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntity? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityStatus? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityPublicationState? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntityOverridesAllowedItem>? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityOverridesAllowedItem? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant16? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityAvatarVariant1Discriminator? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateRef? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisCriterion? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisDataField? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisDataFieldType? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisPatch? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisSummaryPatch? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisDataField>? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisCriterion>? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigPatchPayload? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigPatchPayloadMode? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolsPatch? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentWebhooksPatch? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeBasePatch? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVariablesPatch? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayload? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreateTemplate? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant17? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayloadAvatarVariant1Discriminator? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreateTemplateLanguage? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVariablesPatchOnMissing? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicConversationInitWebhookPayload? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhookPayload>? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPostCallWebhookPayload? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayload? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadStatus? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant18? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1Discriminator? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisConfig? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisSummaryConfig? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisDataField>? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisDataField? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisCriterion>? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisCriterion? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisDataFieldType? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentAnalysisSummaryConfigLanguage? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackchannelConfig? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundConfig? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundConfigPreset? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentContextConfig? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfig? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigEagerness? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigInterruptionSensitivity? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageConfig? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentConversationConfigHangupFarewellMode? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestination>? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestination? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundConfig? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenu? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInput? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentEchoGuard? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetector? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureConfig? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureConfigMode? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentGuardrailsConfig? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentIntegrationPreToolSpeech? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentIntegrationPreToolSpeechMode? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadInputTerminator? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOption>? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentKeypadMenuOption? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMConfigRedacted? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMConfigRedactedModel? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMCustomConfigRedacted? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackRedacted? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelRedacted? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackModelRedactedModel? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMParallel? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMFallbackRedactedMode? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentLLMFallbackModelRedacted>? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentLLMTimeouts? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailConfig? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfig? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOutboundVoicemailConfigAction? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPressKeysConfig? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigView? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigViewFirstMessageMode? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentPromptConfigViewFirstMessageStart? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStep>? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageStep? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentReengageConfigExhaustedAction? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSystemToolsConfig? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationType? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationMode? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationWarmConnect? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationWarmBriefingType? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferPressKeys? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailure? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationAnnouncementMode? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferDestinationWarmConnectedAnnouncementMode? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTransferOnFailureAction? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTurnDetectorModel? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVariablesConfig? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVariablesConfigOnMissing? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfigAction? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentVoicemailDetectionConfigMessageMode? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrConfig? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentAsrConfigModel? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentIntegration? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeBaseConfig? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentKnowledgeSourceSnapshot>? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentKnowledgeSourceSnapshot? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolsConfig? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentIntegration>? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfig? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigTtsModel? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigEngine? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigLive3Fallback? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVoiceConfigEffect? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentWebhooksConfig? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicConversationInitWebhook? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhook>? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPostCallWebhook? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigEntity? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentConfigEntityMode? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVersionSummary? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentVersionUpdatePayload? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeployment? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeploymentAction? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDeploymentSource? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDataRetentionPolicy? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentDataRetentionUpdatePayload? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResult? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResultKind? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestAssertionResultToolType? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestConditionResult? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestConditionResultResult? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestJudge? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestJudgeReasoningLevel? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGap? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGapToolType? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMockGapSource? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationResult? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestTranscriptMessage>? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestTranscriptMessage? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallRecord>? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallRecord? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestAssertionResult>? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestConditionResult>? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmEndpointError>? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmFallback>? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallRecordMockSource? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestTranscriptMessageRole? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRun? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunTestType? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunStatus? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunUsage? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunChannel? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchRunEndedBy? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestMockGap>? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunLLMCharge? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunLLMChargeParticipant? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunTokenCharge? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunPlatformFee? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunLLMCharge>? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestTool? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestToolType? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestToolChannel>? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestToolChannel? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummary? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummaryStatus? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchSummaryTriggerSource? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestBatchUpdatePayload? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeSourceSummary? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeSourceSummaryRefreshFrequency? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicDependentAgent? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeFolder? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicKnowledgeFolderPayload? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummary? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummaryToolType? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolSummaryMethod? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentToolPreToolSpeech? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentToolPreToolSpeechMode? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookArgumentPayload? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookHeaderPayload? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookHeaderPayloadKind? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookMockResponsePayload? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayload? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadToolType? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookArgumentPayload>? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadParameterMode? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadMethod? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookHeaderPayload>? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadErrorHandling? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookMockResponsePayload>? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolCreatePayloadExecutionMode? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookToolSigningStatus? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolWarning? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeader? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderKind? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayload? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadParameterMode? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadMethod? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeaderInput>? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderInput? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicToolHeaderInputKind? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentWebhookToolSigningSecretRotatePayload? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSummary? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSummaryTestType? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMessagePayload? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestMessagePayloadRole? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestParamMatcher? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestParamMatcherType? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestReferencedTool? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestReferencedToolType? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationAssertions? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallAssertion>? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolCallAssertion? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestReferencedTool>? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationAssertionsEndedBy? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationConfig? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestSuccessCondition>? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSuccessCondition? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocks? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationConfigChannel? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSimulationContext? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTestParamMatcher>? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMock? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocksStrategy? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolMocksFallback? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolMock>? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolParameter? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestToolParameterType? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayload? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayloadTestType? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestMessagePayload>? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolParameter>? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestCreatePayloadChannel? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestMessage? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestMessageRole? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayload? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayloadTestType? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestUpdatePayloadChannel? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummary? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummaryTestType? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunSummaryStatus? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRun? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunTestType? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunStatus? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunChannel? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunEndedBy? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestRunModels? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSingleStepResult? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshot? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshotTestType? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestMessage>? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTestSnapshotChannel? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTestSettingsPatch? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTestFolder? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTestFolderPayload? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateCardText? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummary? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummaryDirection? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummaryLanguage>? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateSummaryLanguage? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateCardText>? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateFieldText? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateLocaleText? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateFieldText>? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentTemplateTest? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateContent? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTemplateConfig? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTemplateTest>? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentTemplateField? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicTemplateConfigMode? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntity? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityProvider? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityTransferCallerId? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityStatus? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberEntityStatusReason? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppSettings? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberPurchasePayload? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberImportPayload? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberImportPayloadTerminationTransport? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberUpdatePayload? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppSettingsPayload? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberConfigPayload? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PhoneCallCreatePayload? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountEntity? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountEntityStatus? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicPhoneNumberEntity>? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicWhatsAppAccountConnectPayload? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DoNotCallEntryEntity? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DoNotCallEntryEntitySource? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DoNotCallNumbersPayload? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentDisclosureClipEntity? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CallingHours? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CallingHoursContactTimezone? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CallingWindow>? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CallingWindow? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.DateTime>? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CallingWindowDay>? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CallingWindowDay? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCounts? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignEntity? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignRetry? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignEntityVoicemailMessageOn? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignOutcomes? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignEntityStatus? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignNextCall? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignFunnel? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcome>? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignOutcome? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignNextCallReason? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnel>? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCreatePayload? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCreatePayloadVoicemailMessageOn? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignOutcomesInput? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignFunnelInput? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeInput>? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignOutcomeInput? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnelInput>? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignUpdatePayload? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignAttemptCount? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCallResultCount? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCallResultCountResult? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignFunnelCounts? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeCount>? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignOutcomeCount? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignHourCount? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignNotAnsweredCount? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignNotAnsweredCountStatus? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignOutcomeCounts? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnelCounts>? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignOutcomesOutdated? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignCall? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactEntity? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactEntityStatus? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactOutcome? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactInput? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactsAddPayload? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignContactInput>? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactRejection? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CampaignContactAnalysis? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentBackgroundSoundEntity? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMLongContextRates? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTokenRates? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMModel? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMModelId? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudge? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicLLMTestJudgeLevel>? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudgeLevel? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicLLMTestJudgeLevelLevel? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationCredentialEntity? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFieldEntity>? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationCredentialFieldEntity? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFormEntity>? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationCredentialFormEntity? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionChoiceEntity? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionEntity? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationOptionEntityKind? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<bool?, string>? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionChoiceEntity>? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationProviderToolEntity? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationProviderToolEntityRisk? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationProvider? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationProviderToolEntity>? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity>? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationConnectionUsedByAgent? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnection? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionStatus? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationConnectionUsedByAgent>? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionCreate? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationConnectionUpdate? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicIntegrationAttachPayload? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.IntegrationCredentialReplacePayload? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Actor? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1ActorType? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Event? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1EventOutcome? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuditLogV1Target? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateEphemeralTokenRequest? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ValidationErrorItem? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ValidationErrorItemIn? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRSegment? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRSpeakerTurn? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRResponseEntity? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ASRSegment>? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ASRSpeakerTurn>? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRErrorEntity? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRRealtimeServerMessage? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRRealtimeClientMessage? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ASRRealtimeClientMessageType? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1Entity? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryCreatePayload? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryUpdatePayload? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1VersionEntity? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryItemPayload? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryItemPayloadType? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryVersionCreatePayload? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryItemPayload>? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1Item? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1ItemType? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRow? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowType? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowStatus? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryV1CompareRowBaseType? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageDay? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageDaySource? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.BillingUsageItem>? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageItem? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageItemPricing? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsagePricingBasis? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.BillingUsageSummary? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryInline? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationItem>? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationItem? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationDictionaryRef? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PronunciationItemType? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ProsodyControl? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ReferenceAudio? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequest? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequestFormat? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSRequestLatency? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequest? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequestFormat? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSStreamWithTimestampRequestLatency? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSTimestampAlignment? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.TTSTimestampSegment>? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSTimestampSegment? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveErrorEvent? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFinishEvent? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFinishEventReason? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveWithTimestampAudioEvent? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveFlushEvent? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveStartEvent? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveStopEvent? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.TTSLiveTextEvent? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.VoiceDesignRequest? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.VoiceDesignCandidate? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AuthorEntity? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelAudioQualityEntity? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntity? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityType? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityTrainMode? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityState? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.SampleEntity>? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.SampleEntity? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityVisibility? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityTakedownCategory? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelEntityPvcReleaseState? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelQualityEntity? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ModelAudioQualityEntity>? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ModelProtectedNameError? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneRequest? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishRequest? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackRequest? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateRequest? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateRequest? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateRequest? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestRequest? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsRequest? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateRequest? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillRequest? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillRequestFormat? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrRequest? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrRequestDiarize? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrRequestTextFormat? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelRequest? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelRequestVisibility? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]>? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<byte[]>? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelRequest? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelRequestVisibility? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListPublicationState? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListNumberType? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListTestType? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListStatus? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListTestType? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsStatus? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsExportStatus? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsOutcome? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrModel? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAsrRealtimeModel? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageGroupBy? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsModel? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampModel? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampModel? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelVisibility? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelSourceItem? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelSource2? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelSortBy? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse2? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse3? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletPackageResponse4? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponseBalanceStatus? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse2? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse3? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetWalletApiCreditResponse4? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateKeyRevokeResponse? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponseKeyType? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponseSpendLimitReset? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse2? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse3? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetKeySelfResponse4? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSummary>? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse2? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse3? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListResponse4? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse2? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse3? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse4? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse5? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse6? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse7? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse9? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsCreateResponse10? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentSessionsDeleteResponse? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionDeleteResult>? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentSessionsDeleteResponse2? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentSessionsDeleteResponse3? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentSessionsDeleteResponse4? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseStatus? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseEndReason? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseRejectionReason? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseSource? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseDirection? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseDialStatus? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseAnsweredBy? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionInitWebhookIgnored>? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSilenceWindow>? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.LLMMessageUsage>? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ItemsItem>? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.ItemsItem? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseItemDiscriminator? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionEngineFallback>? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTurn>? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse2? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse3? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse4? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse5? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetResponse6? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponseStatus? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferRecordingEntity>? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse2? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse3? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse4? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse5? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsGetRecordingResponse6? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsEndResponse? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse2? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse3? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse4? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse5? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse6? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsListenResponse7? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse2? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse3? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse4? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse5? Type764 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse6? Type765 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsSessionsRerunAnalysisResponse7? Type766 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse? Type767 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntity>? Type768 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse2? Type769 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse3? Type770 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsListResponse4? Type771 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse? Type772 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseStatus? Type773 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponsePublicationState? Type774 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsCreateResponseOverridesAllowedItem>? Type775 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseOverridesAllowedItem? Type776 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant13? Type777 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseAvatarVariant1Discriminator? Type778 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType? Type779 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse2? Type780 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse3? Type781 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse4? Type782 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCreateResponse5? Type783 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse? Type784 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseStatus? Type785 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponsePublicationState? Type786 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsGetResponseOverridesAllowedItem>? Type787 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseOverridesAllowedItem? Type788 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant1? Type789 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseAvatarVariant1Discriminator? Type790 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType? Type791 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse2? Type792 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse3? Type793 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetResponse4? Type794 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse? Type795 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseStatus? Type796 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponsePublicationState? Type797 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>? Type798 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseOverridesAllowedItem? Type799 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant15? Type800 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseAvatarVariant1Discriminator? Type801 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType? Type802 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse2? Type803 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse3? Type804 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse4? Type805 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsUpdateResponse5? Type806 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeleteResponse? Type807 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse? Type808 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant12? Type809 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponseAvatarVariant1Discriminator? Type810 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType? Type811 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse2? Type812 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsGetWidgetResponse3? Type813 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse? Type814 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseStatus? Type815 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponsePublicationState? Type816 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsCloneResponseOverridesAllowedItem>? Type817 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseOverridesAllowedItem? Type818 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AvatarVariant14? Type819 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseAvatarVariant1Discriminator? Type820 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType? Type821 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse2? Type822 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse3? Type823 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse4? Type824 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCloneResponse5? Type825 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse? Type826 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponseMode? Type827 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse2? Type828 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse3? Type829 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigGetResponse4? Type830 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse? Type831 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponseMode? Type832 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse2? Type833 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse3? Type834 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse4? Type835 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse5? Type836 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsConfigUpdateResponse6? Type837 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse? Type838 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponseType? Type839 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponseReason? Type840 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse2? Type841 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse3? Type842 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse4? Type843 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse5? Type844 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestCustomLlmResponse6? Type845 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse? Type846 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse2? Type847 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse3? Type848 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse4? Type849 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPublishResponse5? Type850 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse? Type851 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentVersionSummary>? Type852 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse2? Type853 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse3? Type854 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse4? Type855 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsListResponse5? Type856 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse? Type857 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse2? Type858 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse3? Type859 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsGetResponse4? Type860 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse? Type861 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse2? Type862 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse3? Type863 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse4? Type864 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsUpdateResponse5? Type865 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse? Type866 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse2? Type867 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse3? Type868 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse4? Type869 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsVersionsRollbackResponse5? Type870 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>? Type871 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse? Type872 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentDeployment>? Type873 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse2? Type874 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse3? Type875 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse4? Type876 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsDeploymentsListResponse5? Type877 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentAgentsDataRetentionResponse? Type878 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentAgentsDataRetentionResponse2? Type879 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentAgentsDataRetentionResponse3? Type880 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentAgentsDataRetentionResponse4? Type881 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PutAgentAgentsDataRetentionResponse? Type882 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PutAgentAgentsDataRetentionResponse2? Type883 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PutAgentAgentsDataRetentionResponse3? Type884 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PutAgentAgentsDataRetentionResponse4? Type885 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PutAgentAgentsDataRetentionResponse5? Type886 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsAttachResponse? Type887 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsDetachResponse? Type888 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse? Type889 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponseStatus? Type890 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource? Type891 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchRun>? Type892 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse2? Type893 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse3? Type894 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse4? Type895 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse5? Type896 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse6? Type897 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCreateResponse7? Type898 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse? Type899 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestTool>? Type900 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse2? Type901 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse3? Type902 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsToolsListResponse4? Type903 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse? Type904 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchSummary>? Type905 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse2? Type906 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse3? Type907 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse4? Type908 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesListResponse5? Type909 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse? Type910 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponseStatus? Type911 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource? Type912 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse2? Type913 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse3? Type914 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesGetResponse4? Type915 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse? Type916 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponseStatus? Type917 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource? Type918 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse2? Type919 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse3? Type920 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse4? Type921 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesUpdateResponse5? Type922 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse? Type923 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponseStatus? Type924 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource? Type925 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse2? Type926 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse3? Type927 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsBatchesCancelResponse4? Type928 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse? Type929 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type930 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse2? Type931 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse3? Type932 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse4? Type933 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersAvailableListResponse5? Type934 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse? Type935 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeSourceSummary>? Type936 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse2? Type937 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse3? Type938 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListResponse4? Type939 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse? Type940 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponseRefreshFrequency? Type941 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse2? Type942 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse3? Type943 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse4? Type944 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse5? Type945 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse6? Type946 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse7? Type947 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesCreateResponse8? Type948 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse? Type949 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponseRefreshFrequency? Type950 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse2? Type951 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse3? Type952 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesGetResponse4? Type953 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse? Type954 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponseRefreshFrequency? Type955 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse2? Type956 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse3? Type957 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse4? Type958 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse5? Type959 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesUpdateResponse6? Type960 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesDeleteResponse? Type961 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse? Type962 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency? Type963 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse2? Type964 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse3? Type965 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse4? Type966 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse5? Type967 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse6? Type968 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse? Type969 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicDependentAgent>? Type970 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse2? Type971 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse3? Type972 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse4? Type973 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse? Type974 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeFolder>? Type975 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse2? Type976 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse3? Type977 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersListResponse4? Type978 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse? Type979 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse2? Type980 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse3? Type981 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse4? Type982 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersCreateResponse5? Type983 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse? Type984 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse2? Type985 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse3? Type986 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse4? Type987 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse5? Type988 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersUpdateResponse6? Type989 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsKnowledgeFoldersDeleteResponse? Type990 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse? Type991 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolSummary>? Type992 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse2? Type993 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse3? Type994 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse4? Type995 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListResponse5? Type996 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse? Type997 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseToolType? Type998 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseMethod? Type999 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseParameterMode? Type1000 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeader>? Type1001 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseErrorHandling? Type1002 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponseExecutionMode? Type1003 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolWarning>? Type1004 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse2? Type1005 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse3? Type1006 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsCreateResponse4? Type1007 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse? Type1008 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseToolType? Type1009 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseMethod? Type1010 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseParameterMode? Type1011 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseErrorHandling? Type1012 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponseExecutionMode? Type1013 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse2? Type1014 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse3? Type1015 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsGetResponse4? Type1016 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse? Type1017 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseToolType? Type1018 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseMethod? Type1019 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseParameterMode? Type1020 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseErrorHandling? Type1021 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponseExecutionMode? Type1022 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse2? Type1023 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse3? Type1024 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse4? Type1025 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse5? Type1026 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsUpdateResponse6? Type1027 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteResponse? Type1028 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse? Type1029 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse2? Type1030 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse3? Type1031 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse4? Type1032 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse5? Type1033 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse6? Type1034 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsTestResponse7? Type1035 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse? Type1036 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse2? Type1037 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse3? Type1038 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse4? Type1039 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeleteSigningSecretResponse5? Type1040 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse? Type1041 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse2? Type1042 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse3? Type1043 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse4? Type1044 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse5? Type1045 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsRotateSigningSecretResponse6? Type1046 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse? Type1047 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse2? Type1048 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse3? Type1049 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse4? Type1050 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse5? Type1051 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse? Type1052 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse2? Type1053 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse3? Type1054 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsToolsListAgentsResponse4? Type1055 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse? Type1056 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestSummary>? Type1057 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse2? Type1058 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse3? Type1059 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse4? Type1060 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsListResponse5? Type1061 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse? Type1062 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponseTestType? Type1063 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponseChannel? Type1064 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse2? Type1065 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse3? Type1066 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse4? Type1067 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsCreateResponse5? Type1068 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse? Type1069 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponseTestType? Type1070 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponseChannel? Type1071 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse2? Type1072 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse3? Type1073 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsGetResponse4? Type1074 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse? Type1075 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponseTestType? Type1076 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponseChannel? Type1077 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse2? Type1078 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse3? Type1079 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse4? Type1080 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsUpdateResponse5? Type1081 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsDeleteResponse? Type1082 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse? Type1083 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunSummary>? Type1084 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse2? Type1085 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse3? Type1086 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse4? Type1087 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsListResponse5? Type1088 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsRunsGetResponse? Type1089 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse? Type1090 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse2? Type1091 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse3? Type1092 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse4? Type1093 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsGetResponse5? Type1094 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse? Type1095 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse2? Type1096 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse3? Type1097 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse4? Type1098 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse5? Type1099 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsSettingsUpdateResponse6? Type1100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse? Type1101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicTestFolder>? Type1102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse2? Type1103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse3? Type1104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersListResponse4? Type1105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse? Type1106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse2? Type1107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse3? Type1108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse4? Type1109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersCreateResponse5? Type1110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse? Type1111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse2? Type1112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse3? Type1113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse4? Type1114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse5? Type1115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersUpdateResponse6? Type1116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTestsFoldersDeleteResponse? Type1117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse? Type1118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummary>? Type1119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse2? Type1120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesListResponse3? Type1121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse? Type1122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponseDirection? Type1123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsTemplatesGetResponseLanguage>? Type1124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponseLanguage? Type1125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateLocaleText>? Type1126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateField>? Type1127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateContent>? Type1128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse2? Type1129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse3? Type1130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsTemplatesGetResponse4? Type1131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse? Type1132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse2? Type1133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse3? Type1134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse4? Type1135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersListResponse5? Type1136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse? Type1137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseProvider? Type1138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId? Type1139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus? Type1140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseStatus? Type1141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason? Type1142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse2? Type1143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse3? Type1144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse4? Type1145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse5? Type1146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse6? Type1147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse7? Type1148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersCreateResponse8? Type1149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse? Type1150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseProvider? Type1151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId? Type1152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus? Type1153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseStatus? Type1154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason? Type1155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse2? Type1156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse3? Type1157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersGetResponse4? Type1158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse? Type1159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider? Type1160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId? Type1161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus? Type1162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus? Type1163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason? Type1164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse2? Type1165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse3? Type1166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse4? Type1167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse5? Type1168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse6? Type1169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateResponse7? Type1170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersDeleteResponse? Type1171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse? Type1172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider? Type1173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId? Type1174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus? Type1175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus? Type1176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason? Type1177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse2? Type1178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse3? Type1179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse4? Type1180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse5? Type1181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse6? Type1182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse7? Type1183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse? Type1184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse2? Type1185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse3? Type1186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse4? Type1187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse5? Type1188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse6? Type1189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse8? Type1190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsCallsCreateResponse9? Type1191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse? Type1192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicWhatsAppAccountEntity>? Type1193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse2? Type1194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsListResponse3? Type1195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse? Type1196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus? Type1197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse2? Type1198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse3? Type1199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse4? Type1200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse5? Type1201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse6? Type1202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsCreateResponse7? Type1203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse? Type1204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponseStatus? Type1205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse2? Type1206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse3? Type1207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsGetResponse4? Type1208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsWhatsappAccountsDeleteResponse? Type1209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse? Type1210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.DoNotCallEntryEntity>? Type1211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse2? Type1212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse3? Type1213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse4? Type1214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDoNotCallResponse5? Type1215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse? Type1216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse2? Type1217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse3? Type1218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse4? Type1219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse5? Type1220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallResponse6? Type1221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse? Type1222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse2? Type1223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse3? Type1224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse4? Type1225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse5? Type1226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDoNotCallRemoveResponse6? Type1227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentDoNotCallResponse? Type1228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse? Type1229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentDisclosureClipEntity>? Type1230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse2? Type1231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentDisclosureClipsResponse3? Type1232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse? Type1233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse2? Type1234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse3? Type1235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse4? Type1236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentDisclosureClipsResponse5? Type1237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentDisclosureClipsResponse? Type1238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse? Type1239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignEntity>? Type1240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse2? Type1241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse3? Type1242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse4? Type1243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse? Type1244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponseVoicemailMessageOn? Type1245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponseStatus? Type1246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse2? Type1247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse3? Type1248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse4? Type1249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResponse5? Type1250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse5? Type1251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponseVoicemailMessageOn? Type1252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponseStatus? Type1253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse6? Type1254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse7? Type1255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsResponse8? Type1256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse? Type1257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponseVoicemailMessageOn? Type1258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponseStatus? Type1259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse2? Type1260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse3? Type1261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse4? Type1262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse5? Type1263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchAgentCampaignsResponse6? Type1264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentCampaignsResponse? Type1265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsReportResponse? Type1266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignCallResultCount>? Type1267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignAttemptCount>? Type1268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignHourCount>? Type1269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignNotAnsweredCount>? Type1270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsReportResponse2? Type1271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsReportResponse3? Type1272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsReportResponse4? Type1273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsReportResponse5? Type1274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse? Type1275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn? Type1276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponseStatus? Type1277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse2? Type1278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse3? Type1279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse4? Type1280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsResumeResponse5? Type1281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse? Type1282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponseVoicemailMessageOn? Type1283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponseStatus? Type1284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse2? Type1285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse3? Type1286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse4? Type1287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStartResponse5? Type1288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse? Type1289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponseVoicemailMessageOn? Type1290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponseStatus? Type1291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse2? Type1292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse3? Type1293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse4? Type1294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsStopResponse5? Type1295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse? Type1296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponseVoicemailMessageOn? Type1297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponseStatus? Type1298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse2? Type1299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse3? Type1300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse4? Type1301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsPauseResponse5? Type1302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse? Type1303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse2? Type1304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse3? Type1305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse4? Type1306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse5? Type1307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse6? Type1308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse? Type1309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignContactEntity>? Type1310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse2? Type1311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse3? Type1312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse4? Type1313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse5? Type1314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse? Type1315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignContactRejection>? Type1316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse2? Type1317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse3? Type1318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse4? Type1319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse5? Type1320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAgentCampaignsContactsResponse6? Type1321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteAgentCampaignsContactsResponse? Type1322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse6? Type1323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponseStatus? Type1324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignCall>? Type1325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse7? Type1326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse8? Type1327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsContactsResponse9? Type1328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAgentCampaignsExportResponse? Type1329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse? Type1330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AgentBackgroundSoundEntity>? Type1331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse2? Type1332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsListResponse3? Type1333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse? Type1334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse2? Type1335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse3? Type1336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse4? Type1337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsCreateResponse5? Type1338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsDeleteResponse? Type1339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse? Type1340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse2? Type1341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse3? Type1342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse4? Type1343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse? Type1344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicLLMModel>? Type1345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse2? Type1346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsLlmModelsListResponse3? Type1347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse? Type1348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationProvider>? Type1349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse2? Type1350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsProvidersListResponse3? Type1351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse? Type1352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationConnection>? Type1353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse2? Type1354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse3? Type1355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsListResponse4? Type1356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse? Type1357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus? Type1358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse2? Type1359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse3? Type1360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse4? Type1361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse5? Type1362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsCreateResponse6? Type1363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse? Type1364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus? Type1365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse2? Type1366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse3? Type1367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsGetResponse4? Type1368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse? Type1369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus? Type1370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse2? Type1371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse3? Type1372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse4? Type1373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse5? Type1374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsDeleteResponse? Type1375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse? Type1376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus? Type1377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse2? Type1378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse3? Type1379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse4? Type1380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsAttachResponse5? Type1381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsDetachResponse? Type1382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse? Type1383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus? Type1384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse2? Type1385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse3? Type1386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse4? Type1387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse5? Type1388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse6? Type1389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse? Type1390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.AuditLogV1Event>? Type1391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse2? Type1392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse3? Type1393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse4? Type1394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse5? Type1395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse6? Type1396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAuditLogsResponse7? Type1397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAudioInfillResponse? Type1398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse? Type1399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse2? Type1400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse3? Type1401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse4? Type1402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse5? Type1403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse6? Type1404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ValidationErrorItem>? Type1405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse7? Type1406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAuthTokensResponse8? Type1407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateAsrResponse? Type1408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetAsrRealtimeResponse? Type1409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse? Type1410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Entity>? Type1411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse2? Type1412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse3? Type1413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse4? Type1414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse? Type1415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse2? Type1416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesResponse3? Type1417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse5? Type1418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse6? Type1419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesResponse7? Type1420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse? Type1421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse2? Type1422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse3? Type1423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse4? Type1424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchPronunciationDictionariesResponse5? Type1425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeletePronunciationDictionariesResponse? Type1426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse? Type1427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1VersionEntity>? Type1428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse2? Type1429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse3? Type1430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse4? Type1431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse5? Type1432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse? Type1433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Item>? Type1434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse2? Type1435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse3? Type1436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse4? Type1437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreatePronunciationDictionariesVersionsResponse5? Type1438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse6? Type1439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse7? Type1440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsResponse8? Type1441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeletePronunciationDictionariesVersionsResponse? Type1442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse? Type1443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1CompareRow>? Type1444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse2? Type1445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse3? Type1446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse4? Type1447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse? Type1448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.BillingUsageDay>? Type1449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse2? Type1450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse3? Type1451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse4? Type1452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse5? Type1453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse6? Type1454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse7? Type1455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetBillingUsageResponse8? Type1456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsResponse? Type1457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse? Type1458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse2? Type1459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse3? Type1460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse4? Type1461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateTtsStreamWithTimestampResponse5? Type1462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse? Type1463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminator? Type1464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent? Type1465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse2? Type1466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse3? Type1467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse4? Type1468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetTtsLiveWithTimestampResponse5? Type1469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse? Type1470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.VoiceDesignCandidate>? Type1471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse2? Type1472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse3? Type1473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse4? Type1474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateVoiceDesignResponse5? Type1475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse4? Type1476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::FishAudio.ModelEntity>? Type1477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse? Type1478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseType? Type1479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseTrainMode? Type1480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseState? Type1481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseVisibility? Type1482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponseTakedownCategory? Type1483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponsePvcReleaseState? Type1484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::FishAudio.ErrorMessage, global::FishAudio.ModelProtectedNameError>? Type1485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse3? Type1486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse4? Type1487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse5? Type1488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse6? Type1489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse7? Type1490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse8? Type1491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse9? Type1492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.CreateModelResponse10? Type1493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse? Type1494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseType? Type1495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseTrainMode? Type1496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseState? Type1497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseVisibility? Type1498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponseTakedownCategory? Type1499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponsePvcReleaseState? Type1500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse2? Type1501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.GetModelResponse3? Type1502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PatchModelResponse? Type1503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.DeleteModelResponse? Type1504 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOptionPatch>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentReengageStepPatch>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestinationPatch>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentLLMFallbackModel>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentAdditionalVoice>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.LanguageProblem>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.Live3SetupMismatchEntity>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisDataValue>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisCriterionResult>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferMessage>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.LLMMessageTokenCost>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionRecordingTrackEntity>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntityOverridesAllowedItem>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisDataField>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisCriterion>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicPostCallWebhookPayload>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisDataField>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisCriterion>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestination>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOption>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentLLMFallbackModelRedacted>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentReengageStep>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentKnowledgeSourceSnapshot>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentIntegration>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicPostCallWebhook>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestTranscriptMessage>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallRecord>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestAssertionResult>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestConditionResult>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmEndpointError>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmFallback>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestMockGap>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunLLMCharge>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestToolChannel>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentWebhookArgumentPayload>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentWebhookHeaderPayload>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentWebhookMockResponsePayload>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicToolHeaderInput>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallAssertion>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestReferencedTool>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestSuccessCondition>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestToolMock>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestMessagePayload>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTestToolParameter>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestMessage>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummaryLanguage>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentTemplateTest>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicPhoneNumberEntity>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CallingWindow>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.DateTime>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CallingWindowDay>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignRetry>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignOutcome>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignFunnel>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignOutcomeInput>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignFunnelInput>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignOutcomeCount>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignFunnelCounts>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignContactInput>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicLLMTestJudgeLevel>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationCredentialFieldEntity>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationCredentialFormEntity>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionChoiceEntity>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationProviderToolEntity>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionEntity>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.IntegrationConnectionUsedByAgent>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ASRSegment>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ASRSpeakerTurn>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryItemPayload>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.BillingUsageItem>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationItem>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>>>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<string, global::System.Collections.Generic.List<string>>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryInline>>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryRef>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryInline>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.TTSTimestampSegment>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.SampleEntity>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ModelAudioQualityEntity>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<byte[]>, byte[]>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<byte[]>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<string>, string>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.GetModelSourceItem>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionSummary>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionDeleteResult>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionInitWebhookIgnored>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionSilenceWindow>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.LLMMessageUsage>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ItemsItem>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionEngineFallback>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionTurn>? ListType95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferRecordingEntity>? ListType96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntity>? ListType97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsCreateResponseOverridesAllowedItem>? ListType98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsGetResponseOverridesAllowedItem>? ListType99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>? ListType100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsCloneResponseOverridesAllowedItem>? ListType101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentVersionSummary>? ListType102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentDeployment>? ListType103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchRun>? ListType104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestTool>? ListType105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchSummary>? ListType106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeSourceSummary>? ListType108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicDependentAgent>? ListType109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeFolder>? ListType110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolSummary>? ListType111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicToolHeader>? ListType112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolWarning>? ListType113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestSummary>? ListType114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunSummary>? ListType115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicTestFolder>? ListType116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummary>? ListType117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentsTemplatesGetResponseLanguage>? ListType118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateField>? ListType119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicWhatsAppAccountEntity>? ListType120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.DoNotCallEntryEntity>? ListType121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentDisclosureClipEntity>? ListType122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignEntity>? ListType123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignCallResultCount>? ListType124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignAttemptCount>? ListType125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignHourCount>? ListType126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignNotAnsweredCount>? ListType127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignContactEntity>? ListType128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignContactRejection>? ListType129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.CampaignCall>? ListType130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AgentBackgroundSoundEntity>? ListType131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicLLMModel>? ListType132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationProvider>? ListType133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationConnection>? ListType134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.AuditLogV1Event>? ListType135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ValidationErrorItem>? ListType136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Entity>? ListType137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1VersionEntity>? ListType138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Item>? ListType139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1CompareRow>? ListType140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.BillingUsageDay>? ListType141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.VoiceDesignCandidate>? ListType142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.ModelEntity>? ListType143 { get; set; }
    }
}