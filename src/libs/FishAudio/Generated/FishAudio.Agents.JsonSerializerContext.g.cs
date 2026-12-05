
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMParallelPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentLLMTimeoutsPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>), TypeInfoPropertyName = "AnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsCloneRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsPublishRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.CreateAgentAgentsVersionsRollbackRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsPublicationState), TypeInfoPropertyName = "GetAgentAgentsPublicationState2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>?), TypeInfoPropertyName = "NullableAnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentAgentsPublicationState?), TypeInfoPropertyName = "NullableGetAgentAgentsPublicationState2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CreateAgentAgentsResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.GetAgentAgentsResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PatchAgentAgentsResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentVersionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentDeployment>))]
    internal sealed partial class AgentsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static AgentsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private AgentsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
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
                    typeToConvert == typeof(global::FishAudio.PublicAgentEntityStatus)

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

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsPublicationState)

                    || typeToConvert == typeof(global::FishAudio.GetAgentAgentsPublicationState?)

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

                    || typeToConvert == typeof(global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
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

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsPublicationState))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsPublicationStateJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.GetAgentAgentsPublicationState?))
                {
                    return new global::FishAudio.JsonConverters.GetAgentAgentsPublicationStateNullableJsonConverter();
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
                    0 => new AgentsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}