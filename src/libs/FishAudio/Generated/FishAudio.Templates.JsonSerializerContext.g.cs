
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>), TypeInfoPropertyName = "AnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentPromptPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVoicePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAsrPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentConversationPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentGuardrailsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentContextPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentLLMPatch))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisCriterion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataFieldType), TypeInfoPropertyName = "PublicAgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage), TypeInfoPropertyName = "PublicAgentAnalysisSummaryPatchLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolsPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentWebhooksPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentKnowledgeBasePatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing), TypeInfoPropertyName = "PublicAgentVariablesPatchOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicConversationInitWebhookPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicPostCallWebhookPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPostCallWebhookPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentTestSuccessCondition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentTestSuccessCondition))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisDataFieldType?), TypeInfoPropertyName = "NullablePublicAgentAnalysisDataFieldType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage?), TypeInfoPropertyName = "NullablePublicAgentAnalysisSummaryPatchLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?), TypeInfoPropertyName = "NullablePublicAgentVariablesPatchOnMissing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateSummaryDirection?), TypeInfoPropertyName = "NullablePublicAgentTemplateSummaryDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage?), TypeInfoPropertyName = "NullablePublicAgentTemplateSummaryLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicTemplateConfigMode?), TypeInfoPropertyName = "NullablePublicTemplateConfigMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponseDirection?), TypeInfoPropertyName = "NullableAgentsTemplatesGetResponseDirection2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage?), TypeInfoPropertyName = "NullableAgentsTemplatesGetResponseLanguage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentKeypadMenuOptionPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentReengageStepPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTransferDestinationPatch>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentLLMFallbackModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentAdditionalVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentAnalysisCriterion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicPostCallWebhookPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestSuccessCondition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummaryLanguage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTemplateTest>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentsTemplatesGetResponseLanguage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTemplateField>))]
    internal sealed partial class TemplatesSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TemplatesSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static TemplatesSourceGenerationContext Default { get; } = new(DefaultOptions);

        private TemplatesSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, double?, string>());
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
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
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
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, double?, string>());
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
                    typeToConvert == typeof(global::FishAudio.AgentAdditionalVoiceLanguage)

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

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisDataFieldType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisDataFieldType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentAnalysisSummaryPatchLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryDirection)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryDirection?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentTemplateSummaryLanguage?)

                    || typeToConvert == typeof(global::FishAudio.PublicTemplateConfigMode)

                    || typeToConvert == typeof(global::FishAudio.PublicTemplateConfigMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseDirection)

                    || typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseDirection?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage)

                    || typeToConvert == typeof(global::FishAudio.AgentsTemplatesGetResponseLanguage?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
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

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVariablesPatchOnMissingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentVariablesPatchOnMissing?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentVariablesPatchOnMissingNullableJsonConverter();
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
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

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
                    0 => new TemplatesSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}