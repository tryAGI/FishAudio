
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.RevokeCredentials))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionKeypadMenu))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionKeypadMenuOutcome), TypeInfoPropertyName = "AgentSessionKeypadMenuOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionKeypadMenuInput), TypeInfoPropertyName = "AgentSessionKeypadMenuInput2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryStatus), TypeInfoPropertyName = "AgentSessionSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryEndReason), TypeInfoPropertyName = "AgentSessionSummaryEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryRejectionReason), TypeInfoPropertyName = "AgentSessionSummaryRejectionReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummarySource), TypeInfoPropertyName = "AgentSessionSummarySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryDirection), TypeInfoPropertyName = "AgentSessionSummaryDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryDialStatus), TypeInfoPropertyName = "AgentSessionSummaryDialStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryAnsweredBy), TypeInfoPropertyName = "AgentSessionSummaryAnsweredBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.JsonValue))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.SessionCampaign))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAdditionalVoice))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAdditionalVoiceLanguage), TypeInfoPropertyName = "AgentAdditionalVoiceLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackchannelPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset), TypeInfoPropertyName = "AgentBackgroundSoundPayloadPreset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentDisclosurePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentDisclosurePatchMode), TypeInfoPropertyName = "AgentDisclosurePatchMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentEchoGuardPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInputPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInputPatchTerminator), TypeInfoPropertyName = "AgentKeypadInputPatchTerminator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadMenuOptionPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadMenuPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOptionPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMParallelPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMTimeoutsPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailPatchAction), TypeInfoPropertyName = "AgentOutboundVoicemailPatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengagePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStepPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengageStepPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengagePatchExhaustedAction), TypeInfoPropertyName = "AgentReengagePatchExhaustedAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengageSchedulePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionContextPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionOverridesPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>), TypeInfoPropertyName = "AnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentGuardrailsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentContextPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionToolsOverridesPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSystemToolsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchType), TypeInfoPropertyName = "AgentTransferDestinationPatchType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchMode), TypeInfoPropertyName = "AgentTransferDestinationPatchMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnect), TypeInfoPropertyName = "AgentTransferDestinationPatchWarmConnect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchWarmBriefingType), TypeInfoPropertyName = "AgentTransferDestinationPatchWarmBriefingType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferPressKeysPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailurePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode), TypeInfoPropertyName = "AgentTransferDestinationPatchAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode), TypeInfoPropertyName = "AgentTransferDestinationPatchWarmConnectedAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailurePatchAction), TypeInfoPropertyName = "AgentTransferOnFailurePatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorPatchModel), TypeInfoPropertyName = "AgentTurnDetectorPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionPatchAction), TypeInfoPropertyName = "AgentVoicemailDetectionPatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionPatchMessageMode), TypeInfoPropertyName = "AgentVoicemailDetectionPatchMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrPatchModel), TypeInfoPropertyName = "PublicAgentAsrPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchEagerness), TypeInfoPropertyName = "PublicAgentConversationPatchEagerness2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity), TypeInfoPropertyName = "PublicAgentConversationPatchInterruptionSensitivity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchHangupFarewellMode), TypeInfoPropertyName = "PublicAgentConversationPatchHangupFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestinationPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMCustomConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallback))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackMode), TypeInfoPropertyName = "PublicAgentLLMFallbackMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentLLMFallbackModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackModelModel), TypeInfoPropertyName = "PublicAgentLLMFallbackModelModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMPatchModel), TypeInfoPropertyName = "PublicAgentLLMPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageMode), TypeInfoPropertyName = "PublicAgentPromptPatchFirstMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageStart), TypeInfoPropertyName = "PublicAgentPromptPatchFirstMessageStart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage), TypeInfoPropertyName = "PublicAgentVoicePatchSpeakingLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentAdditionalVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchTtsModel), TypeInfoPropertyName = "PublicAgentVoicePatchTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchEngine), TypeInfoPropertyName = "PublicAgentVoicePatchEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchLive3Fallback), TypeInfoPropertyName = "PublicAgentVoicePatchLive3Fallback2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchEffect), TypeInfoPropertyName = "PublicAgentVoicePatchEffect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPressKeysPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode), TypeInfoPropertyName = "PublicSystemToolsPatchHangUpCallFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ErrorMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IncompatibleLanguagesEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.LanguageProblem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LanguageProblem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LanguageProblemField), TypeInfoPropertyName = "LanguageProblemField2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LanguageProblemLanguage), TypeInfoPropertyName = "LanguageProblemLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LanguageProblemBlockedBy), TypeInfoPropertyName = "LanguageProblemBlockedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.Live3SetupMismatchEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.Live3SetupMismatchEntityReason), TypeInfoPropertyName = "Live3SetupMismatchEntityReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.Live3SetupUnsupportedMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.Live3SetupMismatchEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionDeletePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionDeleteResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionDeleteResultOutcome), TypeInfoPropertyName = "AgentSessionDeleteResultOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisCriterionResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisCriterionResultResult), TypeInfoPropertyName = "AgentSessionAnalysisCriterionResultResult2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisDataValue))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisDataValueType), TypeInfoPropertyName = "AgentSessionAnalysisDataValueType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, double?, string>), TypeInfoPropertyName = "AnyOfBooleanDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisResultStatus), TypeInfoPropertyName = "AgentSessionAnalysisResultStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisDataValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisCriterionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineFallback))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineFallbackReason), TypeInfoPropertyName = "AgentSessionEngineFallbackReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.AgentSessionEngineRefEngine?, string>), TypeInfoPropertyName = "AnyOfAgentSessionEngineRefEngineString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineRefEngine), TypeInfoPropertyName = "AgentSessionEngineRefEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineRefusal))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineRefusalReason), TypeInfoPropertyName = "AgentSessionEngineRefusalReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionInitWebhookIgnored))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionInitWebhookIgnoredReason), TypeInfoPropertyName = "AgentSessionInitWebhookIgnoredReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLatencySummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmCustomRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointErrorType), TypeInfoPropertyName = "AgentSessionLlmEndpointErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason), TypeInfoPropertyName = "AgentSessionLlmEndpointErrorReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmFallback))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmModelRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmFallbackReason), TypeInfoPropertyName = "AgentSessionLlmFallbackReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionMessageItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LLMMessageUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionMessageItemRole), TypeInfoPropertyName = "AgentSessionMessageItemRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSilenceWindow))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionToolCallItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionToolErrorDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionToolResultItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionToolResultItemStatus), TypeInfoPropertyName = "AgentSessionToolResultItemStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemDestinationType), TypeInfoPropertyName = "AgentSessionTransferItemDestinationType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemMode), TypeInfoPropertyName = "AgentSessionTransferItemMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemWarmConnect), TypeInfoPropertyName = "AgentSessionTransferItemWarmConnect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemOutcome), TypeInfoPropertyName = "AgentSessionTransferItemOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemDialStatus), TypeInfoPropertyName = "AgentSessionTransferItemDialStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemConsultEndReason), TypeInfoPropertyName = "AgentSessionTransferItemConsultEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemTransferredCallEndReason), TypeInfoPropertyName = "AgentSessionTransferItemTransferredCallEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferMessageRole), TypeInfoPropertyName = "AgentSessionTransferMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTurn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LLMMessageTokenCost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LLMMessageTokenCostCategory), TypeInfoPropertyName = "LLMMessageTokenCostCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LLMMessageUsageStatus), TypeInfoPropertyName = "LLMMessageUsageStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LLMMessageUsageBillingMode), TypeInfoPropertyName = "LLMMessageUsageBillingMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.LLMMessageTokenCost>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionRecordingTrackEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionRecordingTrackEntityRole), TypeInfoPropertyName = "AgentSessionRecordingTrackEntityRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionRecordingTrackEntityStatus), TypeInfoPropertyName = "AgentSessionRecordingTrackEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferRecordingEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferRecordingEntityStatus), TypeInfoPropertyName = "AgentSessionTransferRecordingEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionRecordingTrackEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentImageAvatar))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOrbAvatar))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityStatus), TypeInfoPropertyName = "PublicAgentEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityPublicationState), TypeInfoPropertyName = "PublicAgentEntityPublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntityOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityOverridesAllowedItem), TypeInfoPropertyName = "PublicAgentEntityOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AvatarVariant16))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityAvatarVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType), TypeInfoPropertyName = "PublicAgentEntityAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisCriterion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataFieldType), TypeInfoPropertyName = "PublicAgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage), TypeInfoPropertyName = "PublicAgentAnalysisSummaryPatchLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConfigPatchPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConfigPatchPayloadMode), TypeInfoPropertyName = "PublicAgentConfigPatchPayloadMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentWebhooksPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentKnowledgeBasePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentCreateTemplate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AvatarVariant17))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentCreatePayloadAvatarVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType), TypeInfoPropertyName = "PublicAgentCreatePayloadAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentCreateTemplateLanguage), TypeInfoPropertyName = "PublicAgentCreateTemplateLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing), TypeInfoPropertyName = "PublicAgentVariablesPatchOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicConversationInitWebhookPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhookPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPostCallWebhookPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadStatus), TypeInfoPropertyName = "PublicAgentUpdatePayloadStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item), TypeInfoPropertyName = "PublicAgentUpdatePayloadOverridesAllowedVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AvatarVariant18))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType), TypeInfoPropertyName = "PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisSummaryConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisDataField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisCriterion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisDataFieldType), TypeInfoPropertyName = "AgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisSummaryConfigLanguage), TypeInfoPropertyName = "AgentAnalysisSummaryConfigLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackchannelConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundConfigPreset), TypeInfoPropertyName = "AgentBackgroundSoundConfigPreset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentContextConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigEagerness), TypeInfoPropertyName = "AgentConversationConfigEagerness2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigInterruptionSensitivity), TypeInfoPropertyName = "AgentConversationConfigInterruptionSensitivity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengageConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigHangupFarewellMode), TypeInfoPropertyName = "AgentConversationConfigHangupFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestination>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestination))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadMenu))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentEchoGuard))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetector))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentDisclosureConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentDisclosureConfigMode), TypeInfoPropertyName = "AgentDisclosureConfigMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentGuardrailsConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentIntegrationPreToolSpeech))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode), TypeInfoPropertyName = "AgentIntegrationPreToolSpeechMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInputTerminator), TypeInfoPropertyName = "AgentKeypadInputTerminator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOption>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadMenuOption))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMConfigRedacted))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMConfigRedactedModel), TypeInfoPropertyName = "AgentLLMConfigRedactedModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMCustomConfigRedacted))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackRedacted))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackModelRedacted))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackModelRedactedModel), TypeInfoPropertyName = "AgentLLMFallbackModelRedactedModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMParallel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackRedactedMode), TypeInfoPropertyName = "AgentLLMFallbackRedactedMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentLLMFallbackModelRedacted>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMTimeouts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailConfigAction), TypeInfoPropertyName = "AgentOutboundVoicemailConfigAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentPressKeysConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentPromptConfigView))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentPromptConfigViewFirstMessageMode), TypeInfoPropertyName = "AgentPromptConfigViewFirstMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentPromptConfigViewFirstMessageStart), TypeInfoPropertyName = "AgentPromptConfigViewFirstMessageStart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStep>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengageStep))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengageConfigExhaustedAction), TypeInfoPropertyName = "AgentReengageConfigExhaustedAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSystemToolsConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode), TypeInfoPropertyName = "AgentSystemToolsConfigHangUpCallFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationType), TypeInfoPropertyName = "AgentTransferDestinationType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationMode), TypeInfoPropertyName = "AgentTransferDestinationMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationWarmConnect), TypeInfoPropertyName = "AgentTransferDestinationWarmConnect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationWarmBriefingType), TypeInfoPropertyName = "AgentTransferDestinationWarmBriefingType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferPressKeys))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailure))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode), TypeInfoPropertyName = "AgentTransferDestinationAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationWarmConnectedAnnouncementMode), TypeInfoPropertyName = "AgentTransferDestinationWarmConnectedAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailureAction), TypeInfoPropertyName = "AgentTransferOnFailureAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorModel), TypeInfoPropertyName = "AgentTurnDetectorModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVariablesConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVariablesConfigOnMissing), TypeInfoPropertyName = "AgentVariablesConfigOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionConfigAction), TypeInfoPropertyName = "AgentVoicemailDetectionConfigAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionConfigMessageMode), TypeInfoPropertyName = "AgentVoicemailDetectionConfigMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrConfigModel), TypeInfoPropertyName = "PublicAgentAsrConfigModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentIntegration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentKnowledgeBaseConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentKnowledgeSourceSnapshot>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentKnowledgeSourceSnapshot))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolsConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentIntegration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage), TypeInfoPropertyName = "PublicAgentVoiceConfigSpeakingLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel), TypeInfoPropertyName = "PublicAgentVoiceConfigTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigEngine), TypeInfoPropertyName = "PublicAgentVoiceConfigEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigLive3Fallback), TypeInfoPropertyName = "PublicAgentVoiceConfigLive3Fallback2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigEffect), TypeInfoPropertyName = "PublicAgentVoiceConfigEffect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentWebhooksConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicConversationInitWebhook))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhook>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPostCallWebhook))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConfigEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConfigEntityMode), TypeInfoPropertyName = "PublicAgentConfigEntityMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVersionSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVersionUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDeployment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDeploymentAction), TypeInfoPropertyName = "PublicAgentDeploymentAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDeploymentSource), TypeInfoPropertyName = "PublicAgentDeploymentSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDataRetentionPolicy))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDataRetentionUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestAssertionResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestAssertionResultKind), TypeInfoPropertyName = "AgentTestAssertionResultKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestAssertionResultToolType), TypeInfoPropertyName = "AgentTestAssertionResultToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestConditionResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestConditionResultResult), TypeInfoPropertyName = "AgentTestConditionResultResult2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestJudge))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestJudgeReasoningLevel), TypeInfoPropertyName = "AgentTestJudgeReasoningLevel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestMockGap))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestMockGapToolType), TypeInfoPropertyName = "AgentTestMockGapToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestMockGapSource), TypeInfoPropertyName = "AgentTestMockGapSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSimulationResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestTranscriptMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestTranscriptMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolCallRecord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestAssertionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestConditionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmEndpointError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmFallback>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolCallRecordMockSource), TypeInfoPropertyName = "AgentTestToolCallRecordMockSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestTranscriptMessageRole), TypeInfoPropertyName = "AgentTestTranscriptMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRun))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRunTestType), TypeInfoPropertyName = "PublicAgentTestBatchRunTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRunStatus), TypeInfoPropertyName = "PublicAgentTestBatchRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRunChannel), TypeInfoPropertyName = "PublicAgentTestBatchRunChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRunEndedBy), TypeInfoPropertyName = "PublicAgentTestBatchRunEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestMockGap>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunLLMCharge))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunLLMChargeParticipant), TypeInfoPropertyName = "PublicAgentTestRunLLMChargeParticipant2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunTokenCharge))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunPlatformFee))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunLLMCharge>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestTool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestToolType), TypeInfoPropertyName = "PublicAgentTestToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestToolChannel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestToolChannel), TypeInfoPropertyName = "PublicAgentTestToolChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchSummaryStatus), TypeInfoPropertyName = "PublicAgentTestBatchSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchSummaryTriggerSource), TypeInfoPropertyName = "PublicAgentTestBatchSummaryTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicKnowledgeSourceSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicKnowledgeSourceSummaryRefreshFrequency), TypeInfoPropertyName = "PublicKnowledgeSourceSummaryRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicDependentAgent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicKnowledgeFolder))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicKnowledgeFolderPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummaryToolType), TypeInfoPropertyName = "PublicAgentToolSummaryToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummaryMethod), TypeInfoPropertyName = "PublicAgentToolSummaryMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentToolPreToolSpeech))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentToolPreToolSpeechMode), TypeInfoPropertyName = "AgentToolPreToolSpeechMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookArgumentPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookHeaderPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookHeaderPayloadKind), TypeInfoPropertyName = "AgentWebhookHeaderPayloadKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookMockResponsePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType), TypeInfoPropertyName = "PublicAgentToolCreatePayloadToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookArgumentPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode), TypeInfoPropertyName = "PublicAgentToolCreatePayloadParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod), TypeInfoPropertyName = "PublicAgentToolCreatePayloadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookHeaderPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling), TypeInfoPropertyName = "PublicAgentToolCreatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookMockResponsePayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode), TypeInfoPropertyName = "PublicAgentToolCreatePayloadExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookToolSigningStatus))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolWarning))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeader))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderKind), TypeInfoPropertyName = "PublicToolHeaderKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeaderInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderInputKind), TypeInfoPropertyName = "PublicToolHeaderInputKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookToolSigningSecretRotatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestSummaryTestType), TypeInfoPropertyName = "PublicAgentTestSummaryTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestMessagePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestMessagePayloadRole), TypeInfoPropertyName = "AgentTestMessagePayloadRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestParamMatcher))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestParamMatcherType), TypeInfoPropertyName = "AgentTestParamMatcherType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestReferencedTool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestReferencedToolType), TypeInfoPropertyName = "AgentTestReferencedToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSimulationAssertions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallAssertion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolCallAssertion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestReferencedTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSimulationAssertionsEndedBy), TypeInfoPropertyName = "AgentTestSimulationAssertionsEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSimulationConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestSuccessCondition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSuccessCondition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolMocks))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSimulationConfigChannel), TypeInfoPropertyName = "AgentTestSimulationConfigChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSimulationContext))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTestParamMatcher>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolMock))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolMocksStrategy), TypeInfoPropertyName = "AgentTestToolMocksStrategy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolMocksFallback), TypeInfoPropertyName = "AgentTestToolMocksFallback2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolMock>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolParameter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolParameterType), TypeInfoPropertyName = "AgentTestToolParameterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestCreatePayloadTestType), TypeInfoPropertyName = "PublicAgentTestCreatePayloadTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestMessagePayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolParameter>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestCreatePayloadChannel), TypeInfoPropertyName = "PublicAgentTestCreatePayloadChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestMessageRole), TypeInfoPropertyName = "PublicAgentTestMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestUpdatePayloadTestType), TypeInfoPropertyName = "PublicAgentTestUpdatePayloadTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestUpdatePayloadChannel), TypeInfoPropertyName = "PublicAgentTestUpdatePayloadChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunSummaryTestType), TypeInfoPropertyName = "PublicAgentTestRunSummaryTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunSummaryStatus), TypeInfoPropertyName = "PublicAgentTestRunSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRun))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunTestType), TypeInfoPropertyName = "PublicAgentTestRunTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunStatus), TypeInfoPropertyName = "PublicAgentTestRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunChannel), TypeInfoPropertyName = "PublicAgentTestRunChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunEndedBy), TypeInfoPropertyName = "PublicAgentTestRunEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunModels))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSingleStepResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestSnapshot))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestSnapshotTestType), TypeInfoPropertyName = "PublicAgentTestSnapshotTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestSnapshotChannel), TypeInfoPropertyName = "PublicAgentTestSnapshotChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSettingsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicTestFolder))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicTestFolderPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateCardText))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateSummaryDirection), TypeInfoPropertyName = "PublicAgentTemplateSummaryDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummaryLanguage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage), TypeInfoPropertyName = "PublicAgentTemplateSummaryLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateCardText>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTemplateFieldText))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTemplateLocaleText))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateFieldText>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTemplateTest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateContent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicTemplateConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTemplateTest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicTemplateConfigMode), TypeInfoPropertyName = "PublicTemplateConfigMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityProvider), TypeInfoPropertyName = "PublicPhoneNumberEntityProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId), TypeInfoPropertyName = "PublicPhoneNumberEntityTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus), TypeInfoPropertyName = "PublicPhoneNumberEntityCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatus), TypeInfoPropertyName = "PublicPhoneNumberEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason), TypeInfoPropertyName = "PublicPhoneNumberEntityStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppSettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberPurchasePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport), TypeInfoPropertyName = "PublicSipNumberImportPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId), TypeInfoPropertyName = "PublicPhoneNumberUpdatePayloadTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppSettingsPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport), TypeInfoPropertyName = "PublicSipNumberConfigPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PhoneCallCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppAccountEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus), TypeInfoPropertyName = "PublicWhatsAppAccountEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicPhoneNumberEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppAccountConnectPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DoNotCallEntryEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DoNotCallEntryEntitySource), TypeInfoPropertyName = "DoNotCallEntryEntitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DoNotCallNumbersPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentDisclosureClipEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CallingHours))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CallingHoursContactTimezone), TypeInfoPropertyName = "CallingHoursContactTimezone2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CallingWindow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CallingWindow))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.DateTime>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CallingWindowDay>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CallingWindowDay), TypeInfoPropertyName = "CallingWindowDay2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignCounts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignRetry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignEntityVoicemailMessageOn), TypeInfoPropertyName = "CampaignEntityVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignOutcomes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignEntityStatus), TypeInfoPropertyName = "CampaignEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignNextCall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignFunnel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcome>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignOutcome))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignNextCallReason), TypeInfoPropertyName = "CampaignNextCallReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignCreatePayloadVoicemailMessageOn), TypeInfoPropertyName = "CampaignCreatePayloadVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignOutcomesInput))]
    internal sealed partial class SourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignFunnelInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignOutcomeInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnelInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn), TypeInfoPropertyName = "CampaignUpdatePayloadVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignAttemptCount))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignCallResultCount))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignCallResultCountResult), TypeInfoPropertyName = "CampaignCallResultCountResult2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignFunnelCounts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignOutcomeCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignOutcomeCount))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignHourCount))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignNotAnsweredCount))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignNotAnsweredCountStatus), TypeInfoPropertyName = "CampaignNotAnsweredCountStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignOutcomeCounts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignFunnelCounts>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignOutcomesOutdated))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignCall))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignContactEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignContactEntityStatus), TypeInfoPropertyName = "CampaignContactEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignContactOutcome))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignContactInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignContactsAddPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignContactInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignContactRejection))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignContactAnalysis))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMLongContextRates))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTokenRates))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMModelId), TypeInfoPropertyName = "PublicLLMModelId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTestJudge))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicLLMTestJudgeLevel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTestJudgeLevel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel), TypeInfoPropertyName = "PublicLLMTestJudgeLevelLevel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationCredentialEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFieldEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationCredentialFieldEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFormEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationCredentialFormEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationOptionChoiceEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationOptionEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationOptionEntityKind), TypeInfoPropertyName = "IntegrationOptionEntityKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, string>), TypeInfoPropertyName = "AnyOfBooleanString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionChoiceEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationProviderToolEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationProviderToolEntityRisk), TypeInfoPropertyName = "IntegrationProviderToolEntityRisk2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationProvider))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationProviderToolEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationConnectionUsedByAgent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnection))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnectionStatus), TypeInfoPropertyName = "PublicIntegrationConnectionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationConnectionUsedByAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnectionCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnectionUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationAttachPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationCredentialReplacePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1Actor))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1ActorType), TypeInfoPropertyName = "AuditLogV1ActorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1Event))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1EventOutcome), TypeInfoPropertyName = "AuditLogV1EventOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1Target))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateEphemeralTokenRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ValidationErrorItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ValidationErrorItemIn), TypeInfoPropertyName = "ValidationErrorItemIn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRSegment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRSpeakerTurn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRResponseEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ASRSegment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ASRSpeakerTurn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRErrorEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRRealtimeServerMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRRealtimeClientMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRRealtimeClientMessageType), TypeInfoPropertyName = "ASRRealtimeClientMessageType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1Entity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1VersionEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryItemPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryItemPayloadType), TypeInfoPropertyName = "PronunciationDictionaryItemPayloadType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryVersionCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryItemPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1Item))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1ItemType), TypeInfoPropertyName = "PronunciationDictionaryV1ItemType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRow))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowType), TypeInfoPropertyName = "PronunciationDictionaryV1CompareRowType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowStatus), TypeInfoPropertyName = "PronunciationDictionaryV1CompareRowStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowBaseType), TypeInfoPropertyName = "PronunciationDictionaryV1CompareRowBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.BillingUsageDay))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.BillingUsageDaySource), TypeInfoPropertyName = "BillingUsageDaySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.BillingUsageItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.BillingUsageItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.BillingUsageItemPricing), TypeInfoPropertyName = "BillingUsageItemPricing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.BillingUsagePricingBasis))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.BillingUsageSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryInline))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationItemType), TypeInfoPropertyName = "PronunciationItemType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ProsodyControl))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ReferenceAudio))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>), TypeInfoPropertyName = "AnyOfIListReferenceAudioIListIListReferenceAudio2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, global::System.Collections.Generic.IList<string>>), TypeInfoPropertyName = "AnyOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSRequestFormat), TypeInfoPropertyName = "TTSRequestFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSRequestLatency), TypeInfoPropertyName = "TTSRequestLatency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>), TypeInfoPropertyName = "AnyOfIListPronunciationDictionaryRefIListPronunciationDictionaryInline2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSStreamWithTimestampRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSStreamWithTimestampRequestFormat), TypeInfoPropertyName = "TTSStreamWithTimestampRequestFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSStreamWithTimestampRequestLatency), TypeInfoPropertyName = "TTSStreamWithTimestampRequestLatency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSTimestampAlignment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.TTSTimestampSegment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSTimestampSegment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveErrorEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveFinishEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveFinishEventReason), TypeInfoPropertyName = "TTSLiveFinishEventReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveWithTimestampAudioEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveFlushEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveStartEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveStopEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveTextEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.VoiceDesignRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.VoiceDesignCandidate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuthorEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelAudioQualityEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityType), TypeInfoPropertyName = "ModelEntityType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityTrainMode), TypeInfoPropertyName = "ModelEntityTrainMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityState), TypeInfoPropertyName = "ModelEntityState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.SampleEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.SampleEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityVisibility), TypeInfoPropertyName = "ModelEntityVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityTakedownCategory), TypeInfoPropertyName = "ModelEntityTakedownCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityPvcReleaseState), TypeInfoPropertyName = "ModelEntityPvcReleaseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelQualityEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ModelAudioQualityEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelProtectedNameError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPublishRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsRollbackRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>), TypeInfoPropertyName = "AnyOfPublicPhoneNumberPurchasePayloadPublicSipNumberImportPayload2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDisclosureClipsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAudioInfillRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAudioInfillRequestFormat), TypeInfoPropertyName = "CreateAudioInfillRequestFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>), TypeInfoPropertyName = "AnyOfBooleanCreateAsrRequestDiarize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrRequestDiarize), TypeInfoPropertyName = "CreateAsrRequestDiarize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrRequestTextFormat), TypeInfoPropertyName = "CreateAsrRequestTextFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelRequestVisibility), TypeInfoPropertyName = "CreateModelRequestVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]>), TypeInfoPropertyName = "AnyOfIListByteArrayByteArray2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>), TypeInfoPropertyName = "AnyOfIListStringString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchModelRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchModelRequestVisibility), TypeInfoPropertyName = "PatchModelRequestVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsListPublicationState), TypeInfoPropertyName = "AgentsListPublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType), TypeInfoPropertyName = "AgentsPhoneNumbersAvailableListNumberType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListTestType), TypeInfoPropertyName = "AgentsTestsListTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListStatus), TypeInfoPropertyName = "AgentsTestsRunsListStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListTestType), TypeInfoPropertyName = "AgentsTestsRunsListTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsStatus), TypeInfoPropertyName = "GetAgentCampaignsContactsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsExportStatus), TypeInfoPropertyName = "GetAgentCampaignsExportStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsOutcome), TypeInfoPropertyName = "GetAuditLogsOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrModel), TypeInfoPropertyName = "CreateAsrModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAsrRealtimeModel), TypeInfoPropertyName = "GetAsrRealtimeModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageGroupBy), TypeInfoPropertyName = "GetBillingUsageGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsModel), TypeInfoPropertyName = "CreateTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampModel), TypeInfoPropertyName = "CreateTtsStreamWithTimestampModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampModel), TypeInfoPropertyName = "GetTtsLiveWithTimestampModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelVisibility), TypeInfoPropertyName = "GetModelVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>), TypeInfoPropertyName = "AnyOfIListGetModelSourceItemGetModelSource22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelSourceItem), TypeInfoPropertyName = "GetModelSourceItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelSource2), TypeInfoPropertyName = "GetModelSource22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelSortBy), TypeInfoPropertyName = "GetModelSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletPackageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletPackageResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletPackageResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletPackageResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus), TypeInfoPropertyName = "GetWalletApiCreditResponseBalanceStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateKeyRevokeResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponseKeyType), TypeInfoPropertyName = "GetKeySelfResponseKeyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset), TypeInfoPropertyName = "GetKeySelfResponseSpendLimitReset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>), TypeInfoPropertyName = "AnyOfIncompatibleLanguagesEntityLive3SetupUnsupportedMessageErrorMessage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionDeleteResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsDeleteResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsDeleteResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsDeleteResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseStatus), TypeInfoPropertyName = "AgentsSessionsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseEndReason), TypeInfoPropertyName = "AgentsSessionsGetResponseEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseRejectionReason), TypeInfoPropertyName = "AgentsSessionsGetResponseRejectionReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseSource), TypeInfoPropertyName = "AgentsSessionsGetResponseSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseDirection), TypeInfoPropertyName = "AgentsSessionsGetResponseDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseDialStatus), TypeInfoPropertyName = "AgentsSessionsGetResponseDialStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseAnsweredBy), TypeInfoPropertyName = "AgentsSessionsGetResponseAnsweredBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionInitWebhookIgnored>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSilenceWindow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.LLMMessageUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ItemsItem), TypeInfoPropertyName = "ItemsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType), TypeInfoPropertyName = "AgentsSessionsGetResponseItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionEngineFallback>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTurn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetRecordingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetRecordingResponseStatus), TypeInfoPropertyName = "AgentsSessionsGetRecordingResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferRecordingEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetRecordingResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetRecordingResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetRecordingResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetRecordingResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetRecordingResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsEndResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListenResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListenResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListenResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListenResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListenResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListenResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsListenResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus), TypeInfoPropertyName = "AgentsSessionsRerunAnalysisResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponseStatus), TypeInfoPropertyName = "AgentsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponsePublicationState), TypeInfoPropertyName = "AgentsCreateResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentsCreateResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponseOverridesAllowedItem), TypeInfoPropertyName = "AgentsCreateResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AvatarVariant13))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponseAvatarVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType), TypeInfoPropertyName = "AgentsCreateResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponseStatus), TypeInfoPropertyName = "AgentsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponsePublicationState), TypeInfoPropertyName = "AgentsGetResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentsGetResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponseOverridesAllowedItem), TypeInfoPropertyName = "AgentsGetResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AvatarVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponseAvatarVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType), TypeInfoPropertyName = "AgentsGetResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponseStatus), TypeInfoPropertyName = "AgentsUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponsePublicationState), TypeInfoPropertyName = "AgentsUpdateResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponseOverridesAllowedItem), TypeInfoPropertyName = "AgentsUpdateResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AvatarVariant15))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponseAvatarVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType), TypeInfoPropertyName = "AgentsUpdateResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetWidgetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AvatarVariant12))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetWidgetResponseAvatarVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType), TypeInfoPropertyName = "AgentsGetWidgetResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetWidgetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetWidgetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponseStatus), TypeInfoPropertyName = "AgentsCloneResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponsePublicationState), TypeInfoPropertyName = "AgentsCloneResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentsCloneResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponseOverridesAllowedItem), TypeInfoPropertyName = "AgentsCloneResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AvatarVariant14))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponseAvatarVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType), TypeInfoPropertyName = "AgentsCloneResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigGetResponseMode), TypeInfoPropertyName = "AgentsConfigGetResponseMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigUpdateResponseMode), TypeInfoPropertyName = "AgentsConfigUpdateResponseMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponseType), TypeInfoPropertyName = "AgentsTestCustomLlmResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponseReason), TypeInfoPropertyName = "AgentsTestCustomLlmResponseReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPublishResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPublishResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPublishResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPublishResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPublishResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentVersionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsRollbackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsRollbackResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsRollbackResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsRollbackResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsVersionsRollbackResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>), TypeInfoPropertyName = "AnyOfLive3SetupUnsupportedMessageErrorMessage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsDeploymentsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentDeployment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsDeploymentsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsDeploymentsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsDeploymentsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsDeploymentsListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDataRetentionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDataRetentionResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDataRetentionResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDataRetentionResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentAgentsDataRetentionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentAgentsDataRetentionResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentAgentsDataRetentionResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentAgentsDataRetentionResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentAgentsDataRetentionResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsAttachResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsDetachResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponseStatus), TypeInfoPropertyName = "AgentsTestsBatchesCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource), TypeInfoPropertyName = "AgentsTestsBatchesCreateResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsToolsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsToolsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsToolsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsToolsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponseStatus), TypeInfoPropertyName = "AgentsTestsBatchesGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource), TypeInfoPropertyName = "AgentsTestsBatchesGetResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseStatus), TypeInfoPropertyName = "AgentsTestsBatchesUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource), TypeInfoPropertyName = "AgentsTestsBatchesUpdateResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponseStatus), TypeInfoPropertyName = "AgentsTestsBatchesCancelResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource), TypeInfoPropertyName = "AgentsTestsBatchesCancelResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeSourceSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponseRefreshFrequency), TypeInfoPropertyName = "AgentsKnowledgeSourcesCreateResponseRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponseRefreshFrequency), TypeInfoPropertyName = "AgentsKnowledgeSourcesGetResponseRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponseRefreshFrequency), TypeInfoPropertyName = "AgentsKnowledgeSourcesUpdateResponseRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency), TypeInfoPropertyName = "CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicDependentAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesListAgentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeFolder>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeFoldersDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse4))]
    internal sealed partial class SourceGenerationContextChunk1 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseToolType), TypeInfoPropertyName = "AgentsToolsCreateResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseMethod), TypeInfoPropertyName = "AgentsToolsCreateResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode), TypeInfoPropertyName = "AgentsToolsCreateResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeader>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling), TypeInfoPropertyName = "AgentsToolsCreateResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode), TypeInfoPropertyName = "AgentsToolsCreateResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseToolType), TypeInfoPropertyName = "AgentsToolsGetResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseMethod), TypeInfoPropertyName = "AgentsToolsGetResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseParameterMode), TypeInfoPropertyName = "AgentsToolsGetResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling), TypeInfoPropertyName = "AgentsToolsGetResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode), TypeInfoPropertyName = "AgentsToolsGetResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseToolType), TypeInfoPropertyName = "AgentsToolsUpdateResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseMethod), TypeInfoPropertyName = "AgentsToolsUpdateResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode), TypeInfoPropertyName = "AgentsToolsUpdateResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling), TypeInfoPropertyName = "AgentsToolsUpdateResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode), TypeInfoPropertyName = "AgentsToolsUpdateResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListAgentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListAgentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListAgentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponseTestType), TypeInfoPropertyName = "AgentsTestsCreateResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponseChannel), TypeInfoPropertyName = "AgentsTestsCreateResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponseTestType), TypeInfoPropertyName = "AgentsTestsGetResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponseChannel), TypeInfoPropertyName = "AgentsTestsGetResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponseTestType), TypeInfoPropertyName = "AgentsTestsUpdateResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponseChannel), TypeInfoPropertyName = "AgentsTestsUpdateResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsGetResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsSettingsUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicTestFolder>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsFoldersDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponseDirection), TypeInfoPropertyName = "AgentsTemplatesGetResponseDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentsTemplatesGetResponseLanguage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage), TypeInfoPropertyName = "AgentsTemplatesGetResponseLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateLocaleText>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateContent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCallsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCallsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCallsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCallsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCallsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCallsCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCallsCreateResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCallsCreateResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicWhatsAppAccountEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus), TypeInfoPropertyName = "AgentsWhatsappAccountsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus), TypeInfoPropertyName = "AgentsWhatsappAccountsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentDoNotCallResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.DoNotCallEntryEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentDoNotCallResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentDoNotCallResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentDoNotCallResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentDoNotCallResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallRemoveResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallRemoveResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallRemoveResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallRemoveResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallRemoveResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDoNotCallRemoveResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentDoNotCallResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentDisclosureClipsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentDisclosureClipEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentDisclosureClipsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentDisclosureClipsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDisclosureClipsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDisclosureClipsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDisclosureClipsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDisclosureClipsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentDisclosureClipsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentDisclosureClipsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponseVoicemailMessageOn), TypeInfoPropertyName = "CreateAgentCampaignsResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponseStatus), TypeInfoPropertyName = "CreateAgentCampaignsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponseVoicemailMessageOn), TypeInfoPropertyName = "GetAgentCampaignsResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponseStatus), TypeInfoPropertyName = "GetAgentCampaignsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponseVoicemailMessageOn), TypeInfoPropertyName = "PatchAgentCampaignsResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponseStatus), TypeInfoPropertyName = "PatchAgentCampaignsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentCampaignsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsReportResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignCallResultCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignAttemptCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignHourCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignNotAnsweredCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsReportResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsReportResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsReportResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsReportResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn), TypeInfoPropertyName = "CreateAgentCampaignsResumeResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponseStatus), TypeInfoPropertyName = "CreateAgentCampaignsResumeResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponseVoicemailMessageOn), TypeInfoPropertyName = "CreateAgentCampaignsStartResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponseStatus), TypeInfoPropertyName = "CreateAgentCampaignsStartResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponseVoicemailMessageOn), TypeInfoPropertyName = "CreateAgentCampaignsStopResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponseStatus), TypeInfoPropertyName = "CreateAgentCampaignsStopResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponseVoicemailMessageOn), TypeInfoPropertyName = "CreateAgentCampaignsPauseResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponseStatus), TypeInfoPropertyName = "CreateAgentCampaignsPauseResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignContactEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsContactsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignContactRejection>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsContactsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsContactsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsContactsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsContactsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsContactsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentCampaignsContactsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponseStatus), TypeInfoPropertyName = "GetAgentCampaignsContactsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CampaignCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsExportResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentBackgroundSoundEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsLlmModelsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicLLMModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsLlmModelsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsLlmModelsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsProvidersListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationProvider>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsProvidersListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsProvidersListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationConnection>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsAttachResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsDetachResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AuditLogV1Event>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAudioInfillResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ValidationErrorItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAsrRealtimeResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Entity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeletePronunciationDictionariesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1VersionEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeletePronunciationDictionariesVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1CompareRow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.BillingUsageDay>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponse), TypeInfoPropertyName = "GetTtsLiveWithTimestampResponse2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent), TypeInfoPropertyName = "GetTtsLiveWithTimestampResponseDiscriminatorEvent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateVoiceDesignResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.VoiceDesignCandidate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateVoiceDesignResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateVoiceDesignResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateVoiceDesignResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateVoiceDesignResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ModelEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseType), TypeInfoPropertyName = "CreateModelResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseTrainMode), TypeInfoPropertyName = "CreateModelResponseTrainMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseState), TypeInfoPropertyName = "CreateModelResponseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseVisibility), TypeInfoPropertyName = "CreateModelResponseVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseTakedownCategory), TypeInfoPropertyName = "CreateModelResponseTakedownCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponsePvcReleaseState), TypeInfoPropertyName = "CreateModelResponsePvcReleaseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.ErrorMessage, global::FishAudio.ModelProtectedNameError>), TypeInfoPropertyName = "AnyOfErrorMessageModelProtectedNameError2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseType), TypeInfoPropertyName = "GetModelResponseType2")]
    internal sealed partial class SourceGenerationContextChunk2 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseTrainMode), TypeInfoPropertyName = "GetModelResponseTrainMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseState), TypeInfoPropertyName = "GetModelResponseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseVisibility), TypeInfoPropertyName = "GetModelResponseVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseTakedownCategory), TypeInfoPropertyName = "GetModelResponseTakedownCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponsePvcReleaseState), TypeInfoPropertyName = "GetModelResponsePvcReleaseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchModelResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteModelResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionKeypadMenuOutcome?), TypeInfoPropertyName = "NullableAgentSessionKeypadMenuOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionKeypadMenuInput?), TypeInfoPropertyName = "NullableAgentSessionKeypadMenuInput2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryStatus?), TypeInfoPropertyName = "NullableAgentSessionSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryEndReason?), TypeInfoPropertyName = "NullableAgentSessionSummaryEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryRejectionReason?), TypeInfoPropertyName = "NullableAgentSessionSummaryRejectionReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummarySource?), TypeInfoPropertyName = "NullableAgentSessionSummarySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryDirection?), TypeInfoPropertyName = "NullableAgentSessionSummaryDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryDialStatus?), TypeInfoPropertyName = "NullableAgentSessionSummaryDialStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionSummaryAnsweredBy?), TypeInfoPropertyName = "NullableAgentSessionSummaryAnsweredBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAdditionalVoiceLanguage?), TypeInfoPropertyName = "NullableAgentAdditionalVoiceLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset?), TypeInfoPropertyName = "NullableAgentBackgroundSoundPayloadPreset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentDisclosurePatchMode?), TypeInfoPropertyName = "NullableAgentDisclosurePatchMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInputPatchTerminator?), TypeInfoPropertyName = "NullableAgentKeypadInputPatchTerminator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailPatchAction?), TypeInfoPropertyName = "NullableAgentOutboundVoicemailPatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengagePatchExhaustedAction?), TypeInfoPropertyName = "NullableAgentReengagePatchExhaustedAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>?), TypeInfoPropertyName = "NullableAnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchType?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnect?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchWarmConnect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchWarmBriefingType?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchWarmBriefingType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchWarmConnectedAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailurePatchAction?), TypeInfoPropertyName = "NullableAgentTransferOnFailurePatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorPatchModel?), TypeInfoPropertyName = "NullableAgentTurnDetectorPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionPatchAction?), TypeInfoPropertyName = "NullableAgentVoicemailDetectionPatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionPatchMessageMode?), TypeInfoPropertyName = "NullableAgentVoicemailDetectionPatchMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrPatchModel?), TypeInfoPropertyName = "NullablePublicAgentAsrPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchEagerness?), TypeInfoPropertyName = "NullablePublicAgentConversationPatchEagerness2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity?), TypeInfoPropertyName = "NullablePublicAgentConversationPatchInterruptionSensitivity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchHangupFarewellMode?), TypeInfoPropertyName = "NullablePublicAgentConversationPatchHangupFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackMode?), TypeInfoPropertyName = "NullablePublicAgentLLMFallbackMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackModelModel?), TypeInfoPropertyName = "NullablePublicAgentLLMFallbackModelModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMPatchModel?), TypeInfoPropertyName = "NullablePublicAgentLLMPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageMode?), TypeInfoPropertyName = "NullablePublicAgentPromptPatchFirstMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageStart?), TypeInfoPropertyName = "NullablePublicAgentPromptPatchFirstMessageStart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchSpeakingLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchTtsModel?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchEngine?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchLive3Fallback?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchLive3Fallback2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchEffect?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchEffect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode?), TypeInfoPropertyName = "NullablePublicSystemToolsPatchHangUpCallFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LanguageProblemField?), TypeInfoPropertyName = "NullableLanguageProblemField2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LanguageProblemLanguage?), TypeInfoPropertyName = "NullableLanguageProblemLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LanguageProblemBlockedBy?), TypeInfoPropertyName = "NullableLanguageProblemBlockedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.Live3SetupMismatchEntityReason?), TypeInfoPropertyName = "NullableLive3SetupMismatchEntityReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionDeleteResultOutcome?), TypeInfoPropertyName = "NullableAgentSessionDeleteResultOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisCriterionResultResult?), TypeInfoPropertyName = "NullableAgentSessionAnalysisCriterionResultResult2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisDataValueType?), TypeInfoPropertyName = "NullableAgentSessionAnalysisDataValueType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, double?, string>?), TypeInfoPropertyName = "NullableAnyOfBooleanDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisResultStatus?), TypeInfoPropertyName = "NullableAgentSessionAnalysisResultStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineFallbackReason?), TypeInfoPropertyName = "NullableAgentSessionEngineFallbackReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.AgentSessionEngineRefEngine?, string>?), TypeInfoPropertyName = "NullableAnyOfAgentSessionEngineRefEngineString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineRefEngine?), TypeInfoPropertyName = "NullableAgentSessionEngineRefEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineRefusalReason?), TypeInfoPropertyName = "NullableAgentSessionEngineRefusalReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionInitWebhookIgnoredReason?), TypeInfoPropertyName = "NullableAgentSessionInitWebhookIgnoredReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointErrorType?), TypeInfoPropertyName = "NullableAgentSessionLlmEndpointErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason?), TypeInfoPropertyName = "NullableAgentSessionLlmEndpointErrorReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmFallbackReason?), TypeInfoPropertyName = "NullableAgentSessionLlmFallbackReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionMessageItemRole?), TypeInfoPropertyName = "NullableAgentSessionMessageItemRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionToolResultItemStatus?), TypeInfoPropertyName = "NullableAgentSessionToolResultItemStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemDestinationType?), TypeInfoPropertyName = "NullableAgentSessionTransferItemDestinationType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemMode?), TypeInfoPropertyName = "NullableAgentSessionTransferItemMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemWarmConnect?), TypeInfoPropertyName = "NullableAgentSessionTransferItemWarmConnect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemOutcome?), TypeInfoPropertyName = "NullableAgentSessionTransferItemOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemDialStatus?), TypeInfoPropertyName = "NullableAgentSessionTransferItemDialStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemConsultEndReason?), TypeInfoPropertyName = "NullableAgentSessionTransferItemConsultEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferItemTransferredCallEndReason?), TypeInfoPropertyName = "NullableAgentSessionTransferItemTransferredCallEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferMessageRole?), TypeInfoPropertyName = "NullableAgentSessionTransferMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LLMMessageTokenCostCategory?), TypeInfoPropertyName = "NullableLLMMessageTokenCostCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LLMMessageUsageStatus?), TypeInfoPropertyName = "NullableLLMMessageUsageStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.LLMMessageUsageBillingMode?), TypeInfoPropertyName = "NullableLLMMessageUsageBillingMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionRecordingTrackEntityRole?), TypeInfoPropertyName = "NullableAgentSessionRecordingTrackEntityRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionRecordingTrackEntityStatus?), TypeInfoPropertyName = "NullableAgentSessionRecordingTrackEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionTransferRecordingEntityStatus?), TypeInfoPropertyName = "NullableAgentSessionTransferRecordingEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityStatus?), TypeInfoPropertyName = "NullablePublicAgentEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityPublicationState?), TypeInfoPropertyName = "NullablePublicAgentEntityPublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityOverridesAllowedItem?), TypeInfoPropertyName = "NullablePublicAgentEntityOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType?), TypeInfoPropertyName = "NullablePublicAgentEntityAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataFieldType?), TypeInfoPropertyName = "NullablePublicAgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage?), TypeInfoPropertyName = "NullablePublicAgentAnalysisSummaryPatchLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConfigPatchPayloadMode?), TypeInfoPropertyName = "NullablePublicAgentConfigPatchPayloadMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType?), TypeInfoPropertyName = "NullablePublicAgentCreatePayloadAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentCreateTemplateLanguage?), TypeInfoPropertyName = "NullablePublicAgentCreateTemplateLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?), TypeInfoPropertyName = "NullablePublicAgentVariablesPatchOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadStatus?), TypeInfoPropertyName = "NullablePublicAgentUpdatePayloadStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item?), TypeInfoPropertyName = "NullablePublicAgentUpdatePayloadOverridesAllowedVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType?), TypeInfoPropertyName = "NullablePublicAgentUpdatePayloadAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisDataFieldType?), TypeInfoPropertyName = "NullableAgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisSummaryConfigLanguage?), TypeInfoPropertyName = "NullableAgentAnalysisSummaryConfigLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundConfigPreset?), TypeInfoPropertyName = "NullableAgentBackgroundSoundConfigPreset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigEagerness?), TypeInfoPropertyName = "NullableAgentConversationConfigEagerness2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigInterruptionSensitivity?), TypeInfoPropertyName = "NullableAgentConversationConfigInterruptionSensitivity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigHangupFarewellMode?), TypeInfoPropertyName = "NullableAgentConversationConfigHangupFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentDisclosureConfigMode?), TypeInfoPropertyName = "NullableAgentDisclosureConfigMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode?), TypeInfoPropertyName = "NullableAgentIntegrationPreToolSpeechMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInputTerminator?), TypeInfoPropertyName = "NullableAgentKeypadInputTerminator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMConfigRedactedModel?), TypeInfoPropertyName = "NullableAgentLLMConfigRedactedModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackModelRedactedModel?), TypeInfoPropertyName = "NullableAgentLLMFallbackModelRedactedModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackRedactedMode?), TypeInfoPropertyName = "NullableAgentLLMFallbackRedactedMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailConfigAction?), TypeInfoPropertyName = "NullableAgentOutboundVoicemailConfigAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentPromptConfigViewFirstMessageMode?), TypeInfoPropertyName = "NullableAgentPromptConfigViewFirstMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentPromptConfigViewFirstMessageStart?), TypeInfoPropertyName = "NullableAgentPromptConfigViewFirstMessageStart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengageConfigExhaustedAction?), TypeInfoPropertyName = "NullableAgentReengageConfigExhaustedAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode?), TypeInfoPropertyName = "NullableAgentSystemToolsConfigHangUpCallFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationType?), TypeInfoPropertyName = "NullableAgentTransferDestinationType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationWarmConnect?), TypeInfoPropertyName = "NullableAgentTransferDestinationWarmConnect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationWarmBriefingType?), TypeInfoPropertyName = "NullableAgentTransferDestinationWarmBriefingType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationWarmConnectedAnnouncementMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationWarmConnectedAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailureAction?), TypeInfoPropertyName = "NullableAgentTransferOnFailureAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorModel?), TypeInfoPropertyName = "NullableAgentTurnDetectorModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVariablesConfigOnMissing?), TypeInfoPropertyName = "NullableAgentVariablesConfigOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionConfigAction?), TypeInfoPropertyName = "NullableAgentVoicemailDetectionConfigAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVoicemailDetectionConfigMessageMode?), TypeInfoPropertyName = "NullableAgentVoicemailDetectionConfigMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrConfigModel?), TypeInfoPropertyName = "NullablePublicAgentAsrConfigModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigSpeakingLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigEngine?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigLive3Fallback?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigLive3Fallback2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigEffect?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigEffect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConfigEntityMode?), TypeInfoPropertyName = "NullablePublicAgentConfigEntityMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDeploymentAction?), TypeInfoPropertyName = "NullablePublicAgentDeploymentAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDeploymentSource?), TypeInfoPropertyName = "NullablePublicAgentDeploymentSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestAssertionResultKind?), TypeInfoPropertyName = "NullableAgentTestAssertionResultKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestAssertionResultToolType?), TypeInfoPropertyName = "NullableAgentTestAssertionResultToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestConditionResultResult?), TypeInfoPropertyName = "NullableAgentTestConditionResultResult2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestJudgeReasoningLevel?), TypeInfoPropertyName = "NullableAgentTestJudgeReasoningLevel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestMockGapToolType?), TypeInfoPropertyName = "NullableAgentTestMockGapToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestMockGapSource?), TypeInfoPropertyName = "NullableAgentTestMockGapSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolCallRecordMockSource?), TypeInfoPropertyName = "NullableAgentTestToolCallRecordMockSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestTranscriptMessageRole?), TypeInfoPropertyName = "NullableAgentTestTranscriptMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRunTestType?), TypeInfoPropertyName = "NullablePublicAgentTestBatchRunTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRunStatus?), TypeInfoPropertyName = "NullablePublicAgentTestBatchRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRunChannel?), TypeInfoPropertyName = "NullablePublicAgentTestBatchRunChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchRunEndedBy?), TypeInfoPropertyName = "NullablePublicAgentTestBatchRunEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunLLMChargeParticipant?), TypeInfoPropertyName = "NullablePublicAgentTestRunLLMChargeParticipant2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestToolType?), TypeInfoPropertyName = "NullablePublicAgentTestToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestToolChannel?), TypeInfoPropertyName = "NullablePublicAgentTestToolChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchSummaryStatus?), TypeInfoPropertyName = "NullablePublicAgentTestBatchSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchSummaryTriggerSource?), TypeInfoPropertyName = "NullablePublicAgentTestBatchSummaryTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicKnowledgeSourceSummaryRefreshFrequency?), TypeInfoPropertyName = "NullablePublicKnowledgeSourceSummaryRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummaryToolType?), TypeInfoPropertyName = "NullablePublicAgentToolSummaryToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummaryMethod?), TypeInfoPropertyName = "NullablePublicAgentToolSummaryMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentToolPreToolSpeechMode?), TypeInfoPropertyName = "NullableAgentToolPreToolSpeechMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookHeaderPayloadKind?), TypeInfoPropertyName = "NullableAgentWebhookHeaderPayloadKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderKind?), TypeInfoPropertyName = "NullablePublicToolHeaderKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode?), TypeInfoPropertyName = "NullablePublicAgentToolUpdatePayloadParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod?), TypeInfoPropertyName = "NullablePublicAgentToolUpdatePayloadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling?), TypeInfoPropertyName = "NullablePublicAgentToolUpdatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode?), TypeInfoPropertyName = "NullablePublicAgentToolUpdatePayloadExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderInputKind?), TypeInfoPropertyName = "NullablePublicToolHeaderInputKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestSummaryTestType?), TypeInfoPropertyName = "NullablePublicAgentTestSummaryTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestMessagePayloadRole?), TypeInfoPropertyName = "NullableAgentTestMessagePayloadRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestParamMatcherType?), TypeInfoPropertyName = "NullableAgentTestParamMatcherType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestReferencedToolType?), TypeInfoPropertyName = "NullableAgentTestReferencedToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSimulationAssertionsEndedBy?), TypeInfoPropertyName = "NullableAgentTestSimulationAssertionsEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSimulationConfigChannel?), TypeInfoPropertyName = "NullableAgentTestSimulationConfigChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolMocksStrategy?), TypeInfoPropertyName = "NullableAgentTestToolMocksStrategy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolMocksFallback?), TypeInfoPropertyName = "NullableAgentTestToolMocksFallback2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestToolParameterType?), TypeInfoPropertyName = "NullableAgentTestToolParameterType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestCreatePayloadTestType?), TypeInfoPropertyName = "NullablePublicAgentTestCreatePayloadTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestCreatePayloadChannel?), TypeInfoPropertyName = "NullablePublicAgentTestCreatePayloadChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestMessageRole?), TypeInfoPropertyName = "NullablePublicAgentTestMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestUpdatePayloadTestType?), TypeInfoPropertyName = "NullablePublicAgentTestUpdatePayloadTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestUpdatePayloadChannel?), TypeInfoPropertyName = "NullablePublicAgentTestUpdatePayloadChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunSummaryTestType?), TypeInfoPropertyName = "NullablePublicAgentTestRunSummaryTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunSummaryStatus?), TypeInfoPropertyName = "NullablePublicAgentTestRunSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunTestType?), TypeInfoPropertyName = "NullablePublicAgentTestRunTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunStatus?), TypeInfoPropertyName = "NullablePublicAgentTestRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunChannel?), TypeInfoPropertyName = "NullablePublicAgentTestRunChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunEndedBy?), TypeInfoPropertyName = "NullablePublicAgentTestRunEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestSnapshotTestType?), TypeInfoPropertyName = "NullablePublicAgentTestSnapshotTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestSnapshotChannel?), TypeInfoPropertyName = "NullablePublicAgentTestSnapshotChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateSummaryDirection?), TypeInfoPropertyName = "NullablePublicAgentTemplateSummaryDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage?), TypeInfoPropertyName = "NullablePublicAgentTemplateSummaryLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicTemplateConfigMode?), TypeInfoPropertyName = "NullablePublicTemplateConfigMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityProvider?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatus?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport?), TypeInfoPropertyName = "NullablePublicSipNumberImportPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId?), TypeInfoPropertyName = "NullablePublicPhoneNumberUpdatePayloadTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport?), TypeInfoPropertyName = "NullablePublicSipNumberConfigPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus?), TypeInfoPropertyName = "NullablePublicWhatsAppAccountEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DoNotCallEntryEntitySource?), TypeInfoPropertyName = "NullableDoNotCallEntryEntitySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CallingHoursContactTimezone?), TypeInfoPropertyName = "NullableCallingHoursContactTimezone2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CallingWindowDay?), TypeInfoPropertyName = "NullableCallingWindowDay2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignEntityVoicemailMessageOn?), TypeInfoPropertyName = "NullableCampaignEntityVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignEntityStatus?), TypeInfoPropertyName = "NullableCampaignEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignNextCallReason?), TypeInfoPropertyName = "NullableCampaignNextCallReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignCreatePayloadVoicemailMessageOn?), TypeInfoPropertyName = "NullableCampaignCreatePayloadVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn?), TypeInfoPropertyName = "NullableCampaignUpdatePayloadVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignCallResultCountResult?), TypeInfoPropertyName = "NullableCampaignCallResultCountResult2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignNotAnsweredCountStatus?), TypeInfoPropertyName = "NullableCampaignNotAnsweredCountStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CampaignContactEntityStatus?), TypeInfoPropertyName = "NullableCampaignContactEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMModelId?), TypeInfoPropertyName = "NullablePublicLLMModelId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel?), TypeInfoPropertyName = "NullablePublicLLMTestJudgeLevelLevel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationOptionEntityKind?), TypeInfoPropertyName = "NullableIntegrationOptionEntityKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, string>?), TypeInfoPropertyName = "NullableAnyOfBooleanString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationProviderToolEntityRisk?), TypeInfoPropertyName = "NullableIntegrationProviderToolEntityRisk2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnectionStatus?), TypeInfoPropertyName = "NullablePublicIntegrationConnectionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1ActorType?), TypeInfoPropertyName = "NullableAuditLogV1ActorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1EventOutcome?), TypeInfoPropertyName = "NullableAuditLogV1EventOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ValidationErrorItemIn?), TypeInfoPropertyName = "NullableValidationErrorItemIn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRRealtimeClientMessageType?), TypeInfoPropertyName = "NullableASRRealtimeClientMessageType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryItemPayloadType?), TypeInfoPropertyName = "NullablePronunciationDictionaryItemPayloadType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1ItemType?), TypeInfoPropertyName = "NullablePronunciationDictionaryV1ItemType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowType?), TypeInfoPropertyName = "NullablePronunciationDictionaryV1CompareRowType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowStatus?), TypeInfoPropertyName = "NullablePronunciationDictionaryV1CompareRowStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowBaseType?), TypeInfoPropertyName = "NullablePronunciationDictionaryV1CompareRowBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.BillingUsageDaySource?), TypeInfoPropertyName = "NullableBillingUsageDaySource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.BillingUsageItemPricing?), TypeInfoPropertyName = "NullableBillingUsageItemPricing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationItemType?), TypeInfoPropertyName = "NullablePronunciationItemType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>?), TypeInfoPropertyName = "NullableAnyOfIListReferenceAudioIListIListReferenceAudio2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, global::System.Collections.Generic.IList<string>>?), TypeInfoPropertyName = "NullableAnyOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSRequestFormat?), TypeInfoPropertyName = "NullableTTSRequestFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSRequestLatency?), TypeInfoPropertyName = "NullableTTSRequestLatency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>?), TypeInfoPropertyName = "NullableAnyOfIListPronunciationDictionaryRefIListPronunciationDictionaryInline2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSStreamWithTimestampRequestFormat?), TypeInfoPropertyName = "NullableTTSStreamWithTimestampRequestFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSStreamWithTimestampRequestLatency?), TypeInfoPropertyName = "NullableTTSStreamWithTimestampRequestLatency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.TTSLiveFinishEventReason?), TypeInfoPropertyName = "NullableTTSLiveFinishEventReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityType?), TypeInfoPropertyName = "NullableModelEntityType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityTrainMode?), TypeInfoPropertyName = "NullableModelEntityTrainMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityState?), TypeInfoPropertyName = "NullableModelEntityState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityVisibility?), TypeInfoPropertyName = "NullableModelEntityVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityTakedownCategory?), TypeInfoPropertyName = "NullableModelEntityTakedownCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ModelEntityPvcReleaseState?), TypeInfoPropertyName = "NullableModelEntityPvcReleaseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>?), TypeInfoPropertyName = "NullableAnyOfPublicPhoneNumberPurchasePayloadPublicSipNumberImportPayload2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAudioInfillRequestFormat?), TypeInfoPropertyName = "NullableCreateAudioInfillRequestFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>?), TypeInfoPropertyName = "NullableAnyOfBooleanCreateAsrRequestDiarize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrRequestDiarize?), TypeInfoPropertyName = "NullableCreateAsrRequestDiarize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrRequestTextFormat?), TypeInfoPropertyName = "NullableCreateAsrRequestTextFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelRequestVisibility?), TypeInfoPropertyName = "NullableCreateModelRequestVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]>?), TypeInfoPropertyName = "NullableAnyOfIListByteArrayByteArray2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>?), TypeInfoPropertyName = "NullableAnyOfIListStringString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchModelRequestVisibility?), TypeInfoPropertyName = "NullablePatchModelRequestVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsListPublicationState?), TypeInfoPropertyName = "NullableAgentsListPublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersAvailableListNumberType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListTestType?), TypeInfoPropertyName = "NullableAgentsTestsListTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListStatus?), TypeInfoPropertyName = "NullableAgentsTestsRunsListStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListTestType?), TypeInfoPropertyName = "NullableAgentsTestsRunsListTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsStatus?), TypeInfoPropertyName = "NullableGetAgentCampaignsContactsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsExportStatus?), TypeInfoPropertyName = "NullableGetAgentCampaignsExportStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsOutcome?), TypeInfoPropertyName = "NullableGetAuditLogsOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrModel?), TypeInfoPropertyName = "NullableCreateAsrModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAsrRealtimeModel?), TypeInfoPropertyName = "NullableGetAsrRealtimeModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetBillingUsageGroupBy?), TypeInfoPropertyName = "NullableGetBillingUsageGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsModel?), TypeInfoPropertyName = "NullableCreateTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampModel?), TypeInfoPropertyName = "NullableCreateTtsStreamWithTimestampModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampModel?), TypeInfoPropertyName = "NullableGetTtsLiveWithTimestampModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelVisibility?), TypeInfoPropertyName = "NullableGetModelVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>?), TypeInfoPropertyName = "NullableAnyOfIListGetModelSourceItemGetModelSource22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelSourceItem?), TypeInfoPropertyName = "NullableGetModelSourceItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelSource2?), TypeInfoPropertyName = "NullableGetModelSource22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelSortBy?), TypeInfoPropertyName = "NullableGetModelSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus?), TypeInfoPropertyName = "NullableGetWalletApiCreditResponseBalanceStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponseKeyType?), TypeInfoPropertyName = "NullableGetKeySelfResponseKeyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset?), TypeInfoPropertyName = "NullableGetKeySelfResponseSpendLimitReset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>?), TypeInfoPropertyName = "NullableAnyOfIncompatibleLanguagesEntityLive3SetupUnsupportedMessageErrorMessage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsSessionsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseEndReason?), TypeInfoPropertyName = "NullableAgentsSessionsGetResponseEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseRejectionReason?), TypeInfoPropertyName = "NullableAgentsSessionsGetResponseRejectionReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseSource?), TypeInfoPropertyName = "NullableAgentsSessionsGetResponseSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseDirection?), TypeInfoPropertyName = "NullableAgentsSessionsGetResponseDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseDialStatus?), TypeInfoPropertyName = "NullableAgentsSessionsGetResponseDialStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseAnsweredBy?), TypeInfoPropertyName = "NullableAgentsSessionsGetResponseAnsweredBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ItemsItem?), TypeInfoPropertyName = "NullableItemsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType?), TypeInfoPropertyName = "NullableAgentsSessionsGetResponseItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsGetRecordingResponseStatus?), TypeInfoPropertyName = "NullableAgentsSessionsGetRecordingResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus?), TypeInfoPropertyName = "NullableAgentsSessionsRerunAnalysisResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponsePublicationState?), TypeInfoPropertyName = "NullableAgentsCreateResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponseOverridesAllowedItem?), TypeInfoPropertyName = "NullableAgentsCreateResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType?), TypeInfoPropertyName = "NullableAgentsCreateResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponsePublicationState?), TypeInfoPropertyName = "NullableAgentsGetResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponseOverridesAllowedItem?), TypeInfoPropertyName = "NullableAgentsGetResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType?), TypeInfoPropertyName = "NullableAgentsGetResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponseStatus?), TypeInfoPropertyName = "NullableAgentsUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponsePublicationState?), TypeInfoPropertyName = "NullableAgentsUpdateResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponseOverridesAllowedItem?), TypeInfoPropertyName = "NullableAgentsUpdateResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType?), TypeInfoPropertyName = "NullableAgentsUpdateResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType?), TypeInfoPropertyName = "NullableAgentsGetWidgetResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponseStatus?), TypeInfoPropertyName = "NullableAgentsCloneResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponsePublicationState?), TypeInfoPropertyName = "NullableAgentsCloneResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponseOverridesAllowedItem?), TypeInfoPropertyName = "NullableAgentsCloneResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType?), TypeInfoPropertyName = "NullableAgentsCloneResponseAvatarVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigGetResponseMode?), TypeInfoPropertyName = "NullableAgentsConfigGetResponseMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsConfigUpdateResponseMode?), TypeInfoPropertyName = "NullableAgentsConfigUpdateResponseMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponseType?), TypeInfoPropertyName = "NullableAgentsTestCustomLlmResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestCustomLlmResponseReason?), TypeInfoPropertyName = "NullableAgentsTestCustomLlmResponseReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>?), TypeInfoPropertyName = "NullableAnyOfLive3SetupUnsupportedMessageErrorMessage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsTestsBatchesCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource?), TypeInfoPropertyName = "NullableAgentsTestsBatchesCreateResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsTestsBatchesGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource?), TypeInfoPropertyName = "NullableAgentsTestsBatchesGetResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseStatus?), TypeInfoPropertyName = "NullableAgentsTestsBatchesUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource?), TypeInfoPropertyName = "NullableAgentsTestsBatchesUpdateResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponseStatus?), TypeInfoPropertyName = "NullableAgentsTestsBatchesCancelResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource?), TypeInfoPropertyName = "NullableAgentsTestsBatchesCancelResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponseRefreshFrequency?), TypeInfoPropertyName = "NullableAgentsKnowledgeSourcesCreateResponseRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponseRefreshFrequency?), TypeInfoPropertyName = "NullableAgentsKnowledgeSourcesGetResponseRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponseRefreshFrequency?), TypeInfoPropertyName = "NullableAgentsKnowledgeSourcesUpdateResponseRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency?), TypeInfoPropertyName = "NullableCreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseToolType?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseMethod?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseToolType?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseMethod?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseParameterMode?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseToolType?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseMethod?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponseTestType?), TypeInfoPropertyName = "NullableAgentsTestsCreateResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponseChannel?), TypeInfoPropertyName = "NullableAgentsTestsCreateResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponseTestType?), TypeInfoPropertyName = "NullableAgentsTestsGetResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponseChannel?), TypeInfoPropertyName = "NullableAgentsTestsGetResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponseTestType?), TypeInfoPropertyName = "NullableAgentsTestsUpdateResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponseChannel?), TypeInfoPropertyName = "NullableAgentsTestsUpdateResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponseDirection?), TypeInfoPropertyName = "NullableAgentsTemplatesGetResponseDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage?), TypeInfoPropertyName = "NullableAgentsTemplatesGetResponseLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsWhatsappAccountsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsWhatsappAccountsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponseVoicemailMessageOn?), TypeInfoPropertyName = "NullableCreateAgentCampaignsResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentCampaignsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponseVoicemailMessageOn?), TypeInfoPropertyName = "NullableGetAgentCampaignsResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsResponseStatus?), TypeInfoPropertyName = "NullableGetAgentCampaignsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponseVoicemailMessageOn?), TypeInfoPropertyName = "NullablePatchAgentCampaignsResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentCampaignsResponseStatus?), TypeInfoPropertyName = "NullablePatchAgentCampaignsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn?), TypeInfoPropertyName = "NullableCreateAgentCampaignsResumeResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsResumeResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentCampaignsResumeResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponseVoicemailMessageOn?), TypeInfoPropertyName = "NullableCreateAgentCampaignsStartResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStartResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentCampaignsStartResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponseVoicemailMessageOn?), TypeInfoPropertyName = "NullableCreateAgentCampaignsStopResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsStopResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentCampaignsStopResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponseVoicemailMessageOn?), TypeInfoPropertyName = "NullableCreateAgentCampaignsPauseResponseVoicemailMessageOn2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentCampaignsPauseResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentCampaignsPauseResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsResponseStatus?), TypeInfoPropertyName = "NullableGetAgentCampaignsContactsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsAttachResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsUpdateCredentialsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponse?), TypeInfoPropertyName = "NullableGetTtsLiveWithTimestampResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent?), TypeInfoPropertyName = "NullableGetTtsLiveWithTimestampResponseDiscriminatorEvent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseType?), TypeInfoPropertyName = "NullableCreateModelResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseTrainMode?), TypeInfoPropertyName = "NullableCreateModelResponseTrainMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseState?), TypeInfoPropertyName = "NullableCreateModelResponseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseVisibility?), TypeInfoPropertyName = "NullableCreateModelResponseVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseTakedownCategory?), TypeInfoPropertyName = "NullableCreateModelResponseTakedownCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponsePvcReleaseState?), TypeInfoPropertyName = "NullableCreateModelResponsePvcReleaseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.ErrorMessage, global::FishAudio.ModelProtectedNameError>?), TypeInfoPropertyName = "NullableAnyOfErrorMessageModelProtectedNameError2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseType?), TypeInfoPropertyName = "NullableGetModelResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseTrainMode?), TypeInfoPropertyName = "NullableGetModelResponseTrainMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseState?), TypeInfoPropertyName = "NullableGetModelResponseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseVisibility?), TypeInfoPropertyName = "NullableGetModelResponseVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseTakedownCategory?), TypeInfoPropertyName = "NullableGetModelResponseTakedownCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponsePvcReleaseState?), TypeInfoPropertyName = "NullableGetModelResponsePvcReleaseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOptionPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentReengageStepPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestinationPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentLLMFallbackModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentAdditionalVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.LanguageProblem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.Live3SetupMismatchEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisDataValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisCriterionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.LLMMessageTokenCost>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionRecordingTrackEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntityOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicPostCallWebhookPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestination>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOption>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentLLMFallbackModelRedacted>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentReengageStep>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentKnowledgeSourceSnapshot>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentIntegration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicPostCallWebhook>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestTranscriptMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestAssertionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestConditionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmEndpointError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmFallback>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestMockGap>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunLLMCharge>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestToolChannel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentWebhookArgumentPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentWebhookHeaderPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentWebhookMockResponsePayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicToolHeaderInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallAssertion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestReferencedTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestSuccessCondition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolMock>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestMessagePayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolParameter>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummaryLanguage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTemplateTest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicPhoneNumberEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CallingWindow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.DateTime>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CallingWindowDay>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignRetry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignOutcome>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignFunnel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignOutcomeInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignFunnelInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignOutcomeCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignFunnelCounts>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignContactInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicLLMTestJudgeLevel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationCredentialFieldEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationCredentialFormEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionChoiceEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationProviderToolEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationConnectionUsedByAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ASRSegment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ASRSpeakerTurn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryItemPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.BillingUsageItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::FishAudio.ReferenceAudio>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, global::System.Collections.Generic.List<string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryInline>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryRef>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryInline>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.TTSTimestampSegment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.SampleEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ModelAudioQualityEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.List<byte[]>, byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.List<string>, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.List<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.GetModelSourceItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionDeleteResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionInitWebhookIgnored>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionSilenceWindow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.LLMMessageUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionEngineFallback>))]
    internal sealed partial class SourceGenerationContextChunk3 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTurn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferRecordingEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentsCreateResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentsGetResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentsCloneResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentVersionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentDeployment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeSourceSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicDependentAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeFolder>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicToolHeader>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicTestFolder>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentsTemplatesGetResponseLanguage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicWhatsAppAccountEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.DoNotCallEntryEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentDisclosureClipEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignCallResultCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignAttemptCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignHourCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignNotAnsweredCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignContactEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignContactRejection>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignCall>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentBackgroundSoundEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicLLMModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationProvider>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationConnection>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AuditLogV1Event>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ValidationErrorItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Entity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1VersionEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1CompareRow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.BillingUsageDay>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.VoiceDesignCandidate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ModelEntity>))]
    internal sealed partial class SourceGenerationContextChunk4 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static SourceGenerationContext Default { get; } = new(DefaultOptions);

        private SourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

                internal static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::FishAudio.JsonConverters.AvatarVariant16JsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AvatarVariant17JsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AvatarVariant18JsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.ItemsItemJsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AvatarVariant13JsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AvatarVariant1JsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AvatarVariant15JsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AvatarVariant12JsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AvatarVariant14JsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.GetTtsLiveWithTimestampResponseJsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, double?, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.AgentSessionEngineRefEngine?, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, double?, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, global::FishAudio.CreateAsrRequestDiarize?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, global::FishAudio.CreateAsrRequestDiarize?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.IncompatibleLanguagesEntity, global::FishAudio.Live3SetupUnsupportedMessage, global::FishAudio.ErrorMessage>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, double?, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.ErrorMessage, global::FishAudio.ModelProtectedNameError>());
            options.Converters.Add(new global::FishAudio.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::FishAudio.AgentSessionKeypadMenuOutcome)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionKeypadMenuOutcome?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionKeypadMenuInput)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionKeypadMenuInput?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryEndReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryEndReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryRejectionReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryRejectionReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummarySource)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummarySource?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryDirection)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryDirection?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryDialStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryDialStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryAnsweredBy)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionSummaryAnsweredBy?)

                    || typeToConvert == typeof(global::FishAudio.AgentAdditionalVoiceLanguage)

                    || typeToConvert == typeof(global::FishAudio.AgentAdditionalVoiceLanguage?)

                    || typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset)

                    || typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset?)

                    || typeToConvert == typeof(global::FishAudio.AgentDisclosurePatchMode)

                    || typeToConvert == typeof(global::FishAudio.AgentDisclosurePatchMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentKeypadInputPatchTerminator)

                    || typeToConvert == typeof(global::FishAudio.AgentKeypadInputPatchTerminator?)

                    || typeToConvert == typeof(global::FishAudio.AgentOutboundVoicemailPatchAction)

                    || typeToConvert == typeof(global::FishAudio.AgentOutboundVoicemailPatchAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentReengagePatchExhaustedAction)

                    || typeToConvert == typeof(global::FishAudio.AgentReengagePatchExhaustedAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchType)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchMode)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnect)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnect?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmBriefingType)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmBriefingType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferOnFailurePatchAction)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferOnFailurePatchAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentTurnDetectorPatchModel)

                    || typeToConvert == typeof(global::FishAudio.AgentTurnDetectorPatchModel?)

                    || typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionPatchAction)

                    || typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionPatchAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionPatchMessageMode)

                    || typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionPatchMessageMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAsrPatchModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAsrPatchModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchEagerness)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchEagerness?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchHangupFarewellMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchHangupFarewellMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentLLMFallbackMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentLLMFallbackMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentLLMFallbackModelModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentLLMFallbackModelModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentLLMPatchModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentLLMPatchModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageStart)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageStart?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchTtsModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchTtsModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEngine)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEngine?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchLive3Fallback)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchLive3Fallback?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEffect)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEffect?)

                    || typeToConvert == typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode)

                    || typeToConvert == typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode?)

                    || typeToConvert == typeof(global::FishAudio.LanguageProblemField)

                    || typeToConvert == typeof(global::FishAudio.LanguageProblemField?)

                    || typeToConvert == typeof(global::FishAudio.LanguageProblemLanguage)

                    || typeToConvert == typeof(global::FishAudio.LanguageProblemLanguage?)

                    || typeToConvert == typeof(global::FishAudio.LanguageProblemBlockedBy)

                    || typeToConvert == typeof(global::FishAudio.LanguageProblemBlockedBy?)

                    || typeToConvert == typeof(global::FishAudio.Live3SetupMismatchEntityReason)

                    || typeToConvert == typeof(global::FishAudio.Live3SetupMismatchEntityReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionDeleteResultOutcome)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionDeleteResultOutcome?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisCriterionResultResult)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisCriterionResultResult?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisDataValueType)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisDataValueType?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisResultStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisResultStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionEngineFallbackReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionEngineFallbackReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionEngineRefEngine)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionEngineRefEngine?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionEngineRefusalReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionEngineRefusalReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionInitWebhookIgnoredReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionInitWebhookIgnoredReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorType)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmFallbackReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmFallbackReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionMessageItemRole)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionMessageItemRole?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionToolResultItemStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionToolResultItemStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemDestinationType)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemDestinationType?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemMode)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemWarmConnect)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemWarmConnect?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemOutcome)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemOutcome?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemDialStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemDialStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemConsultEndReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemConsultEndReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemTransferredCallEndReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemTransferredCallEndReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferMessageRole)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferMessageRole?)

                    || typeToConvert == typeof(global::FishAudio.LLMMessageTokenCostCategory)

                    || typeToConvert == typeof(global::FishAudio.LLMMessageTokenCostCategory?)

                    || typeToConvert == typeof(global::FishAudio.LLMMessageUsageStatus)

                    || typeToConvert == typeof(global::FishAudio.LLMMessageUsageStatus?)

                    || typeToConvert == typeof(global::FishAudio.LLMMessageUsageBillingMode)

                    || typeToConvert == typeof(global::FishAudio.LLMMessageUsageBillingMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionRecordingTrackEntityRole)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionRecordingTrackEntityRole?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionRecordingTrackEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionRecordingTrackEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferRecordingEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionTransferRecordingEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentEntityPublicationState)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentEntityPublicationState?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentEntityOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentEntityOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisDataFieldType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisDataFieldType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConfigPatchPayloadMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConfigPatchPayloadMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentCreateTemplateLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentCreateTemplateLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentAnalysisDataFieldType)

                    || typeToConvert == typeof(global::FishAudio.AgentAnalysisDataFieldType?)

                    || typeToConvert == typeof(global::FishAudio.AgentAnalysisSummaryConfigLanguage)

                    || typeToConvert == typeof(global::FishAudio.AgentAnalysisSummaryConfigLanguage?)

                    || typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundConfigPreset)

                    || typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundConfigPreset?)

                    || typeToConvert == typeof(global::FishAudio.AgentConversationConfigEagerness)

                    || typeToConvert == typeof(global::FishAudio.AgentConversationConfigEagerness?)

                    || typeToConvert == typeof(global::FishAudio.AgentConversationConfigInterruptionSensitivity)

                    || typeToConvert == typeof(global::FishAudio.AgentConversationConfigInterruptionSensitivity?)

                    || typeToConvert == typeof(global::FishAudio.AgentConversationConfigHangupFarewellMode)

                    || typeToConvert == typeof(global::FishAudio.AgentConversationConfigHangupFarewellMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentDisclosureConfigMode)

                    || typeToConvert == typeof(global::FishAudio.AgentDisclosureConfigMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode)

                    || typeToConvert == typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentKeypadInputTerminator)

                    || typeToConvert == typeof(global::FishAudio.AgentKeypadInputTerminator?)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMConfigRedactedModel)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMConfigRedactedModel?)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMFallbackModelRedactedModel)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMFallbackModelRedactedModel?)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMFallbackRedactedMode)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMFallbackRedactedMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentOutboundVoicemailConfigAction)

                    || typeToConvert == typeof(global::FishAudio.AgentOutboundVoicemailConfigAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentPromptConfigViewFirstMessageMode)

                    || typeToConvert == typeof(global::FishAudio.AgentPromptConfigViewFirstMessageMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentPromptConfigViewFirstMessageStart)

                    || typeToConvert == typeof(global::FishAudio.AgentPromptConfigViewFirstMessageStart?)

                    || typeToConvert == typeof(global::FishAudio.AgentReengageConfigExhaustedAction)

                    || typeToConvert == typeof(global::FishAudio.AgentReengageConfigExhaustedAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode)

                    || typeToConvert == typeof(global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationType)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationMode)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmConnect)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmConnect?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmBriefingType)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmBriefingType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmConnectedAnnouncementMode)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmConnectedAnnouncementMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferOnFailureAction)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferOnFailureAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentTurnDetectorModel)

                    || typeToConvert == typeof(global::FishAudio.AgentTurnDetectorModel?)

                    || typeToConvert == typeof(global::FishAudio.AgentVariablesConfigOnMissing)

                    || typeToConvert == typeof(global::FishAudio.AgentVariablesConfigOnMissing?)

                    || typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionConfigAction)

                    || typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionConfigAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionConfigMessageMode)

                    || typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionConfigMessageMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAsrConfigModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAsrConfigModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEngine)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEngine?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigLive3Fallback)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigLive3Fallback?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEffect)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEffect?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConfigEntityMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentConfigEntityMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentDeploymentAction)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentDeploymentAction?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentDeploymentSource)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentDeploymentSource?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestAssertionResultKind)

                    || typeToConvert == typeof(global::FishAudio.AgentTestAssertionResultKind?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestAssertionResultToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentTestAssertionResultToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestConditionResultResult)

                    || typeToConvert == typeof(global::FishAudio.AgentTestConditionResultResult?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestJudgeReasoningLevel)

                    || typeToConvert == typeof(global::FishAudio.AgentTestJudgeReasoningLevel?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestMockGapToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentTestMockGapToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestMockGapSource)

                    || typeToConvert == typeof(global::FishAudio.AgentTestMockGapSource?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestToolCallRecordMockSource)

                    || typeToConvert == typeof(global::FishAudio.AgentTestToolCallRecordMockSource?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestTranscriptMessageRole)

                    || typeToConvert == typeof(global::FishAudio.AgentTestTranscriptMessageRole?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunTestType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunTestType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunChannel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunChannel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunEndedBy)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunEndedBy?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunLLMChargeParticipant)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunLLMChargeParticipant?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestToolType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestToolType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestToolChannel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestToolChannel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchSummaryStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchSummaryStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchSummaryTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchSummaryTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.PublicKnowledgeSourceSummaryRefreshFrequency)

                    || typeToConvert == typeof(global::FishAudio.PublicKnowledgeSourceSummaryRefreshFrequency?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryToolType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryToolType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryMethod)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryMethod?)

                    || typeToConvert == typeof(global::FishAudio.AgentToolPreToolSpeechMode)

                    || typeToConvert == typeof(global::FishAudio.AgentToolPreToolSpeechMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentWebhookHeaderPayloadKind)

                    || typeToConvert == typeof(global::FishAudio.AgentWebhookHeaderPayloadKind?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicToolHeaderKind)

                    || typeToConvert == typeof(global::FishAudio.PublicToolHeaderKind?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicToolHeaderInputKind)

                    || typeToConvert == typeof(global::FishAudio.PublicToolHeaderInputKind?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestSummaryTestType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestSummaryTestType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestMessagePayloadRole)

                    || typeToConvert == typeof(global::FishAudio.AgentTestMessagePayloadRole?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestParamMatcherType)

                    || typeToConvert == typeof(global::FishAudio.AgentTestParamMatcherType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestReferencedToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentTestReferencedToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestSimulationAssertionsEndedBy)

                    || typeToConvert == typeof(global::FishAudio.AgentTestSimulationAssertionsEndedBy?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestSimulationConfigChannel)

                    || typeToConvert == typeof(global::FishAudio.AgentTestSimulationConfigChannel?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestToolMocksStrategy)

                    || typeToConvert == typeof(global::FishAudio.AgentTestToolMocksStrategy?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestToolMocksFallback)

                    || typeToConvert == typeof(global::FishAudio.AgentTestToolMocksFallback?)

                    || typeToConvert == typeof(global::FishAudio.AgentTestToolParameterType)

                    || typeToConvert == typeof(global::FishAudio.AgentTestToolParameterType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestCreatePayloadTestType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestCreatePayloadTestType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestCreatePayloadChannel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestCreatePayloadChannel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestMessageRole)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestMessageRole?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestUpdatePayloadTestType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestUpdatePayloadTestType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestUpdatePayloadChannel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestUpdatePayloadChannel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunSummaryTestType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunSummaryTestType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunSummaryStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunSummaryStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunTestType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunTestType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunChannel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunChannel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunEndedBy)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunEndedBy?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestSnapshotTestType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestSnapshotTestType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestSnapshotChannel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestSnapshotChannel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryDirection)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryDirection?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicTemplateConfigMode)

                    || typeToConvert == typeof(global::FishAudio.PublicTemplateConfigMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityProvider)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityProvider?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport)

                    || typeToConvert == typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport)

                    || typeToConvert == typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport?)

                    || typeToConvert == typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.DoNotCallEntryEntitySource)

                    || typeToConvert == typeof(global::FishAudio.DoNotCallEntryEntitySource?)

                    || typeToConvert == typeof(global::FishAudio.CallingHoursContactTimezone)

                    || typeToConvert == typeof(global::FishAudio.CallingHoursContactTimezone?)

                    || typeToConvert == typeof(global::FishAudio.CallingWindowDay)

                    || typeToConvert == typeof(global::FishAudio.CallingWindowDay?)

                    || typeToConvert == typeof(global::FishAudio.CampaignEntityVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.CampaignEntityVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.CampaignEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.CampaignEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.CampaignNextCallReason)

                    || typeToConvert == typeof(global::FishAudio.CampaignNextCallReason?)

                    || typeToConvert == typeof(global::FishAudio.CampaignCreatePayloadVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.CampaignCreatePayloadVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.CampaignCallResultCountResult)

                    || typeToConvert == typeof(global::FishAudio.CampaignCallResultCountResult?)

                    || typeToConvert == typeof(global::FishAudio.CampaignNotAnsweredCountStatus)

                    || typeToConvert == typeof(global::FishAudio.CampaignNotAnsweredCountStatus?)

                    || typeToConvert == typeof(global::FishAudio.CampaignContactEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.CampaignContactEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicLLMModelId)

                    || typeToConvert == typeof(global::FishAudio.PublicLLMModelId?)

                    || typeToConvert == typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel)

                    || typeToConvert == typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel?)

                    || typeToConvert == typeof(global::FishAudio.IntegrationOptionEntityKind)

                    || typeToConvert == typeof(global::FishAudio.IntegrationOptionEntityKind?)

                    || typeToConvert == typeof(global::FishAudio.IntegrationProviderToolEntityRisk)

                    || typeToConvert == typeof(global::FishAudio.IntegrationProviderToolEntityRisk?)

                    || typeToConvert == typeof(global::FishAudio.PublicIntegrationConnectionStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicIntegrationConnectionStatus?)

                    || typeToConvert == typeof(global::FishAudio.AuditLogV1ActorType)

                    || typeToConvert == typeof(global::FishAudio.AuditLogV1ActorType?)

                    || typeToConvert == typeof(global::FishAudio.AuditLogV1EventOutcome)

                    || typeToConvert == typeof(global::FishAudio.AuditLogV1EventOutcome?)

                    || typeToConvert == typeof(global::FishAudio.ValidationErrorItemIn)

                    || typeToConvert == typeof(global::FishAudio.ValidationErrorItemIn?)

                    || typeToConvert == typeof(global::FishAudio.ASRRealtimeClientMessageType)

                    || typeToConvert == typeof(global::FishAudio.ASRRealtimeClientMessageType?)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryItemPayloadType)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryItemPayloadType?)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1ItemType)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1ItemType?)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowType)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowType?)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowStatus)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowStatus?)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowBaseType)

                    || typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowBaseType?)

                    || typeToConvert == typeof(global::FishAudio.BillingUsageDaySource)

                    || typeToConvert == typeof(global::FishAudio.BillingUsageDaySource?)

                    || typeToConvert == typeof(global::FishAudio.BillingUsageItemPricing)

                    || typeToConvert == typeof(global::FishAudio.BillingUsageItemPricing?)

                    || typeToConvert == typeof(global::FishAudio.PronunciationItemType)

                    || typeToConvert == typeof(global::FishAudio.PronunciationItemType?)

                    || typeToConvert == typeof(global::FishAudio.TTSRequestFormat)

                    || typeToConvert == typeof(global::FishAudio.TTSRequestFormat?)

                    || typeToConvert == typeof(global::FishAudio.TTSRequestLatency)

                    || typeToConvert == typeof(global::FishAudio.TTSRequestLatency?)

                    || typeToConvert == typeof(global::FishAudio.TTSStreamWithTimestampRequestFormat)

                    || typeToConvert == typeof(global::FishAudio.TTSStreamWithTimestampRequestFormat?)

                    || typeToConvert == typeof(global::FishAudio.TTSStreamWithTimestampRequestLatency)

                    || typeToConvert == typeof(global::FishAudio.TTSStreamWithTimestampRequestLatency?)

                    || typeToConvert == typeof(global::FishAudio.TTSLiveFinishEventReason)

                    || typeToConvert == typeof(global::FishAudio.TTSLiveFinishEventReason?)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityType)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityType?)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityTrainMode)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityTrainMode?)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityState)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityState?)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityVisibility)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityVisibility?)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityTakedownCategory)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityTakedownCategory?)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityPvcReleaseState)

                    || typeToConvert == typeof(global::FishAudio.ModelEntityPvcReleaseState?)

                    || typeToConvert == typeof(global::FishAudio.CreateAudioInfillRequestFormat)

                    || typeToConvert == typeof(global::FishAudio.CreateAudioInfillRequestFormat?)

                    || typeToConvert == typeof(global::FishAudio.CreateAsrRequestDiarize)

                    || typeToConvert == typeof(global::FishAudio.CreateAsrRequestDiarize?)

                    || typeToConvert == typeof(global::FishAudio.CreateAsrRequestTextFormat)

                    || typeToConvert == typeof(global::FishAudio.CreateAsrRequestTextFormat?)

                    || typeToConvert == typeof(global::FishAudio.CreateModelRequestVisibility)

                    || typeToConvert == typeof(global::FishAudio.CreateModelRequestVisibility?)

                    || typeToConvert == typeof(global::FishAudio.PatchModelRequestVisibility)

                    || typeToConvert == typeof(global::FishAudio.PatchModelRequestVisibility?)

                    || typeToConvert == typeof(global::FishAudio.AgentsListPublicationState)

                    || typeToConvert == typeof(global::FishAudio.AgentsListPublicationState?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsListTestType)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsListTestType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListTestType)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListTestType?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsExportStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsExportStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAuditLogsOutcome)

                    || typeToConvert == typeof(global::FishAudio.GetAuditLogsOutcome?)

                    || typeToConvert == typeof(global::FishAudio.CreateAsrModel)

                    || typeToConvert == typeof(global::FishAudio.CreateAsrModel?)

                    || typeToConvert == typeof(global::FishAudio.GetAsrRealtimeModel)

                    || typeToConvert == typeof(global::FishAudio.GetAsrRealtimeModel?)

                    || typeToConvert == typeof(global::FishAudio.GetBillingUsageGroupBy)

                    || typeToConvert == typeof(global::FishAudio.GetBillingUsageGroupBy?)

                    || typeToConvert == typeof(global::FishAudio.CreateTtsModel)

                    || typeToConvert == typeof(global::FishAudio.CreateTtsModel?)

                    || typeToConvert == typeof(global::FishAudio.CreateTtsStreamWithTimestampModel)

                    || typeToConvert == typeof(global::FishAudio.CreateTtsStreamWithTimestampModel?)

                    || typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampModel)

                    || typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampModel?)

                    || typeToConvert == typeof(global::FishAudio.GetModelVisibility)

                    || typeToConvert == typeof(global::FishAudio.GetModelVisibility?)

                    || typeToConvert == typeof(global::FishAudio.GetModelSourceItem)

                    || typeToConvert == typeof(global::FishAudio.GetModelSourceItem?)

                    || typeToConvert == typeof(global::FishAudio.GetModelSource2)

                    || typeToConvert == typeof(global::FishAudio.GetModelSource2?)

                    || typeToConvert == typeof(global::FishAudio.GetModelSortBy)

                    || typeToConvert == typeof(global::FishAudio.GetModelSortBy?)

                    || typeToConvert == typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus)

                    || typeToConvert == typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetKeySelfResponseKeyType)

                    || typeToConvert == typeof(global::FishAudio.GetKeySelfResponseKeyType?)

                    || typeToConvert == typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset)

                    || typeToConvert == typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseEndReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseEndReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseRejectionReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseRejectionReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseSource)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseSource?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseDirection)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseDirection?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseDialStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseDialStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseAnsweredBy)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseAnsweredBy?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetRecordingResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsGetRecordingResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsCreateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsCreateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsCreateResponsePublicationState)

                    || typeToConvert == typeof(global::FishAudio.AgentsCreateResponsePublicationState?)

                    || typeToConvert == typeof(global::FishAudio.AgentsCreateResponseOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.AgentsCreateResponseOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetResponsePublicationState)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetResponsePublicationState?)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetResponseOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetResponseOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsUpdateResponsePublicationState)

                    || typeToConvert == typeof(global::FishAudio.AgentsUpdateResponsePublicationState?)

                    || typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsCloneResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsCloneResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsCloneResponsePublicationState)

                    || typeToConvert == typeof(global::FishAudio.AgentsCloneResponsePublicationState?)

                    || typeToConvert == typeof(global::FishAudio.AgentsCloneResponseOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.AgentsCloneResponseOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsConfigGetResponseMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsConfigGetResponseMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsConfigUpdateResponseMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsConfigUpdateResponseMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestCustomLlmResponseType)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestCustomLlmResponseType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestCustomLlmResponseReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestCustomLlmResponseReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCreateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCreateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesGetResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCancelResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCancelResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponseRefreshFrequency)

                    || typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponseRefreshFrequency?)

                    || typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponseRefreshFrequency)

                    || typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponseRefreshFrequency?)

                    || typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponseRefreshFrequency)

                    || typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponseRefreshFrequency?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsCreateResponseTestType)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsCreateResponseTestType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsCreateResponseChannel)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsCreateResponseChannel?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsGetResponseTestType)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsGetResponseTestType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsGetResponseChannel)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsGetResponseChannel?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseTestType)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseTestType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseChannel)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseChannel?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseDirection)

                    || typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseDirection?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage)

                    || typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResponseVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResponseVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsResponseVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsResponseVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentCampaignsResponseVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentCampaignsResponseVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentCampaignsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentCampaignsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResumeResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResumeResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStartResponseVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStartResponseVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStartResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStartResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStopResponseVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStopResponseVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStopResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStopResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsPauseResponseVoicemailMessageOn)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsPauseResponseVoicemailMessageOn?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsPauseResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsPauseResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent)

                    || typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent?)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseType)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseType?)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseTrainMode)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseTrainMode?)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseState)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseState?)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseVisibility)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseVisibility?)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseTakedownCategory)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponseTakedownCategory?)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponsePvcReleaseState)

                    || typeToConvert == typeof(global::FishAudio.CreateModelResponsePvcReleaseState?)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseType)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseType?)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseTrainMode)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseTrainMode?)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseState)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseState?)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseVisibility)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseVisibility?)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseTakedownCategory)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponseTakedownCategory?)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponsePvcReleaseState)

                    || typeToConvert == typeof(global::FishAudio.GetModelResponsePvcReleaseState?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::FishAudio.AgentSessionKeypadMenuOutcome))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionKeypadMenuOutcomeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionKeypadMenuOutcome?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionKeypadMenuOutcomeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionKeypadMenuInput))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionKeypadMenuInputJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionKeypadMenuInput?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionKeypadMenuInputNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryEndReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryEndReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryEndReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryEndReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryRejectionReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryRejectionReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryRejectionReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryRejectionReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummarySource))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummarySourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummarySource?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummarySourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryDirection))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryDirectionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryDirection?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryDirectionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryDialStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryDialStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryDialStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryDialStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryAnsweredBy))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryAnsweredByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionSummaryAnsweredBy?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionSummaryAnsweredByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentAdditionalVoiceLanguage))
                {
                    return new global::FishAudio.JsonConverters.AgentAdditionalVoiceLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentAdditionalVoiceLanguage?))
                {
                    return new global::FishAudio.JsonConverters.AgentAdditionalVoiceLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset))
                {
                    return new global::FishAudio.JsonConverters.AgentBackgroundSoundPayloadPresetJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset?))
                {
                    return new global::FishAudio.JsonConverters.AgentBackgroundSoundPayloadPresetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentDisclosurePatchMode))
                {
                    return new global::FishAudio.JsonConverters.AgentDisclosurePatchModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentDisclosurePatchMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentDisclosurePatchModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentKeypadInputPatchTerminator))
                {
                    return new global::FishAudio.JsonConverters.AgentKeypadInputPatchTerminatorJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentKeypadInputPatchTerminator?))
                {
                    return new global::FishAudio.JsonConverters.AgentKeypadInputPatchTerminatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentOutboundVoicemailPatchAction))
                {
                    return new global::FishAudio.JsonConverters.AgentOutboundVoicemailPatchActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentOutboundVoicemailPatchAction?))
                {
                    return new global::FishAudio.JsonConverters.AgentOutboundVoicemailPatchActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentReengagePatchExhaustedAction))
                {
                    return new global::FishAudio.JsonConverters.AgentReengagePatchExhaustedActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentReengagePatchExhaustedAction?))
                {
                    return new global::FishAudio.JsonConverters.AgentReengagePatchExhaustedActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchType))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchMode))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnect))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmConnectJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnect?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmConnectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmBriefingType))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmBriefingTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmBriefingType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmBriefingTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchAnnouncementModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchAnnouncementModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmConnectedAnnouncementModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmConnectedAnnouncementModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferOnFailurePatchAction))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferOnFailurePatchActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferOnFailurePatchAction?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferOnFailurePatchActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTurnDetectorPatchModel))
                {
                    return new global::FishAudio.JsonConverters.AgentTurnDetectorPatchModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTurnDetectorPatchModel?))
                {
                    return new global::FishAudio.JsonConverters.AgentTurnDetectorPatchModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionPatchAction))
                {
                    return new global::FishAudio.JsonConverters.AgentVoicemailDetectionPatchActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionPatchAction?))
                {
                    return new global::FishAudio.JsonConverters.AgentVoicemailDetectionPatchActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionPatchMessageMode))
                {
                    return new global::FishAudio.JsonConverters.AgentVoicemailDetectionPatchMessageModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionPatchMessageMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentVoicemailDetectionPatchMessageModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentAsrPatchModel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentAsrPatchModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentAsrPatchModel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentAsrPatchModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchEagerness))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConversationPatchEagernessJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchEagerness?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConversationPatchEagernessNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConversationPatchInterruptionSensitivityJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConversationPatchInterruptionSensitivityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchHangupFarewellMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConversationPatchHangupFarewellModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConversationPatchHangupFarewellMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConversationPatchHangupFarewellModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentLLMFallbackMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentLLMFallbackModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentLLMFallbackMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentLLMFallbackModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentLLMFallbackModelModel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentLLMFallbackModelModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentLLMFallbackModelModel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentLLMFallbackModelModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentLLMPatchModel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentLLMPatchModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentLLMPatchModel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentLLMPatchModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentPromptPatchFirstMessageModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentPromptPatchFirstMessageModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageStart))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentPromptPatchFirstMessageStartJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageStart?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentPromptPatchFirstMessageStartNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchSpeakingLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchSpeakingLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchTtsModel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchTtsModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchTtsModel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchTtsModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEngine))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchEngineJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEngine?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchEngineNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchLive3Fallback))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchLive3FallbackJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchLive3Fallback?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchLive3FallbackNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEffect))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchEffectJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEffect?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoicePatchEffectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode))
                {
                    return new global::FishAudio.JsonConverters.PublicSystemToolsPatchHangUpCallFarewellModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicSystemToolsPatchHangUpCallFarewellModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LanguageProblemField))
                {
                    return new global::FishAudio.JsonConverters.LanguageProblemFieldJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LanguageProblemField?))
                {
                    return new global::FishAudio.JsonConverters.LanguageProblemFieldNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LanguageProblemLanguage))
                {
                    return new global::FishAudio.JsonConverters.LanguageProblemLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LanguageProblemLanguage?))
                {
                    return new global::FishAudio.JsonConverters.LanguageProblemLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LanguageProblemBlockedBy))
                {
                    return new global::FishAudio.JsonConverters.LanguageProblemBlockedByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LanguageProblemBlockedBy?))
                {
                    return new global::FishAudio.JsonConverters.LanguageProblemBlockedByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.Live3SetupMismatchEntityReason))
                {
                    return new global::FishAudio.JsonConverters.Live3SetupMismatchEntityReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.Live3SetupMismatchEntityReason?))
                {
                    return new global::FishAudio.JsonConverters.Live3SetupMismatchEntityReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionDeleteResultOutcome))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionDeleteResultOutcomeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionDeleteResultOutcome?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionDeleteResultOutcomeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisCriterionResultResult))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAnalysisCriterionResultResultJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisCriterionResultResult?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAnalysisCriterionResultResultNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisDataValueType))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAnalysisDataValueTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisDataValueType?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAnalysisDataValueTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisResultStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAnalysisResultStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisResultStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAnalysisResultStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionEngineFallbackReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionEngineFallbackReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionEngineFallbackReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionEngineFallbackReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionEngineRefEngine))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionEngineRefEngineJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionEngineRefEngine?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionEngineRefEngineNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionEngineRefusalReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionEngineRefusalReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionEngineRefusalReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionEngineRefusalReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionInitWebhookIgnoredReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionInitWebhookIgnoredReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionInitWebhookIgnoredReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionInitWebhookIgnoredReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorType))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionLlmEndpointErrorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorType?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionLlmEndpointErrorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionLlmEndpointErrorReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionLlmEndpointErrorReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionLlmFallbackReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionLlmFallbackReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionLlmFallbackReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionLlmFallbackReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionMessageItemRole))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionMessageItemRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionMessageItemRole?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionMessageItemRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionToolResultItemStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionToolResultItemStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionToolResultItemStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionToolResultItemStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemDestinationType))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemDestinationTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemDestinationType?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemDestinationTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemMode))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemWarmConnect))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemWarmConnectJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemWarmConnect?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemWarmConnectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemOutcome))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemOutcomeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemOutcome?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemOutcomeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemDialStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemDialStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemDialStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemDialStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemConsultEndReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemConsultEndReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemConsultEndReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemConsultEndReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemTransferredCallEndReason))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemTransferredCallEndReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferItemTransferredCallEndReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferItemTransferredCallEndReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferMessageRole))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferMessageRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferMessageRole?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferMessageRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LLMMessageTokenCostCategory))
                {
                    return new global::FishAudio.JsonConverters.LLMMessageTokenCostCategoryJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LLMMessageTokenCostCategory?))
                {
                    return new global::FishAudio.JsonConverters.LLMMessageTokenCostCategoryNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LLMMessageUsageStatus))
                {
                    return new global::FishAudio.JsonConverters.LLMMessageUsageStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LLMMessageUsageStatus?))
                {
                    return new global::FishAudio.JsonConverters.LLMMessageUsageStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LLMMessageUsageBillingMode))
                {
                    return new global::FishAudio.JsonConverters.LLMMessageUsageBillingModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.LLMMessageUsageBillingMode?))
                {
                    return new global::FishAudio.JsonConverters.LLMMessageUsageBillingModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionRecordingTrackEntityRole))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionRecordingTrackEntityRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionRecordingTrackEntityRole?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionRecordingTrackEntityRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionRecordingTrackEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionRecordingTrackEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionRecordingTrackEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionRecordingTrackEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferRecordingEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferRecordingEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionTransferRecordingEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionTransferRecordingEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentEntityPublicationState))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentEntityPublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentEntityPublicationState?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentEntityPublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentEntityOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentEntityOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentEntityOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentEntityOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentEntityAvatarVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentEntityAvatarVariant1DiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentEntityAvatarVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisDataFieldType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentAnalysisDataFieldTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisDataFieldType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentAnalysisDataFieldTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentAnalysisSummaryPatchLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentAnalysisSummaryPatchLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConfigPatchPayloadMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConfigPatchPayloadModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConfigPatchPayloadMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConfigPatchPayloadModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentCreatePayloadAvatarVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentCreatePayloadAvatarVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentCreateTemplateLanguage))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentCreateTemplateLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentCreateTemplateLanguage?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentCreateTemplateLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVariablesPatchOnMissingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVariablesPatchOnMissingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentUpdatePayloadStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentUpdatePayloadStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentUpdatePayloadOverridesAllowedVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentUpdatePayloadOverridesAllowedVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentAnalysisDataFieldType))
                {
                    return new global::FishAudio.JsonConverters.AgentAnalysisDataFieldTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentAnalysisDataFieldType?))
                {
                    return new global::FishAudio.JsonConverters.AgentAnalysisDataFieldTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentAnalysisSummaryConfigLanguage))
                {
                    return new global::FishAudio.JsonConverters.AgentAnalysisSummaryConfigLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentAnalysisSummaryConfigLanguage?))
                {
                    return new global::FishAudio.JsonConverters.AgentAnalysisSummaryConfigLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundConfigPreset))
                {
                    return new global::FishAudio.JsonConverters.AgentBackgroundSoundConfigPresetJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundConfigPreset?))
                {
                    return new global::FishAudio.JsonConverters.AgentBackgroundSoundConfigPresetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentConversationConfigEagerness))
                {
                    return new global::FishAudio.JsonConverters.AgentConversationConfigEagernessJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentConversationConfigEagerness?))
                {
                    return new global::FishAudio.JsonConverters.AgentConversationConfigEagernessNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentConversationConfigInterruptionSensitivity))
                {
                    return new global::FishAudio.JsonConverters.AgentConversationConfigInterruptionSensitivityJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentConversationConfigInterruptionSensitivity?))
                {
                    return new global::FishAudio.JsonConverters.AgentConversationConfigInterruptionSensitivityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentConversationConfigHangupFarewellMode))
                {
                    return new global::FishAudio.JsonConverters.AgentConversationConfigHangupFarewellModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentConversationConfigHangupFarewellMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentConversationConfigHangupFarewellModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentDisclosureConfigMode))
                {
                    return new global::FishAudio.JsonConverters.AgentDisclosureConfigModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentDisclosureConfigMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentDisclosureConfigModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode))
                {
                    return new global::FishAudio.JsonConverters.AgentIntegrationPreToolSpeechModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentIntegrationPreToolSpeechModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentKeypadInputTerminator))
                {
                    return new global::FishAudio.JsonConverters.AgentKeypadInputTerminatorJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentKeypadInputTerminator?))
                {
                    return new global::FishAudio.JsonConverters.AgentKeypadInputTerminatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMConfigRedactedModel))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMConfigRedactedModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMConfigRedactedModel?))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMConfigRedactedModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMFallbackModelRedactedModel))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMFallbackModelRedactedModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMFallbackModelRedactedModel?))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMFallbackModelRedactedModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMFallbackRedactedMode))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMFallbackRedactedModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMFallbackRedactedMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMFallbackRedactedModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentOutboundVoicemailConfigAction))
                {
                    return new global::FishAudio.JsonConverters.AgentOutboundVoicemailConfigActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentOutboundVoicemailConfigAction?))
                {
                    return new global::FishAudio.JsonConverters.AgentOutboundVoicemailConfigActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentPromptConfigViewFirstMessageMode))
                {
                    return new global::FishAudio.JsonConverters.AgentPromptConfigViewFirstMessageModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentPromptConfigViewFirstMessageMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentPromptConfigViewFirstMessageModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentPromptConfigViewFirstMessageStart))
                {
                    return new global::FishAudio.JsonConverters.AgentPromptConfigViewFirstMessageStartJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentPromptConfigViewFirstMessageStart?))
                {
                    return new global::FishAudio.JsonConverters.AgentPromptConfigViewFirstMessageStartNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentReengageConfigExhaustedAction))
                {
                    return new global::FishAudio.JsonConverters.AgentReengageConfigExhaustedActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentReengageConfigExhaustedAction?))
                {
                    return new global::FishAudio.JsonConverters.AgentReengageConfigExhaustedActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode))
                {
                    return new global::FishAudio.JsonConverters.AgentSystemToolsConfigHangUpCallFarewellModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSystemToolsConfigHangUpCallFarewellMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentSystemToolsConfigHangUpCallFarewellModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationType))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationMode))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmConnect))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationWarmConnectJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmConnect?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationWarmConnectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmBriefingType))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationWarmBriefingTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmBriefingType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationWarmBriefingTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationAnnouncementModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationAnnouncementModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmConnectedAnnouncementMode))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationWarmConnectedAnnouncementModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationWarmConnectedAnnouncementMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationWarmConnectedAnnouncementModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferOnFailureAction))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferOnFailureActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferOnFailureAction?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferOnFailureActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTurnDetectorModel))
                {
                    return new global::FishAudio.JsonConverters.AgentTurnDetectorModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTurnDetectorModel?))
                {
                    return new global::FishAudio.JsonConverters.AgentTurnDetectorModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVariablesConfigOnMissing))
                {
                    return new global::FishAudio.JsonConverters.AgentVariablesConfigOnMissingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVariablesConfigOnMissing?))
                {
                    return new global::FishAudio.JsonConverters.AgentVariablesConfigOnMissingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionConfigAction))
                {
                    return new global::FishAudio.JsonConverters.AgentVoicemailDetectionConfigActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionConfigAction?))
                {
                    return new global::FishAudio.JsonConverters.AgentVoicemailDetectionConfigActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionConfigMessageMode))
                {
                    return new global::FishAudio.JsonConverters.AgentVoicemailDetectionConfigMessageModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentVoicemailDetectionConfigMessageMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentVoicemailDetectionConfigMessageModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentAsrConfigModel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentAsrConfigModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentAsrConfigModel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentAsrConfigModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigSpeakingLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigSpeakingLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigTtsModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigTtsModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEngine))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigEngineJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEngine?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigEngineNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigLive3Fallback))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigLive3FallbackJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigLive3Fallback?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigLive3FallbackNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEffect))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigEffectJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEffect?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigEffectNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConfigEntityMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConfigEntityModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentConfigEntityMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentConfigEntityModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentDeploymentAction))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentDeploymentActionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentDeploymentAction?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentDeploymentActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentDeploymentSource))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentDeploymentSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentDeploymentSource?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentDeploymentSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestAssertionResultKind))
                {
                    return new global::FishAudio.JsonConverters.AgentTestAssertionResultKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestAssertionResultKind?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestAssertionResultKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestAssertionResultToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentTestAssertionResultToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestAssertionResultToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestAssertionResultToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestConditionResultResult))
                {
                    return new global::FishAudio.JsonConverters.AgentTestConditionResultResultJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestConditionResultResult?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestConditionResultResultNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestJudgeReasoningLevel))
                {
                    return new global::FishAudio.JsonConverters.AgentTestJudgeReasoningLevelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestJudgeReasoningLevel?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestJudgeReasoningLevelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestMockGapToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentTestMockGapToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestMockGapToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestMockGapToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestMockGapSource))
                {
                    return new global::FishAudio.JsonConverters.AgentTestMockGapSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestMockGapSource?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestMockGapSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestToolCallRecordMockSource))
                {
                    return new global::FishAudio.JsonConverters.AgentTestToolCallRecordMockSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestToolCallRecordMockSource?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestToolCallRecordMockSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestTranscriptMessageRole))
                {
                    return new global::FishAudio.JsonConverters.AgentTestTranscriptMessageRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestTranscriptMessageRole?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestTranscriptMessageRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunTestType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchRunTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunTestType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchRunTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchRunStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchRunStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunChannel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchRunChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunChannel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchRunChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunEndedBy))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchRunEndedByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchRunEndedBy?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchRunEndedByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunLLMChargeParticipant))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunLLMChargeParticipantJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunLLMChargeParticipant?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunLLMChargeParticipantNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestToolType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestToolType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestToolChannel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestToolChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestToolChannel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestToolChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchSummaryStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchSummaryStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchSummaryStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchSummaryStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchSummaryTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchSummaryTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestBatchSummaryTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestBatchSummaryTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicKnowledgeSourceSummaryRefreshFrequency))
                {
                    return new global::FishAudio.JsonConverters.PublicKnowledgeSourceSummaryRefreshFrequencyJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicKnowledgeSourceSummaryRefreshFrequency?))
                {
                    return new global::FishAudio.JsonConverters.PublicKnowledgeSourceSummaryRefreshFrequencyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryToolType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolSummaryToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryToolType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolSummaryToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryMethod))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolSummaryMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryMethod?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolSummaryMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentToolPreToolSpeechMode))
                {
                    return new global::FishAudio.JsonConverters.AgentToolPreToolSpeechModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentToolPreToolSpeechMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentToolPreToolSpeechModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentWebhookHeaderPayloadKind))
                {
                    return new global::FishAudio.JsonConverters.AgentWebhookHeaderPayloadKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentWebhookHeaderPayloadKind?))
                {
                    return new global::FishAudio.JsonConverters.AgentWebhookHeaderPayloadKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicToolHeaderKind))
                {
                    return new global::FishAudio.JsonConverters.PublicToolHeaderKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicToolHeaderKind?))
                {
                    return new global::FishAudio.JsonConverters.PublicToolHeaderKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicToolHeaderInputKind))
                {
                    return new global::FishAudio.JsonConverters.PublicToolHeaderInputKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicToolHeaderInputKind?))
                {
                    return new global::FishAudio.JsonConverters.PublicToolHeaderInputKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestSummaryTestType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestSummaryTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestSummaryTestType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestSummaryTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestMessagePayloadRole))
                {
                    return new global::FishAudio.JsonConverters.AgentTestMessagePayloadRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestMessagePayloadRole?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestMessagePayloadRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestParamMatcherType))
                {
                    return new global::FishAudio.JsonConverters.AgentTestParamMatcherTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestParamMatcherType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestParamMatcherTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestReferencedToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentTestReferencedToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestReferencedToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestReferencedToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestSimulationAssertionsEndedBy))
                {
                    return new global::FishAudio.JsonConverters.AgentTestSimulationAssertionsEndedByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestSimulationAssertionsEndedBy?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestSimulationAssertionsEndedByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestSimulationConfigChannel))
                {
                    return new global::FishAudio.JsonConverters.AgentTestSimulationConfigChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestSimulationConfigChannel?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestSimulationConfigChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestToolMocksStrategy))
                {
                    return new global::FishAudio.JsonConverters.AgentTestToolMocksStrategyJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestToolMocksStrategy?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestToolMocksStrategyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestToolMocksFallback))
                {
                    return new global::FishAudio.JsonConverters.AgentTestToolMocksFallbackJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestToolMocksFallback?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestToolMocksFallbackNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestToolParameterType))
                {
                    return new global::FishAudio.JsonConverters.AgentTestToolParameterTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTestToolParameterType?))
                {
                    return new global::FishAudio.JsonConverters.AgentTestToolParameterTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestCreatePayloadTestType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestCreatePayloadTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestCreatePayloadTestType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestCreatePayloadTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestCreatePayloadChannel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestCreatePayloadChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestCreatePayloadChannel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestCreatePayloadChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestMessageRole))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestMessageRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestMessageRole?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestMessageRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestUpdatePayloadTestType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestUpdatePayloadTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestUpdatePayloadTestType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestUpdatePayloadTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestUpdatePayloadChannel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestUpdatePayloadChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestUpdatePayloadChannel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestUpdatePayloadChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunSummaryTestType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunSummaryTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunSummaryTestType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunSummaryTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunSummaryStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunSummaryStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunSummaryStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunSummaryStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunTestType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunTestType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunChannel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunChannel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunEndedBy))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunEndedByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestRunEndedBy?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestRunEndedByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestSnapshotTestType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestSnapshotTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestSnapshotTestType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestSnapshotTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestSnapshotChannel))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestSnapshotChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTestSnapshotChannel?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTestSnapshotChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryDirection))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTemplateSummaryDirectionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryDirection?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTemplateSummaryDirectionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTemplateSummaryLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentTemplateSummaryLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicTemplateConfigMode))
                {
                    return new global::FishAudio.JsonConverters.PublicTemplateConfigModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicTemplateConfigMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicTemplateConfigModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityProvider))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityProvider?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport))
                {
                    return new global::FishAudio.JsonConverters.PublicSipNumberImportPayloadTerminationTransportJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport?))
                {
                    return new global::FishAudio.JsonConverters.PublicSipNumberImportPayloadTerminationTransportNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberUpdatePayloadTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberUpdatePayloadTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport))
                {
                    return new global::FishAudio.JsonConverters.PublicSipNumberConfigPayloadTerminationTransportJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport?))
                {
                    return new global::FishAudio.JsonConverters.PublicSipNumberConfigPayloadTerminationTransportNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicWhatsAppAccountEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicWhatsAppAccountEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.DoNotCallEntryEntitySource))
                {
                    return new global::FishAudio.JsonConverters.DoNotCallEntryEntitySourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.DoNotCallEntryEntitySource?))
                {
                    return new global::FishAudio.JsonConverters.DoNotCallEntryEntitySourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CallingHoursContactTimezone))
                {
                    return new global::FishAudio.JsonConverters.CallingHoursContactTimezoneJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CallingHoursContactTimezone?))
                {
                    return new global::FishAudio.JsonConverters.CallingHoursContactTimezoneNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CallingWindowDay))
                {
                    return new global::FishAudio.JsonConverters.CallingWindowDayJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CallingWindowDay?))
                {
                    return new global::FishAudio.JsonConverters.CallingWindowDayNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignEntityVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.CampaignEntityVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignEntityVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.CampaignEntityVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.CampaignEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.CampaignEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignNextCallReason))
                {
                    return new global::FishAudio.JsonConverters.CampaignNextCallReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignNextCallReason?))
                {
                    return new global::FishAudio.JsonConverters.CampaignNextCallReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignCreatePayloadVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.CampaignCreatePayloadVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignCreatePayloadVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.CampaignCreatePayloadVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.CampaignUpdatePayloadVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.CampaignUpdatePayloadVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignCallResultCountResult))
                {
                    return new global::FishAudio.JsonConverters.CampaignCallResultCountResultJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignCallResultCountResult?))
                {
                    return new global::FishAudio.JsonConverters.CampaignCallResultCountResultNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignNotAnsweredCountStatus))
                {
                    return new global::FishAudio.JsonConverters.CampaignNotAnsweredCountStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignNotAnsweredCountStatus?))
                {
                    return new global::FishAudio.JsonConverters.CampaignNotAnsweredCountStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignContactEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.CampaignContactEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CampaignContactEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.CampaignContactEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicLLMModelId))
                {
                    return new global::FishAudio.JsonConverters.PublicLLMModelIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicLLMModelId?))
                {
                    return new global::FishAudio.JsonConverters.PublicLLMModelIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel))
                {
                    return new global::FishAudio.JsonConverters.PublicLLMTestJudgeLevelLevelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel?))
                {
                    return new global::FishAudio.JsonConverters.PublicLLMTestJudgeLevelLevelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.IntegrationOptionEntityKind))
                {
                    return new global::FishAudio.JsonConverters.IntegrationOptionEntityKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.IntegrationOptionEntityKind?))
                {
                    return new global::FishAudio.JsonConverters.IntegrationOptionEntityKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.IntegrationProviderToolEntityRisk))
                {
                    return new global::FishAudio.JsonConverters.IntegrationProviderToolEntityRiskJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.IntegrationProviderToolEntityRisk?))
                {
                    return new global::FishAudio.JsonConverters.IntegrationProviderToolEntityRiskNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicIntegrationConnectionStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicIntegrationConnectionStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicIntegrationConnectionStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicIntegrationConnectionStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AuditLogV1ActorType))
                {
                    return new global::FishAudio.JsonConverters.AuditLogV1ActorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AuditLogV1ActorType?))
                {
                    return new global::FishAudio.JsonConverters.AuditLogV1ActorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AuditLogV1EventOutcome))
                {
                    return new global::FishAudio.JsonConverters.AuditLogV1EventOutcomeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AuditLogV1EventOutcome?))
                {
                    return new global::FishAudio.JsonConverters.AuditLogV1EventOutcomeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ValidationErrorItemIn))
                {
                    return new global::FishAudio.JsonConverters.ValidationErrorItemInJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ValidationErrorItemIn?))
                {
                    return new global::FishAudio.JsonConverters.ValidationErrorItemInNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ASRRealtimeClientMessageType))
                {
                    return new global::FishAudio.JsonConverters.ASRRealtimeClientMessageTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ASRRealtimeClientMessageType?))
                {
                    return new global::FishAudio.JsonConverters.ASRRealtimeClientMessageTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryItemPayloadType))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryItemPayloadTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryItemPayloadType?))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryItemPayloadTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1ItemType))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryV1ItemTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1ItemType?))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryV1ItemTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowType))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryV1CompareRowTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowType?))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryV1CompareRowTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowStatus))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryV1CompareRowStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowStatus?))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryV1CompareRowStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowBaseType))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryV1CompareRowBaseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationDictionaryV1CompareRowBaseType?))
                {
                    return new global::FishAudio.JsonConverters.PronunciationDictionaryV1CompareRowBaseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.BillingUsageDaySource))
                {
                    return new global::FishAudio.JsonConverters.BillingUsageDaySourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.BillingUsageDaySource?))
                {
                    return new global::FishAudio.JsonConverters.BillingUsageDaySourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.BillingUsageItemPricing))
                {
                    return new global::FishAudio.JsonConverters.BillingUsageItemPricingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.BillingUsageItemPricing?))
                {
                    return new global::FishAudio.JsonConverters.BillingUsageItemPricingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationItemType))
                {
                    return new global::FishAudio.JsonConverters.PronunciationItemTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PronunciationItemType?))
                {
                    return new global::FishAudio.JsonConverters.PronunciationItemTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSRequestFormat))
                {
                    return new global::FishAudio.JsonConverters.TTSRequestFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSRequestFormat?))
                {
                    return new global::FishAudio.JsonConverters.TTSRequestFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSRequestLatency))
                {
                    return new global::FishAudio.JsonConverters.TTSRequestLatencyJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSRequestLatency?))
                {
                    return new global::FishAudio.JsonConverters.TTSRequestLatencyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSStreamWithTimestampRequestFormat))
                {
                    return new global::FishAudio.JsonConverters.TTSStreamWithTimestampRequestFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSStreamWithTimestampRequestFormat?))
                {
                    return new global::FishAudio.JsonConverters.TTSStreamWithTimestampRequestFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSStreamWithTimestampRequestLatency))
                {
                    return new global::FishAudio.JsonConverters.TTSStreamWithTimestampRequestLatencyJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSStreamWithTimestampRequestLatency?))
                {
                    return new global::FishAudio.JsonConverters.TTSStreamWithTimestampRequestLatencyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSLiveFinishEventReason))
                {
                    return new global::FishAudio.JsonConverters.TTSLiveFinishEventReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.TTSLiveFinishEventReason?))
                {
                    return new global::FishAudio.JsonConverters.TTSLiveFinishEventReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityType))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityType?))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityTrainMode))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityTrainModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityTrainMode?))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityTrainModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityState))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityState?))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityVisibility))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityVisibilityJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityVisibility?))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityVisibilityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityTakedownCategory))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityTakedownCategoryJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityTakedownCategory?))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityTakedownCategoryNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityPvcReleaseState))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityPvcReleaseStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.ModelEntityPvcReleaseState?))
                {
                    return new global::FishAudio.JsonConverters.ModelEntityPvcReleaseStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAudioInfillRequestFormat))
                {
                    return new global::FishAudio.JsonConverters.CreateAudioInfillRequestFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAudioInfillRequestFormat?))
                {
                    return new global::FishAudio.JsonConverters.CreateAudioInfillRequestFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAsrRequestDiarize))
                {
                    return new global::FishAudio.JsonConverters.CreateAsrRequestDiarizeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAsrRequestDiarize?))
                {
                    return new global::FishAudio.JsonConverters.CreateAsrRequestDiarizeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAsrRequestTextFormat))
                {
                    return new global::FishAudio.JsonConverters.CreateAsrRequestTextFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAsrRequestTextFormat?))
                {
                    return new global::FishAudio.JsonConverters.CreateAsrRequestTextFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelRequestVisibility))
                {
                    return new global::FishAudio.JsonConverters.CreateModelRequestVisibilityJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelRequestVisibility?))
                {
                    return new global::FishAudio.JsonConverters.CreateModelRequestVisibilityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchModelRequestVisibility))
                {
                    return new global::FishAudio.JsonConverters.PatchModelRequestVisibilityJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchModelRequestVisibility?))
                {
                    return new global::FishAudio.JsonConverters.PatchModelRequestVisibilityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsListPublicationState))
                {
                    return new global::FishAudio.JsonConverters.AgentsListPublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsListPublicationState?))
                {
                    return new global::FishAudio.JsonConverters.AgentsListPublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersAvailableListNumberTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersAvailableListNumberTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsListTestType))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsListTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsListTestType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsListTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsRunsListStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsRunsListStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListTestType))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsRunsListTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListTestType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsRunsListTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsContactsStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsContactsStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsExportStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsExportStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsExportStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsExportStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAuditLogsOutcome))
                {
                    return new global::FishAudio.JsonConverters.GetAuditLogsOutcomeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAuditLogsOutcome?))
                {
                    return new global::FishAudio.JsonConverters.GetAuditLogsOutcomeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAsrModel))
                {
                    return new global::FishAudio.JsonConverters.CreateAsrModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAsrModel?))
                {
                    return new global::FishAudio.JsonConverters.CreateAsrModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAsrRealtimeModel))
                {
                    return new global::FishAudio.JsonConverters.GetAsrRealtimeModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAsrRealtimeModel?))
                {
                    return new global::FishAudio.JsonConverters.GetAsrRealtimeModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetBillingUsageGroupBy))
                {
                    return new global::FishAudio.JsonConverters.GetBillingUsageGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetBillingUsageGroupBy?))
                {
                    return new global::FishAudio.JsonConverters.GetBillingUsageGroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateTtsModel))
                {
                    return new global::FishAudio.JsonConverters.CreateTtsModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateTtsModel?))
                {
                    return new global::FishAudio.JsonConverters.CreateTtsModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateTtsStreamWithTimestampModel))
                {
                    return new global::FishAudio.JsonConverters.CreateTtsStreamWithTimestampModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateTtsStreamWithTimestampModel?))
                {
                    return new global::FishAudio.JsonConverters.CreateTtsStreamWithTimestampModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampModel))
                {
                    return new global::FishAudio.JsonConverters.GetTtsLiveWithTimestampModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampModel?))
                {
                    return new global::FishAudio.JsonConverters.GetTtsLiveWithTimestampModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelVisibility))
                {
                    return new global::FishAudio.JsonConverters.GetModelVisibilityJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelVisibility?))
                {
                    return new global::FishAudio.JsonConverters.GetModelVisibilityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelSourceItem))
                {
                    return new global::FishAudio.JsonConverters.GetModelSourceItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelSourceItem?))
                {
                    return new global::FishAudio.JsonConverters.GetModelSourceItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelSource2))
                {
                    return new global::FishAudio.JsonConverters.GetModelSource2JsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelSource2?))
                {
                    return new global::FishAudio.JsonConverters.GetModelSource2NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelSortBy))
                {
                    return new global::FishAudio.JsonConverters.GetModelSortByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelSortBy?))
                {
                    return new global::FishAudio.JsonConverters.GetModelSortByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus))
                {
                    return new global::FishAudio.JsonConverters.GetWalletApiCreditResponseBalanceStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetWalletApiCreditResponseBalanceStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetKeySelfResponseKeyType))
                {
                    return new global::FishAudio.JsonConverters.GetKeySelfResponseKeyTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetKeySelfResponseKeyType?))
                {
                    return new global::FishAudio.JsonConverters.GetKeySelfResponseKeyTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset))
                {
                    return new global::FishAudio.JsonConverters.GetKeySelfResponseSpendLimitResetJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset?))
                {
                    return new global::FishAudio.JsonConverters.GetKeySelfResponseSpendLimitResetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseEndReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseEndReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseEndReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseEndReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseRejectionReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseRejectionReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseRejectionReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseRejectionReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseSource))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseSource?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseDirection))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseDirectionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseDirection?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseDirectionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseDialStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseDialStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseDialStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseDialStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseAnsweredBy))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseAnsweredByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseAnsweredBy?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseAnsweredByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetResponseItemDiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetResponseItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetRecordingResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetRecordingResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsGetRecordingResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsGetRecordingResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsRerunAnalysisResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsSessionsRerunAnalysisResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCreateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsCreateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCreateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsCreateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCreateResponsePublicationState))
                {
                    return new global::FishAudio.JsonConverters.AgentsCreateResponsePublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCreateResponsePublicationState?))
                {
                    return new global::FishAudio.JsonConverters.AgentsCreateResponsePublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCreateResponseOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.AgentsCreateResponseOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCreateResponseOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.AgentsCreateResponseOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.AgentsCreateResponseAvatarVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCreateResponseAvatarVariant1DiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsCreateResponseAvatarVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetResponsePublicationState))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetResponsePublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetResponsePublicationState?))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetResponsePublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetResponseOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetResponseOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetResponseOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetResponseOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetResponseAvatarVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetResponseAvatarVariant1DiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetResponseAvatarVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsUpdateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsUpdateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsUpdateResponsePublicationState))
                {
                    return new global::FishAudio.JsonConverters.AgentsUpdateResponsePublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsUpdateResponsePublicationState?))
                {
                    return new global::FishAudio.JsonConverters.AgentsUpdateResponsePublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.AgentsUpdateResponseOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.AgentsUpdateResponseOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.AgentsUpdateResponseAvatarVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsUpdateResponseAvatarVariant1DiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsUpdateResponseAvatarVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetWidgetResponseAvatarVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsGetWidgetResponseAvatarVariant1DiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsGetWidgetResponseAvatarVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCloneResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsCloneResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCloneResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsCloneResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCloneResponsePublicationState))
                {
                    return new global::FishAudio.JsonConverters.AgentsCloneResponsePublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCloneResponsePublicationState?))
                {
                    return new global::FishAudio.JsonConverters.AgentsCloneResponsePublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCloneResponseOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.AgentsCloneResponseOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCloneResponseOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.AgentsCloneResponseOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.AgentsCloneResponseAvatarVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsCloneResponseAvatarVariant1DiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsCloneResponseAvatarVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsConfigGetResponseMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsConfigGetResponseModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsConfigGetResponseMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsConfigGetResponseModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsConfigUpdateResponseMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsConfigUpdateResponseModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsConfigUpdateResponseMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsConfigUpdateResponseModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestCustomLlmResponseType))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestCustomLlmResponseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestCustomLlmResponseType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestCustomLlmResponseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestCustomLlmResponseReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestCustomLlmResponseReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestCustomLlmResponseReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestCustomLlmResponseReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCreateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesCreateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCreateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesCreateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesCreateResponseTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesCreateResponseTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesGetResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesGetResponseTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesGetResponseTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesUpdateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesUpdateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesUpdateResponseTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesUpdateResponseTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCancelResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesCancelResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCancelResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesCancelResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesCancelResponseTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsBatchesCancelResponseTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponseRefreshFrequency))
                {
                    return new global::FishAudio.JsonConverters.AgentsKnowledgeSourcesCreateResponseRefreshFrequencyJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesCreateResponseRefreshFrequency?))
                {
                    return new global::FishAudio.JsonConverters.AgentsKnowledgeSourcesCreateResponseRefreshFrequencyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponseRefreshFrequency))
                {
                    return new global::FishAudio.JsonConverters.AgentsKnowledgeSourcesGetResponseRefreshFrequencyJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesGetResponseRefreshFrequency?))
                {
                    return new global::FishAudio.JsonConverters.AgentsKnowledgeSourcesGetResponseRefreshFrequencyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponseRefreshFrequency))
                {
                    return new global::FishAudio.JsonConverters.AgentsKnowledgeSourcesUpdateResponseRefreshFrequencyJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsKnowledgeSourcesUpdateResponseRefreshFrequency?))
                {
                    return new global::FishAudio.JsonConverters.AgentsKnowledgeSourcesUpdateResponseRefreshFrequencyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequencyJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequency?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentKnowledgeSourcesRefreshResponseRefreshFrequencyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsCreateResponseTestType))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsCreateResponseTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsCreateResponseTestType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsCreateResponseTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsCreateResponseChannel))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsCreateResponseChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsCreateResponseChannel?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsCreateResponseChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsGetResponseTestType))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsGetResponseTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsGetResponseTestType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsGetResponseTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsGetResponseChannel))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsGetResponseChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsGetResponseChannel?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsGetResponseChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseTestType))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsUpdateResponseTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseTestType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsUpdateResponseTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseChannel))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsUpdateResponseChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseChannel?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTestsUpdateResponseChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseDirection))
                {
                    return new global::FishAudio.JsonConverters.AgentsTemplatesGetResponseDirectionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseDirection?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTemplatesGetResponseDirectionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage))
                {
                    return new global::FishAudio.JsonConverters.AgentsTemplatesGetResponseLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage?))
                {
                    return new global::FishAudio.JsonConverters.AgentsTemplatesGetResponseLanguageNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsWhatsappAccountsCreateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsWhatsappAccountsCreateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsWhatsappAccountsGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsWhatsappAccountsGetResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResponseVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsResponseVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResponseVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsResponseVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsResponseVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsResponseVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsResponseVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsResponseVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentCampaignsResponseVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentCampaignsResponseVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentCampaignsResponseVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentCampaignsResponseVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentCampaignsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentCampaignsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentCampaignsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentCampaignsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsResumeResponseVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsResumeResponseVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResumeResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsResumeResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsResumeResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsResumeResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStartResponseVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsStartResponseVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStartResponseVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsStartResponseVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStartResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsStartResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStartResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsStartResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStopResponseVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsStopResponseVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStopResponseVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsStopResponseVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStopResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsStopResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsStopResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsStopResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsPauseResponseVoicemailMessageOn))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsPauseResponseVoicemailMessageOnJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsPauseResponseVoicemailMessageOn?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsPauseResponseVoicemailMessageOnNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsPauseResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsPauseResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentCampaignsPauseResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentCampaignsPauseResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsContactsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentCampaignsContactsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsCreateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsCreateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsGetResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsUpdateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsUpdateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsAttachResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsAttachResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent))
                {
                    return new global::FishAudio.JsonConverters.GetTtsLiveWithTimestampResponseDiscriminatorEventJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent?))
                {
                    return new global::FishAudio.JsonConverters.GetTtsLiveWithTimestampResponseDiscriminatorEventNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseType))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseType?))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseTrainMode))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseTrainModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseTrainMode?))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseTrainModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseState))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseState?))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseVisibility))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseVisibilityJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseVisibility?))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseVisibilityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseTakedownCategory))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseTakedownCategoryJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponseTakedownCategory?))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponseTakedownCategoryNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponsePvcReleaseState))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponsePvcReleaseStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateModelResponsePvcReleaseState?))
                {
                    return new global::FishAudio.JsonConverters.CreateModelResponsePvcReleaseStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseType))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseType?))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseTrainMode))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseTrainModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseTrainMode?))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseTrainModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseState))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseState?))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseVisibility))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseVisibilityJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseVisibility?))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseVisibilityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseTakedownCategory))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseTakedownCategoryJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponseTakedownCategory?))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponseTakedownCategoryNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponsePvcReleaseState))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponsePvcReleaseStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetModelResponsePvcReleaseState?))
                {
                    return new global::FishAudio.JsonConverters.GetModelResponsePvcReleaseStateNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[5];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new SourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),

                    1 => new SourceGenerationContextChunk1(new global::System.Text.Json.JsonSerializerOptions()),

                    2 => new SourceGenerationContextChunk2(new global::System.Text.Json.JsonSerializerOptions()),

                    3 => new SourceGenerationContextChunk3(new global::System.Text.Json.JsonSerializerOptions()),

                    4 => new SourceGenerationContextChunk4(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}