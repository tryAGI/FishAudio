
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMCustomPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackModelPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackModelPayloadModel), TypeInfoPropertyName = "AgentLLMFallbackModelPayloadModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMParallelPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackPayloadMode), TypeInfoPropertyName = "AgentLLMFallbackPayloadMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentLLMFallbackModelPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMTimeoutsPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAsrOverridesPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAsrOverridesPayloadModel), TypeInfoPropertyName = "AgentSessionAsrOverridesPayloadModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionContextPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionOverridesPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>), TypeInfoPropertyName = "AnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmOverridesPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionOverridesPayloadFirstMessageStart), TypeInfoPropertyName = "AgentSessionOverridesPayloadFirstMessageStart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionOverridesPayloadLanguage), TypeInfoPropertyName = "AgentSessionOverridesPayloadLanguage2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineRefEngine), TypeInfoPropertyName = "AgentSessionEngineRefEngine2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityStatus), TypeInfoPropertyName = "PublicAgentEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityPublicationState), TypeInfoPropertyName = "PublicAgentEntityPublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntityOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentEntityOverridesAllowedItem), TypeInfoPropertyName = "PublicAgentEntityOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackchannelPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset), TypeInfoPropertyName = "AgentBackgroundSoundPayloadPreset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentEchoGuardPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInputPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInputPatchTerminator), TypeInfoPropertyName = "AgentKeypadInputPatchTerminator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadMenuOptionPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadMenuPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentKeypadMenuOptionPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailPatchAction), TypeInfoPropertyName = "AgentOutboundVoicemailPatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengagePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentReengageStepPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengageStepPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengagePatchExhaustedAction), TypeInfoPropertyName = "AgentReengagePatchExhaustedAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengageSchedulePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchType), TypeInfoPropertyName = "AgentTransferDestinationPatchType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchMode), TypeInfoPropertyName = "AgentTransferDestinationPatchMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnect), TypeInfoPropertyName = "AgentTransferDestinationPatchWarmConnect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferPressKeysPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailurePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode), TypeInfoPropertyName = "AgentTransferDestinationPatchAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailurePatchAction), TypeInfoPropertyName = "AgentTransferOnFailurePatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorPatchModel), TypeInfoPropertyName = "AgentTurnDetectorPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisCriterion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataFieldType), TypeInfoPropertyName = "PublicAgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage), TypeInfoPropertyName = "PublicAgentAnalysisSummaryPatchLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrPatchModel), TypeInfoPropertyName = "PublicAgentAsrPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConfigPatchPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentWebhooksPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentKnowledgeBasePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentGuardrailsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentContextPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchEagerness), TypeInfoPropertyName = "PublicAgentConversationPatchEagerness2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity), TypeInfoPropertyName = "PublicAgentConversationPatchInterruptionSensitivity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchHangupFarewellMode), TypeInfoPropertyName = "PublicAgentConversationPatchHangupFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTransferDestinationPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMCustomConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallback))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackMode), TypeInfoPropertyName = "PublicAgentLLMFallbackMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentLLMFallbackModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackModelModel), TypeInfoPropertyName = "PublicAgentLLMFallbackModelModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMPatchModel), TypeInfoPropertyName = "PublicAgentLLMPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageMode), TypeInfoPropertyName = "PublicAgentPromptPatchFirstMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageStart), TypeInfoPropertyName = "PublicAgentPromptPatchFirstMessageStart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSystemToolsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing), TypeInfoPropertyName = "PublicAgentVariablesPatchOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage), TypeInfoPropertyName = "PublicAgentVoicePatchSpeakingLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchTtsModel), TypeInfoPropertyName = "PublicAgentVoicePatchTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchEngine), TypeInfoPropertyName = "PublicAgentVoicePatchEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchEffect), TypeInfoPropertyName = "PublicAgentVoicePatchEffect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicConversationInitWebhookPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhookPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPostCallWebhookPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPressKeysPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode), TypeInfoPropertyName = "PublicSystemToolsPatchHangUpCallFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadStatus), TypeInfoPropertyName = "PublicAgentUpdatePayloadStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item), TypeInfoPropertyName = "PublicAgentUpdatePayloadOverridesAllowedVariant1Item2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentGuardrailsConfig))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferPressKeys))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailure))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode), TypeInfoPropertyName = "AgentTransferDestinationAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailureAction), TypeInfoPropertyName = "AgentTransferOnFailureAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorModel), TypeInfoPropertyName = "AgentTurnDetectorModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVariablesConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVariablesConfigOnMissing), TypeInfoPropertyName = "AgentVariablesConfigOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrConfigModel), TypeInfoPropertyName = "PublicAgentAsrConfigModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentKnowledgeBaseConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolsConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage), TypeInfoPropertyName = "PublicAgentVoiceConfigSpeakingLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel), TypeInfoPropertyName = "PublicAgentVoiceConfigTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigEngine), TypeInfoPropertyName = "PublicAgentVoiceConfigEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigEffect), TypeInfoPropertyName = "PublicAgentVoiceConfigEffect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentWebhooksConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicConversationInitWebhook))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhook>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPostCallWebhook))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConfigEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVersionSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVersionUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDeployment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDeploymentAction), TypeInfoPropertyName = "PublicAgentDeploymentAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentDeploymentSource), TypeInfoPropertyName = "PublicAgentDeploymentSource2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRun))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunTestType), TypeInfoPropertyName = "PublicAgentTestRunTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunStatus), TypeInfoPropertyName = "PublicAgentTestRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunChannel), TypeInfoPropertyName = "PublicAgentTestRunChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunEndedBy), TypeInfoPropertyName = "PublicAgentTestRunEndedBy2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadExecutionMode2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSettingsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicTestFolder))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicTestFolderPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityProvider), TypeInfoPropertyName = "PublicPhoneNumberEntityProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId), TypeInfoPropertyName = "PublicPhoneNumberEntityTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus), TypeInfoPropertyName = "PublicPhoneNumberEntityCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatus), TypeInfoPropertyName = "PublicPhoneNumberEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason), TypeInfoPropertyName = "PublicPhoneNumberEntityStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberPurchasePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport), TypeInfoPropertyName = "PublicSipNumberImportPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId), TypeInfoPropertyName = "PublicPhoneNumberUpdatePayloadTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport), TypeInfoPropertyName = "PublicSipNumberConfigPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PhoneCallCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMLongContextRates))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTokenRates))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMModelId), TypeInfoPropertyName = "PublicLLMModelId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTestJudge))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicLLMTestJudgeLevel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTestJudgeLevel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel), TypeInfoPropertyName = "PublicLLMTestJudgeLevelLevel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1Actor))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1ActorType), TypeInfoPropertyName = "AuditLogV1ActorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1Event))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1EventOutcome), TypeInfoPropertyName = "AuditLogV1EventOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1Target))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateEphemeralTokenRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ASRSegment))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeSourcesRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>), TypeInfoPropertyName = "AnyOfPublicPhoneNumberPurchasePayloadPublicSipNumberImportPayload2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentBackgroundSoundsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAudioInfillRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAudioInfillRequestFormat), TypeInfoPropertyName = "CreateAudioInfillRequestFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelRequestVisibility), TypeInfoPropertyName = "CreateModelRequestVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]>), TypeInfoPropertyName = "AnyOfIListByteArrayByteArray2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>), TypeInfoPropertyName = "AnyOfIListStringString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchModelRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchModelRequestVisibility), TypeInfoPropertyName = "PatchModelRequestVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsPublicationState), TypeInfoPropertyName = "GetAgentAgentsPublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAvailablePhoneNumbersNumberType), TypeInfoPropertyName = "GetAgentAvailablePhoneNumbersNumberType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsTestType), TypeInfoPropertyName = "GetAgentTestsTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsStatus), TypeInfoPropertyName = "GetAgentTestRunsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsTestType), TypeInfoPropertyName = "GetAgentTestRunsTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsOutcome), TypeInfoPropertyName = "GetAuditLogsOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrModel), TypeInfoPropertyName = "CreateAsrModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsModel), TypeInfoPropertyName = "CreateTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampModel), TypeInfoPropertyName = "CreateTtsStreamWithTimestampModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampModel), TypeInfoPropertyName = "GetTtsLiveWithTimestampModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelVisibility), TypeInfoPropertyName = "GetModelVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelSortBy), TypeInfoPropertyName = "GetModelSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletPackageResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletPackageResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletPackageResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletPackageResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus), TypeInfoPropertyName = "GetWalletApiCreditResponseBalanceStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponse3))]
    internal sealed partial class SourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateKeyRevokeResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponseKeyType), TypeInfoPropertyName = "GetKeySelfResponseKeyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset), TypeInfoPropertyName = "GetKeySelfResponseSpendLimitReset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseStatus), TypeInfoPropertyName = "GetAgentSessionsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseEndReason), TypeInfoPropertyName = "GetAgentSessionsResponseEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseRejectionReason), TypeInfoPropertyName = "GetAgentSessionsResponseRejectionReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseSource), TypeInfoPropertyName = "GetAgentSessionsResponseSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseDirection), TypeInfoPropertyName = "GetAgentSessionsResponseDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseDialStatus), TypeInfoPropertyName = "GetAgentSessionsResponseDialStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseAnsweredBy), TypeInfoPropertyName = "GetAgentSessionsResponseAnsweredBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.LLMMessageUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ItemsItem), TypeInfoPropertyName = "ItemsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseItemDiscriminatorType), TypeInfoPropertyName = "GetAgentSessionsResponseItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionEngineFallback>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTurn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponse12))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponseStatus), TypeInfoPropertyName = "GetAgentSessionsRecordingResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTransferRecordingEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsEndResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponseStatus), TypeInfoPropertyName = "CreateAgentSessionsAnalysisRerunResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponseStatus), TypeInfoPropertyName = "CreateAgentAgentsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponsePublicationState), TypeInfoPropertyName = "CreateAgentAgentsResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem), TypeInfoPropertyName = "CreateAgentAgentsResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponseStatus), TypeInfoPropertyName = "GetAgentAgentsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponsePublicationState), TypeInfoPropertyName = "GetAgentAgentsResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem), TypeInfoPropertyName = "GetAgentAgentsResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponseStatus), TypeInfoPropertyName = "PatchAgentAgentsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponsePublicationState), TypeInfoPropertyName = "PatchAgentAgentsResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem), TypeInfoPropertyName = "PatchAgentAgentsResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsWidgetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsWidgetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsWidgetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponseStatus), TypeInfoPropertyName = "CreateAgentAgentsCloneResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponsePublicationState), TypeInfoPropertyName = "CreateAgentAgentsCloneResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem), TypeInfoPropertyName = "CreateAgentAgentsCloneResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsConfigResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsConfigResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsConfigResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsConfigResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsConfigResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsConfigResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsConfigResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsConfigResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsConfigResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsConfigResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsConfigResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsConfigResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseType), TypeInfoPropertyName = "CreateAgentAgentsLlmCustomTestResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason), TypeInfoPropertyName = "CreateAgentAgentsLlmCustomTestResponseReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentVersionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsVersionsResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsVersionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsVersionsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsVersionsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsVersionsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsVersionsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDeploymentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentDeployment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDeploymentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDeploymentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDeploymentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDeploymentsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsDeploymentsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentAgentsTestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentAgentsTestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseStatus), TypeInfoPropertyName = "CreateAgentAgentsTestsRunResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseTriggerSource), TypeInfoPropertyName = "CreateAgentAgentsTestsRunResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestToolsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestToolsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestToolsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestToolsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestToolsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestBatchSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseStatus), TypeInfoPropertyName = "GetAgentAgentsTestBatchesResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseTriggerSource), TypeInfoPropertyName = "GetAgentAgentsTestBatchesResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseStatus), TypeInfoPropertyName = "PatchAgentAgentsTestBatchesResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseTriggerSource), TypeInfoPropertyName = "PatchAgentAgentsTestBatchesResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseStatus), TypeInfoPropertyName = "CreateAgentAgentsTestBatchesCancelResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseTriggerSource), TypeInfoPropertyName = "CreateAgentAgentsTestBatchesCancelResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAvailablePhoneNumbersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAvailablePhoneNumbersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAvailablePhoneNumbersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAvailablePhoneNumbersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAvailablePhoneNumbersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAvailablePhoneNumbersResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeSourceSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeSourcesResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeSourcesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeSourcesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeSourcesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeSourcesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeSourcesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeSourcesResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeSourcesResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentKnowledgeSourcesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicDependentAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesAgentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesAgentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesAgentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeSourcesAgentsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeFoldersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicKnowledgeFolder>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeFoldersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeFoldersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeFoldersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentKnowledgeFoldersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeFoldersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeFoldersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeFoldersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeFoldersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeFoldersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentKnowledgeFoldersResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeFoldersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeFoldersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeFoldersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeFoldersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeFoldersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeFoldersResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentKnowledgeFoldersResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentKnowledgeFoldersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseToolType), TypeInfoPropertyName = "CreateAgentToolsResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseMethod), TypeInfoPropertyName = "CreateAgentToolsResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseParameterMode), TypeInfoPropertyName = "CreateAgentToolsResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeader>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseErrorHandling), TypeInfoPropertyName = "CreateAgentToolsResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseExecutionMode), TypeInfoPropertyName = "CreateAgentToolsResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseToolType), TypeInfoPropertyName = "GetAgentToolsResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseMethod), TypeInfoPropertyName = "GetAgentToolsResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseParameterMode), TypeInfoPropertyName = "GetAgentToolsResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseErrorHandling), TypeInfoPropertyName = "GetAgentToolsResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseExecutionMode), TypeInfoPropertyName = "GetAgentToolsResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseToolType), TypeInfoPropertyName = "PatchAgentToolsResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseMethod), TypeInfoPropertyName = "PatchAgentToolsResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseParameterMode), TypeInfoPropertyName = "PatchAgentToolsResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseErrorHandling), TypeInfoPropertyName = "PatchAgentToolsResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseExecutionMode), TypeInfoPropertyName = "PatchAgentToolsResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsTestResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsSigningSecretRotateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsSigningSecretRotateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsSigningSecretRotateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsSigningSecretRotateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsSigningSecretRotateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsSigningSecretRotateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsSigningSecretRotateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretPreviousResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretPreviousResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretPreviousResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretPreviousResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretPreviousResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentToolsSigningSecretPreviousResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsAgentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsAgentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsAgentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsAgentsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponseTestType), TypeInfoPropertyName = "CreateAgentTestsResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponseChannel), TypeInfoPropertyName = "CreateAgentTestsResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponseTestType), TypeInfoPropertyName = "GetAgentTestsResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponseChannel), TypeInfoPropertyName = "GetAgentTestsResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponseTestType), TypeInfoPropertyName = "PatchAgentTestsResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponseChannel), TypeInfoPropertyName = "PatchAgentTestsResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentTestsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRunSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponseTestType), TypeInfoPropertyName = "GetAgentTestRunsResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponseStatus), TypeInfoPropertyName = "GetAgentTestRunsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponseChannel), TypeInfoPropertyName = "GetAgentTestRunsResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponseEndedBy), TypeInfoPropertyName = "GetAgentTestRunsResponseEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestSettingsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestSettingsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestSettingsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestSettingsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestSettingsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestSettingsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestSettingsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestSettingsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestSettingsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestSettingsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestSettingsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestSettingsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestSettingsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestFoldersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicTestFolder>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestFoldersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestFoldersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestFoldersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestFoldersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestFoldersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestFoldersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestFoldersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestFoldersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestFoldersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestFoldersResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestFoldersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestFoldersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestFoldersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestFoldersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestFoldersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestFoldersResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestFoldersResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentTestFoldersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicPhoneNumberEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseProvider), TypeInfoPropertyName = "CreateAgentPhoneNumbersResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseTransferCallerId), TypeInfoPropertyName = "CreateAgentPhoneNumbersResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseCallerIdSyncStatus), TypeInfoPropertyName = "CreateAgentPhoneNumbersResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatus), TypeInfoPropertyName = "CreateAgentPhoneNumbersResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatusReason), TypeInfoPropertyName = "CreateAgentPhoneNumbersResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseProvider), TypeInfoPropertyName = "GetAgentPhoneNumbersResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseTransferCallerId), TypeInfoPropertyName = "GetAgentPhoneNumbersResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseCallerIdSyncStatus), TypeInfoPropertyName = "GetAgentPhoneNumbersResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatus), TypeInfoPropertyName = "GetAgentPhoneNumbersResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatusReason), TypeInfoPropertyName = "GetAgentPhoneNumbersResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseProvider), TypeInfoPropertyName = "PatchAgentPhoneNumbersResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseTransferCallerId), TypeInfoPropertyName = "PatchAgentPhoneNumbersResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseCallerIdSyncStatus), TypeInfoPropertyName = "PatchAgentPhoneNumbersResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatus), TypeInfoPropertyName = "PatchAgentPhoneNumbersResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatusReason), TypeInfoPropertyName = "PatchAgentPhoneNumbersResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentPhoneNumbersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseProvider), TypeInfoPropertyName = "PutAgentPhoneNumbersSipConfigResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseTransferCallerId), TypeInfoPropertyName = "PutAgentPhoneNumbersSipConfigResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatus), TypeInfoPropertyName = "PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatus), TypeInfoPropertyName = "PutAgentPhoneNumbersSipConfigResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatusReason), TypeInfoPropertyName = "PutAgentPhoneNumbersSipConfigResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse9))]
    internal sealed partial class SourceGenerationContextChunk1 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneCallsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentBackgroundSoundsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentBackgroundSoundEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentBackgroundSoundsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentBackgroundSoundsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentBackgroundSoundsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentBackgroundSoundsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentBackgroundSoundsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentBackgroundSoundsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentBackgroundSoundsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentBackgroundSoundsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentBackgroundSoundsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeleteAgentBackgroundSoundsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentLlmModelsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicLLMModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentLlmModelsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentLlmModelsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentLlmModelsResponse4))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAuthTokensResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.ASRSegment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Entity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchPronunciationDictionariesResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeletePronunciationDictionariesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1VersionEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreatePronunciationDictionariesVersionsResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse9))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse10))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse11))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsResponse12))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.DeletePronunciationDictionariesVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryV1CompareRow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetPronunciationDictionariesVersionsCompareResponse6))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseType), TypeInfoPropertyName = "GetModelResponseType2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackModelPayloadModel?), TypeInfoPropertyName = "NullableAgentLLMFallbackModelPayloadModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMFallbackPayloadMode?), TypeInfoPropertyName = "NullableAgentLLMFallbackPayloadMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAsrOverridesPayloadModel?), TypeInfoPropertyName = "NullableAgentSessionAsrOverridesPayloadModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>?), TypeInfoPropertyName = "NullableAnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionOverridesPayloadFirstMessageStart?), TypeInfoPropertyName = "NullableAgentSessionOverridesPayloadFirstMessageStart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionOverridesPayloadLanguage?), TypeInfoPropertyName = "NullableAgentSessionOverridesPayloadLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisCriterionResultResult?), TypeInfoPropertyName = "NullableAgentSessionAnalysisCriterionResultResult2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisDataValueType?), TypeInfoPropertyName = "NullableAgentSessionAnalysisDataValueType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, double?, string>?), TypeInfoPropertyName = "NullableAnyOfBooleanDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisResultStatus?), TypeInfoPropertyName = "NullableAgentSessionAnalysisResultStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineFallbackReason?), TypeInfoPropertyName = "NullableAgentSessionEngineFallbackReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineRefEngine?), TypeInfoPropertyName = "NullableAgentSessionEngineRefEngine2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset?), TypeInfoPropertyName = "NullableAgentBackgroundSoundPayloadPreset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentKeypadInputPatchTerminator?), TypeInfoPropertyName = "NullableAgentKeypadInputPatchTerminator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentOutboundVoicemailPatchAction?), TypeInfoPropertyName = "NullableAgentOutboundVoicemailPatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentReengagePatchExhaustedAction?), TypeInfoPropertyName = "NullableAgentReengagePatchExhaustedAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchType?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchWarmConnect?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchWarmConnect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationPatchAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailurePatchAction?), TypeInfoPropertyName = "NullableAgentTransferOnFailurePatchAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorPatchModel?), TypeInfoPropertyName = "NullableAgentTurnDetectorPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataFieldType?), TypeInfoPropertyName = "NullablePublicAgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage?), TypeInfoPropertyName = "NullablePublicAgentAnalysisSummaryPatchLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrPatchModel?), TypeInfoPropertyName = "NullablePublicAgentAsrPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchEagerness?), TypeInfoPropertyName = "NullablePublicAgentConversationPatchEagerness2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchInterruptionSensitivity?), TypeInfoPropertyName = "NullablePublicAgentConversationPatchInterruptionSensitivity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatchHangupFarewellMode?), TypeInfoPropertyName = "NullablePublicAgentConversationPatchHangupFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackMode?), TypeInfoPropertyName = "NullablePublicAgentLLMFallbackMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMFallbackModelModel?), TypeInfoPropertyName = "NullablePublicAgentLLMFallbackModelModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMPatchModel?), TypeInfoPropertyName = "NullablePublicAgentLLMPatchModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageMode?), TypeInfoPropertyName = "NullablePublicAgentPromptPatchFirstMessageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatchFirstMessageStart?), TypeInfoPropertyName = "NullablePublicAgentPromptPatchFirstMessageStart2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?), TypeInfoPropertyName = "NullablePublicAgentVariablesPatchOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchSpeakingLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchTtsModel?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchEngine?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatchEffect?), TypeInfoPropertyName = "NullablePublicAgentVoicePatchEffect2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode?), TypeInfoPropertyName = "NullablePublicSystemToolsPatchHangUpCallFarewellMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadStatus?), TypeInfoPropertyName = "NullablePublicAgentUpdatePayloadStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item?), TypeInfoPropertyName = "NullablePublicAgentUpdatePayloadOverridesAllowedVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisDataFieldType?), TypeInfoPropertyName = "NullableAgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisSummaryConfigLanguage?), TypeInfoPropertyName = "NullableAgentAnalysisSummaryConfigLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentBackgroundSoundConfigPreset?), TypeInfoPropertyName = "NullableAgentBackgroundSoundConfigPreset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigEagerness?), TypeInfoPropertyName = "NullableAgentConversationConfigEagerness2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigInterruptionSensitivity?), TypeInfoPropertyName = "NullableAgentConversationConfigInterruptionSensitivity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentConversationConfigHangupFarewellMode?), TypeInfoPropertyName = "NullableAgentConversationConfigHangupFarewellMode2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode?), TypeInfoPropertyName = "NullableAgentTransferDestinationAnnouncementMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTransferOnFailureAction?), TypeInfoPropertyName = "NullableAgentTransferOnFailureAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTurnDetectorModel?), TypeInfoPropertyName = "NullableAgentTurnDetectorModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentVariablesConfigOnMissing?), TypeInfoPropertyName = "NullableAgentVariablesConfigOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrConfigModel?), TypeInfoPropertyName = "NullablePublicAgentAsrConfigModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigSpeakingLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigEngine?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigEngine2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoiceConfigEffect?), TypeInfoPropertyName = "NullablePublicAgentVoiceConfigEffect2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunTestType?), TypeInfoPropertyName = "NullablePublicAgentTestRunTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunStatus?), TypeInfoPropertyName = "NullablePublicAgentTestRunStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunChannel?), TypeInfoPropertyName = "NullablePublicAgentTestRunChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunEndedBy?), TypeInfoPropertyName = "NullablePublicAgentTestRunEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestRunLLMChargeParticipant?), TypeInfoPropertyName = "NullablePublicAgentTestRunLLMChargeParticipant2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestToolType?), TypeInfoPropertyName = "NullablePublicAgentTestToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestToolChannel?), TypeInfoPropertyName = "NullablePublicAgentTestToolChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchSummaryStatus?), TypeInfoPropertyName = "NullablePublicAgentTestBatchSummaryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTestBatchSummaryTriggerSource?), TypeInfoPropertyName = "NullablePublicAgentTestBatchSummaryTriggerSource2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityProvider?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatus?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport?), TypeInfoPropertyName = "NullablePublicSipNumberImportPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId?), TypeInfoPropertyName = "NullablePublicPhoneNumberUpdatePayloadTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport?), TypeInfoPropertyName = "NullablePublicSipNumberConfigPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMModelId?), TypeInfoPropertyName = "NullablePublicLLMModelId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel?), TypeInfoPropertyName = "NullablePublicLLMTestJudgeLevelLevel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1ActorType?), TypeInfoPropertyName = "NullableAuditLogV1ActorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AuditLogV1EventOutcome?), TypeInfoPropertyName = "NullableAuditLogV1EventOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryItemPayloadType?), TypeInfoPropertyName = "NullablePronunciationDictionaryItemPayloadType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1ItemType?), TypeInfoPropertyName = "NullablePronunciationDictionaryV1ItemType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowType?), TypeInfoPropertyName = "NullablePronunciationDictionaryV1CompareRowType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowStatus?), TypeInfoPropertyName = "NullablePronunciationDictionaryV1CompareRowStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PronunciationDictionaryV1CompareRowBaseType?), TypeInfoPropertyName = "NullablePronunciationDictionaryV1CompareRowBaseType2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelRequestVisibility?), TypeInfoPropertyName = "NullableCreateModelRequestVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]>?), TypeInfoPropertyName = "NullableAnyOfIListByteArrayByteArray2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>?), TypeInfoPropertyName = "NullableAnyOfIListStringString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchModelRequestVisibility?), TypeInfoPropertyName = "NullablePatchModelRequestVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsPublicationState?), TypeInfoPropertyName = "NullableGetAgentAgentsPublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAvailablePhoneNumbersNumberType?), TypeInfoPropertyName = "NullableGetAgentAvailablePhoneNumbersNumberType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsTestType?), TypeInfoPropertyName = "NullableGetAgentTestsTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsStatus?), TypeInfoPropertyName = "NullableGetAgentTestRunsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsTestType?), TypeInfoPropertyName = "NullableGetAgentTestRunsTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAuditLogsOutcome?), TypeInfoPropertyName = "NullableGetAuditLogsOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAsrModel?), TypeInfoPropertyName = "NullableCreateAsrModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsModel?), TypeInfoPropertyName = "NullableCreateTtsModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateTtsStreamWithTimestampModel?), TypeInfoPropertyName = "NullableCreateTtsStreamWithTimestampModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampModel?), TypeInfoPropertyName = "NullableGetTtsLiveWithTimestampModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelVisibility?), TypeInfoPropertyName = "NullableGetModelVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelSortBy?), TypeInfoPropertyName = "NullableGetModelSortBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus?), TypeInfoPropertyName = "NullableGetWalletApiCreditResponseBalanceStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponseKeyType?), TypeInfoPropertyName = "NullableGetKeySelfResponseKeyType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset?), TypeInfoPropertyName = "NullableGetKeySelfResponseSpendLimitReset2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseStatus?), TypeInfoPropertyName = "NullableGetAgentSessionsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseEndReason?), TypeInfoPropertyName = "NullableGetAgentSessionsResponseEndReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseRejectionReason?), TypeInfoPropertyName = "NullableGetAgentSessionsResponseRejectionReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseSource?), TypeInfoPropertyName = "NullableGetAgentSessionsResponseSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseDirection?), TypeInfoPropertyName = "NullableGetAgentSessionsResponseDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseDialStatus?), TypeInfoPropertyName = "NullableGetAgentSessionsResponseDialStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseAnsweredBy?), TypeInfoPropertyName = "NullableGetAgentSessionsResponseAnsweredBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.ItemsItem?), TypeInfoPropertyName = "NullableItemsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsResponseItemDiscriminatorType?), TypeInfoPropertyName = "NullableGetAgentSessionsResponseItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentSessionsRecordingResponseStatus?), TypeInfoPropertyName = "NullableGetAgentSessionsRecordingResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentSessionsAnalysisRerunResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentAgentsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponsePublicationState?), TypeInfoPropertyName = "NullableCreateAgentAgentsResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem?), TypeInfoPropertyName = "NullableCreateAgentAgentsResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponseStatus?), TypeInfoPropertyName = "NullableGetAgentAgentsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponsePublicationState?), TypeInfoPropertyName = "NullableGetAgentAgentsResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem?), TypeInfoPropertyName = "NullableGetAgentAgentsResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponseStatus?), TypeInfoPropertyName = "NullablePatchAgentAgentsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponsePublicationState?), TypeInfoPropertyName = "NullablePatchAgentAgentsResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem?), TypeInfoPropertyName = "NullablePatchAgentAgentsResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentAgentsCloneResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponsePublicationState?), TypeInfoPropertyName = "NullableCreateAgentAgentsCloneResponsePublicationState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem?), TypeInfoPropertyName = "NullableCreateAgentAgentsCloneResponseOverridesAllowedItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseType?), TypeInfoPropertyName = "NullableCreateAgentAgentsLlmCustomTestResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason?), TypeInfoPropertyName = "NullableCreateAgentAgentsLlmCustomTestResponseReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentAgentsTestsRunResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseTriggerSource?), TypeInfoPropertyName = "NullableCreateAgentAgentsTestsRunResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseStatus?), TypeInfoPropertyName = "NullableGetAgentAgentsTestBatchesResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseTriggerSource?), TypeInfoPropertyName = "NullableGetAgentAgentsTestBatchesResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseStatus?), TypeInfoPropertyName = "NullablePatchAgentAgentsTestBatchesResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseTriggerSource?), TypeInfoPropertyName = "NullablePatchAgentAgentsTestBatchesResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentAgentsTestBatchesCancelResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseTriggerSource?), TypeInfoPropertyName = "NullableCreateAgentAgentsTestBatchesCancelResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseToolType?), TypeInfoPropertyName = "NullableCreateAgentToolsResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseMethod?), TypeInfoPropertyName = "NullableCreateAgentToolsResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseParameterMode?), TypeInfoPropertyName = "NullableCreateAgentToolsResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseErrorHandling?), TypeInfoPropertyName = "NullableCreateAgentToolsResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentToolsResponseExecutionMode?), TypeInfoPropertyName = "NullableCreateAgentToolsResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseToolType?), TypeInfoPropertyName = "NullableGetAgentToolsResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseMethod?), TypeInfoPropertyName = "NullableGetAgentToolsResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseParameterMode?), TypeInfoPropertyName = "NullableGetAgentToolsResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseErrorHandling?), TypeInfoPropertyName = "NullableGetAgentToolsResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentToolsResponseExecutionMode?), TypeInfoPropertyName = "NullableGetAgentToolsResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseToolType?), TypeInfoPropertyName = "NullablePatchAgentToolsResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseMethod?), TypeInfoPropertyName = "NullablePatchAgentToolsResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseParameterMode?), TypeInfoPropertyName = "NullablePatchAgentToolsResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseErrorHandling?), TypeInfoPropertyName = "NullablePatchAgentToolsResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentToolsResponseExecutionMode?), TypeInfoPropertyName = "NullablePatchAgentToolsResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponseTestType?), TypeInfoPropertyName = "NullableCreateAgentTestsResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentTestsResponseChannel?), TypeInfoPropertyName = "NullableCreateAgentTestsResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponseTestType?), TypeInfoPropertyName = "NullableGetAgentTestsResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestsResponseChannel?), TypeInfoPropertyName = "NullableGetAgentTestsResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponseTestType?), TypeInfoPropertyName = "NullablePatchAgentTestsResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentTestsResponseChannel?), TypeInfoPropertyName = "NullablePatchAgentTestsResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponseTestType?), TypeInfoPropertyName = "NullableGetAgentTestRunsResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponseStatus?), TypeInfoPropertyName = "NullableGetAgentTestRunsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponseChannel?), TypeInfoPropertyName = "NullableGetAgentTestRunsResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentTestRunsResponseEndedBy?), TypeInfoPropertyName = "NullableGetAgentTestRunsResponseEndedBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseProvider?), TypeInfoPropertyName = "NullableCreateAgentPhoneNumbersResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseTransferCallerId?), TypeInfoPropertyName = "NullableCreateAgentPhoneNumbersResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableCreateAgentPhoneNumbersResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatus?), TypeInfoPropertyName = "NullableCreateAgentPhoneNumbersResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatusReason?), TypeInfoPropertyName = "NullableCreateAgentPhoneNumbersResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseProvider?), TypeInfoPropertyName = "NullableGetAgentPhoneNumbersResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseTransferCallerId?), TypeInfoPropertyName = "NullableGetAgentPhoneNumbersResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableGetAgentPhoneNumbersResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatus?), TypeInfoPropertyName = "NullableGetAgentPhoneNumbersResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatusReason?), TypeInfoPropertyName = "NullableGetAgentPhoneNumbersResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseProvider?), TypeInfoPropertyName = "NullablePatchAgentPhoneNumbersResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseTransferCallerId?), TypeInfoPropertyName = "NullablePatchAgentPhoneNumbersResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullablePatchAgentPhoneNumbersResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatus?), TypeInfoPropertyName = "NullablePatchAgentPhoneNumbersResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatusReason?), TypeInfoPropertyName = "NullablePatchAgentPhoneNumbersResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseProvider?), TypeInfoPropertyName = "NullablePutAgentPhoneNumbersSipConfigResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseTransferCallerId?), TypeInfoPropertyName = "NullablePutAgentPhoneNumbersSipConfigResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullablePutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatus?), TypeInfoPropertyName = "NullablePutAgentPhoneNumbersSipConfigResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatusReason?), TypeInfoPropertyName = "NullablePutAgentPhoneNumbersSipConfigResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponse?), TypeInfoPropertyName = "NullableGetTtsLiveWithTimestampResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetTtsLiveWithTimestampResponseDiscriminatorEvent?), TypeInfoPropertyName = "NullableGetTtsLiveWithTimestampResponseDiscriminatorEvent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseType?), TypeInfoPropertyName = "NullableCreateModelResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseTrainMode?), TypeInfoPropertyName = "NullableCreateModelResponseTrainMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseState?), TypeInfoPropertyName = "NullableCreateModelResponseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseVisibility?), TypeInfoPropertyName = "NullableCreateModelResponseVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponseTakedownCategory?), TypeInfoPropertyName = "NullableCreateModelResponseTakedownCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateModelResponsePvcReleaseState?), TypeInfoPropertyName = "NullableCreateModelResponsePvcReleaseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseType?), TypeInfoPropertyName = "NullableGetModelResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseTrainMode?), TypeInfoPropertyName = "NullableGetModelResponseTrainMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseState?), TypeInfoPropertyName = "NullableGetModelResponseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseVisibility?), TypeInfoPropertyName = "NullableGetModelResponseVisibility2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponseTakedownCategory?), TypeInfoPropertyName = "NullableGetModelResponseTakedownCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetModelResponsePvcReleaseState?), TypeInfoPropertyName = "NullableGetModelResponsePvcReleaseState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentLLMFallbackModelPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisDataValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisCriterionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.LLMMessageTokenCost>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionRecordingTrackEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntityOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOptionPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentReengageStepPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestinationPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentLLMFallbackModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicPostCallWebhookPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestination>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOption>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentLLMFallbackModelRedacted>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentReengageStep>))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallAssertion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestReferencedTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestSuccessCondition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolMock>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestMessagePayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolParameter>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicLLMTestJudgeLevel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryItemPayload>))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.LLMMessageUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionEngineFallback>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTurn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferRecordingEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem>))]
    internal sealed partial class SourceGenerationContextChunk2 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentVersionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentDeployment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeSourceSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicDependentAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicKnowledgeFolder>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicToolHeader>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicTestFolder>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicPhoneNumberEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentBackgroundSoundEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicLLMModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AuditLogV1Event>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ASRSegment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Entity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1VersionEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PronunciationDictionaryV1CompareRow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.VoiceDesignCandidate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ModelEntity>))]
    internal sealed partial class SourceGenerationContextChunk3 : global::System.Text.Json.Serialization.JsonSerializerContext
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
            options.Converters.Add(new global::FishAudio.JsonConverters.ItemsItemJsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.GetTtsLiveWithTimestampResponseJsonConverter());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, double?, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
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
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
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

                    || typeToConvert == typeof(global::FishAudio.AgentLLMFallbackModelPayloadModel)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMFallbackModelPayloadModel?)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMFallbackPayloadMode)

                    || typeToConvert == typeof(global::FishAudio.AgentLLMFallbackPayloadMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAsrOverridesPayloadModel)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAsrOverridesPayloadModel?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionOverridesPayloadFirstMessageStart)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionOverridesPayloadFirstMessageStart?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionOverridesPayloadLanguage)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionOverridesPayloadLanguage?)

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

                    || typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset)

                    || typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset?)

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

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferOnFailurePatchAction)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferOnFailurePatchAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentTurnDetectorPatchModel)

                    || typeToConvert == typeof(global::FishAudio.AgentTurnDetectorPatchModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisDataFieldType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisDataFieldType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage?)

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

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchSpeakingLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchTtsModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchTtsModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEngine)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEngine?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEffect)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoicePatchEffect?)

                    || typeToConvert == typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode)

                    || typeToConvert == typeof(global::FishAudio.PublicSystemToolsPatchHangUpCallFarewellMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentUpdatePayloadOverridesAllowedVariant1Item?)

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

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferOnFailureAction)

                    || typeToConvert == typeof(global::FishAudio.AgentTransferOnFailureAction?)

                    || typeToConvert == typeof(global::FishAudio.AgentTurnDetectorModel)

                    || typeToConvert == typeof(global::FishAudio.AgentTurnDetectorModel?)

                    || typeToConvert == typeof(global::FishAudio.AgentVariablesConfigOnMissing)

                    || typeToConvert == typeof(global::FishAudio.AgentVariablesConfigOnMissing?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAsrConfigModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAsrConfigModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigSpeakingLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigTtsModel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEngine)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEngine?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEffect)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEffect?)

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

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunTestType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunTestType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunChannel)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunChannel?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunEndedBy)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTestRunEndedBy?)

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

                    || typeToConvert == typeof(global::FishAudio.PublicLLMModelId)

                    || typeToConvert == typeof(global::FishAudio.PublicLLMModelId?)

                    || typeToConvert == typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel)

                    || typeToConvert == typeof(global::FishAudio.PublicLLMTestJudgeLevelLevel?)

                    || typeToConvert == typeof(global::FishAudio.AuditLogV1ActorType)

                    || typeToConvert == typeof(global::FishAudio.AuditLogV1ActorType?)

                    || typeToConvert == typeof(global::FishAudio.AuditLogV1EventOutcome)

                    || typeToConvert == typeof(global::FishAudio.AuditLogV1EventOutcome?)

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

                    || typeToConvert == typeof(global::FishAudio.CreateModelRequestVisibility)

                    || typeToConvert == typeof(global::FishAudio.CreateModelRequestVisibility?)

                    || typeToConvert == typeof(global::FishAudio.PatchModelRequestVisibility)

                    || typeToConvert == typeof(global::FishAudio.PatchModelRequestVisibility?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsPublicationState)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsPublicationState?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAvailablePhoneNumbersNumberType)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAvailablePhoneNumbersNumberType?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestsTestType)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestsTestType?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsTestType)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsTestType?)

                    || typeToConvert == typeof(global::FishAudio.GetAuditLogsOutcome)

                    || typeToConvert == typeof(global::FishAudio.GetAuditLogsOutcome?)

                    || typeToConvert == typeof(global::FishAudio.CreateAsrModel)

                    || typeToConvert == typeof(global::FishAudio.CreateAsrModel?)

                    || typeToConvert == typeof(global::FishAudio.CreateTtsModel)

                    || typeToConvert == typeof(global::FishAudio.CreateTtsModel?)

                    || typeToConvert == typeof(global::FishAudio.CreateTtsStreamWithTimestampModel)

                    || typeToConvert == typeof(global::FishAudio.CreateTtsStreamWithTimestampModel?)

                    || typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampModel)

                    || typeToConvert == typeof(global::FishAudio.GetTtsLiveWithTimestampModel?)

                    || typeToConvert == typeof(global::FishAudio.GetModelVisibility)

                    || typeToConvert == typeof(global::FishAudio.GetModelVisibility?)

                    || typeToConvert == typeof(global::FishAudio.GetModelSortBy)

                    || typeToConvert == typeof(global::FishAudio.GetModelSortBy?)

                    || typeToConvert == typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus)

                    || typeToConvert == typeof(global::FishAudio.GetWalletApiCreditResponseBalanceStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetKeySelfResponseKeyType)

                    || typeToConvert == typeof(global::FishAudio.GetKeySelfResponseKeyType?)

                    || typeToConvert == typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset)

                    || typeToConvert == typeof(global::FishAudio.GetKeySelfResponseSpendLimitReset?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseEndReason)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseEndReason?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseRejectionReason)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseRejectionReason?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseSource)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseSource?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseDirection)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseDirection?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseDialStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseDialStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseAnsweredBy)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseAnsweredBy?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseItemDiscriminatorType)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseItemDiscriminatorType?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsRecordingResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentSessionsRecordingResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponsePublicationState)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponsePublicationState?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponsePublicationState)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponsePublicationState?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponsePublicationState)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponsePublicationState?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponsePublicationState)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponsePublicationState?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseType)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseType?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseTriggerSource)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseTriggerSource?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentTestsResponseTestType)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentTestsResponseTestType?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentTestsResponseChannel)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentTestsResponseChannel?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestsResponseTestType)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestsResponseTestType?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestsResponseChannel)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestsResponseChannel?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentTestsResponseTestType)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentTestsResponseTestType?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentTestsResponseChannel)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentTestsResponseChannel?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseTestType)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseTestType?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseChannel)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseChannel?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseEndedBy)

                    || typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseEndedBy?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatusReason?)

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

                if (typeToConvert == typeof(global::FishAudio.AgentLLMFallbackModelPayloadModel))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMFallbackModelPayloadModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMFallbackModelPayloadModel?))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMFallbackModelPayloadModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMFallbackPayloadMode))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMFallbackPayloadModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentLLMFallbackPayloadMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentLLMFallbackPayloadModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAsrOverridesPayloadModel))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAsrOverridesPayloadModelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAsrOverridesPayloadModel?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAsrOverridesPayloadModelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionOverridesPayloadFirstMessageStart))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionOverridesPayloadFirstMessageStartJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionOverridesPayloadFirstMessageStart?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionOverridesPayloadFirstMessageStartNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionOverridesPayloadLanguage))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionOverridesPayloadLanguageJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionOverridesPayloadLanguage?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionOverridesPayloadLanguageNullableJsonConverter();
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

                if (typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset))
                {
                    return new global::FishAudio.JsonConverters.AgentBackgroundSoundPayloadPresetJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentBackgroundSoundPayloadPreset?))
                {
                    return new global::FishAudio.JsonConverters.AgentBackgroundSoundPayloadPresetNullableJsonConverter();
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

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchAnnouncementModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationPatchAnnouncementMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationPatchAnnouncementModeNullableJsonConverter();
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

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVariablesPatchOnMissingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVariablesPatchOnMissingNullableJsonConverter();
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

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationAnnouncementModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentTransferDestinationAnnouncementMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentTransferDestinationAnnouncementModeNullableJsonConverter();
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

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEffect))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigEffectJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVoiceConfigEffect?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVoiceConfigEffectNullableJsonConverter();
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

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsPublicationState))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsPublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsPublicationState?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsPublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAvailablePhoneNumbersNumberType))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAvailablePhoneNumbersNumberTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAvailablePhoneNumbersNumberType?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAvailablePhoneNumbersNumberTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestsTestType))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestsTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestsTestType?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestsTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsTestType))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsTestType?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsTestTypeNullableJsonConverter();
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

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseEndReason))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseEndReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseEndReason?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseEndReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseRejectionReason))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseRejectionReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseRejectionReason?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseRejectionReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseSource))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseSource?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseDirection))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseDirectionJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseDirection?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseDirectionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseDialStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseDialStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseDialStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseDialStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseAnsweredBy))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseAnsweredByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseAnsweredBy?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseAnsweredByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseItemDiscriminatorType))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsResponseItemDiscriminatorType?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsResponseItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsRecordingResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsRecordingResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentSessionsRecordingResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentSessionsRecordingResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentSessionsAnalysisRerunResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentSessionsAnalysisRerunResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentSessionsAnalysisRerunResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponsePublicationState))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsResponsePublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponsePublicationState?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsResponsePublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsResponseOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsResponseOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponsePublicationState))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsResponsePublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponsePublicationState?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsResponsePublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsResponseOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsResponseOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponsePublicationState))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsResponsePublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponsePublicationState?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsResponsePublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsResponseOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsResponseOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsCloneResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsCloneResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponsePublicationState))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsCloneResponsePublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponsePublicationState?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsCloneResponsePublicationStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsCloneResponseOverridesAllowedItemJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsCloneResponseOverridesAllowedItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseType))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsLlmCustomTestResponseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseType?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsLlmCustomTestResponseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsLlmCustomTestResponseReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsLlmCustomTestResponseReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsTestsRunResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsTestsRunResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsTestsRunResponseTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestsRunResponseTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsTestsRunResponseTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsTestBatchesResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsTestBatchesResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsTestBatchesResponseTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsTestBatchesResponseTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsTestBatchesResponseTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsTestBatchesResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsTestBatchesResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsTestBatchesResponseTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentAgentsTestBatchesResponseTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentAgentsTestBatchesResponseTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsTestBatchesCancelResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsTestBatchesCancelResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseTriggerSource))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsTestBatchesCancelResponseTriggerSourceJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseTriggerSource?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentAgentsTestBatchesCancelResponseTriggerSourceNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentToolsResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentToolsResponseExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentToolsResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentToolsResponseExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentToolsResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentToolsResponseExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentTestsResponseTestType))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentTestsResponseTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentTestsResponseTestType?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentTestsResponseTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentTestsResponseChannel))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentTestsResponseChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentTestsResponseChannel?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentTestsResponseChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestsResponseTestType))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestsResponseTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestsResponseTestType?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestsResponseTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestsResponseChannel))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestsResponseChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestsResponseChannel?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestsResponseChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentTestsResponseTestType))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentTestsResponseTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentTestsResponseTestType?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentTestsResponseTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentTestsResponseChannel))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentTestsResponseChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentTestsResponseChannel?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentTestsResponseChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseTestType))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsResponseTestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseTestType?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsResponseTestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseChannel))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsResponseChannelJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseChannel?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsResponseChannelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseEndedBy))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsResponseEndedByJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentTestRunsResponseEndedBy?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentTestRunsResponseEndedByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.CreateAgentPhoneNumbersResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.CreateAgentPhoneNumbersResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentPhoneNumbersResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentPhoneNumbersResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PatchAgentPhoneNumbersResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.PatchAgentPhoneNumbersResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PutAgentPhoneNumbersSipConfigResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.PutAgentPhoneNumbersSipConfigResponseStatusReasonNullableJsonConverter();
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
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[4];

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
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}