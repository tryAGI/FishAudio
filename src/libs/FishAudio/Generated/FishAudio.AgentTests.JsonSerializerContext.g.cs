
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.JsonValue))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>), TypeInfoPropertyName = "AnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmCustomRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointErrorType), TypeInfoPropertyName = "AgentSessionLlmEndpointErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason), TypeInfoPropertyName = "AgentSessionLlmEndpointErrorReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmFallback))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmModelRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmFallbackReason), TypeInfoPropertyName = "AgentSessionLlmFallbackReason2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListTestType), TypeInfoPropertyName = "AgentsTestsListTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListStatus), TypeInfoPropertyName = "AgentsTestsRunsListStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListTestType), TypeInfoPropertyName = "AgentsTestsRunsListTestType2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>?), TypeInfoPropertyName = "NullableAnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointErrorType?), TypeInfoPropertyName = "NullableAgentSessionLlmEndpointErrorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason?), TypeInfoPropertyName = "NullableAgentSessionLlmEndpointErrorReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionLlmFallbackReason?), TypeInfoPropertyName = "NullableAgentSessionLlmFallbackReason2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsListTestType?), TypeInfoPropertyName = "NullableAgentsTestsListTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListStatus?), TypeInfoPropertyName = "NullableAgentsTestsRunsListStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsRunsListTestType?), TypeInfoPropertyName = "NullableAgentsTestsRunsListTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsTestsBatchesCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCreateResponseTriggerSource?), TypeInfoPropertyName = "NullableAgentsTestsBatchesCreateResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsTestsBatchesGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesGetResponseTriggerSource?), TypeInfoPropertyName = "NullableAgentsTestsBatchesGetResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseStatus?), TypeInfoPropertyName = "NullableAgentsTestsBatchesUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesUpdateResponseTriggerSource?), TypeInfoPropertyName = "NullableAgentsTestsBatchesUpdateResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponseStatus?), TypeInfoPropertyName = "NullableAgentsTestsBatchesCancelResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsBatchesCancelResponseTriggerSource?), TypeInfoPropertyName = "NullableAgentsTestsBatchesCancelResponseTriggerSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponseTestType?), TypeInfoPropertyName = "NullableAgentsTestsCreateResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsCreateResponseChannel?), TypeInfoPropertyName = "NullableAgentsTestsCreateResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponseTestType?), TypeInfoPropertyName = "NullableAgentsTestsGetResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsGetResponseChannel?), TypeInfoPropertyName = "NullableAgentsTestsGetResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponseTestType?), TypeInfoPropertyName = "NullableAgentsTestsUpdateResponseTestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsTestsUpdateResponseChannel?), TypeInfoPropertyName = "NullableAgentsTestsUpdateResponseChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestTranscriptMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallRecord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestAssertionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestConditionResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmEndpointError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionLlmFallback>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestMockGap>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunLLMCharge>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestToolChannel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolCallAssertion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestReferencedTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestSuccessCondition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolMock>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestMessagePayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentTestToolParameter>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestBatchSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentTestRunSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicTestFolder>))]
    internal sealed partial class AgentTestsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentTestsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static AgentTestsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private AgentTestsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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
                    typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorType)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorType?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmEndpointErrorReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmFallbackReason)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionLlmFallbackReason?)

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

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsListTestType)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsListTestType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListTestType)

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsRunsListTestType?)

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

                    || typeToConvert == typeof(global::FishAudio.AgentsTestsUpdateResponseChannel?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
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
                    0 => new AgentTestsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}