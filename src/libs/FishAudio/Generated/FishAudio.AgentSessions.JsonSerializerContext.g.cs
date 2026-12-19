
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmEndpointError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmFallback>))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsSessionsCreateResponse9))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionDeleteResultOutcome?), TypeInfoPropertyName = "NullableAgentSessionDeleteResultOutcome2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisCriterionResultResult?), TypeInfoPropertyName = "NullableAgentSessionAnalysisCriterionResultResult2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisDataValueType?), TypeInfoPropertyName = "NullableAgentSessionAnalysisDataValueType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, double?, string>?), TypeInfoPropertyName = "NullableAnyOfBooleanDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisResultStatus?), TypeInfoPropertyName = "NullableAgentSessionAnalysisResultStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionEngineFallbackReason?), TypeInfoPropertyName = "NullableAgentSessionEngineFallbackReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.AgentSessionEngineRefEngine?, string>?), TypeInfoPropertyName = "NullableAnyOfAgentSessionEngineRefEngineString2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentLLMFallbackModelPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisDataValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisCriterionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.LLMMessageTokenCost>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionRecordingTrackEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmEndpointError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmFallback>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionDeleteResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionSilenceWindow>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.LLMMessageUsage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionEngineFallback>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTurn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionTransferRecordingEntity>))]
    internal sealed partial class AgentSessionsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentSessionsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static AgentSessionsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private AgentSessionsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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
            options.Converters.Add(new global::FishAudio.JsonConverters.ItemsItemJsonConverter());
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
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, string>());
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
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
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

                    || typeToConvert == typeof(global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus?);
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
                    0 => new AgentSessionsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}