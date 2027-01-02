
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>), TypeInfoPropertyName = "AnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisDataValue))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisDataValueType), TypeInfoPropertyName = "AgentSessionAnalysisDataValueType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, double?, string>), TypeInfoPropertyName = "AnyOfBooleanDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisDataValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisDataField>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisDataField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisDataFieldType), TypeInfoPropertyName = "AgentAnalysisDataFieldType2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsStatus), TypeInfoPropertyName = "GetAgentCampaignsContactsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsExportStatus), TypeInfoPropertyName = "GetAgentCampaignsExportStatus2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<string, int?, double?, bool?>?), TypeInfoPropertyName = "NullableAnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentSessionAnalysisDataValueType?), TypeInfoPropertyName = "NullableAgentSessionAnalysisDataValueType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, double?, string>?), TypeInfoPropertyName = "NullableAnyOfBooleanDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentAnalysisDataFieldType?), TypeInfoPropertyName = "NullableAgentAnalysisDataFieldType2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsContactsStatus?), TypeInfoPropertyName = "NullableGetAgentCampaignsContactsStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.GetAgentCampaignsExportStatus?), TypeInfoPropertyName = "NullableGetAgentCampaignsExportStatus2")]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentSessionAnalysisDataValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentAnalysisDataField>))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignCallResultCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignAttemptCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignHourCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignNotAnsweredCount>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignContactEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignContactRejection>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.CampaignCall>))]
    internal sealed partial class CampaignsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static CampaignsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private CampaignsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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
                    typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisDataValueType)

                    || typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisDataValueType?)

                    || typeToConvert == typeof(global::FishAudio.AgentAnalysisDataFieldType)

                    || typeToConvert == typeof(global::FishAudio.AgentAnalysisDataFieldType?)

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

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsStatus?)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsExportStatus)

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsExportStatus?)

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

                    || typeToConvert == typeof(global::FishAudio.GetAgentCampaignsContactsResponseStatus?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisDataValueType))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAnalysisDataValueTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentSessionAnalysisDataValueType?))
                {
                    return new global::FishAudio.JsonConverters.AgentSessionAnalysisDataValueTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentAnalysisDataFieldType))
                {
                    return new global::FishAudio.JsonConverters.AgentAnalysisDataFieldTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentAnalysisDataFieldType?))
                {
                    return new global::FishAudio.JsonConverters.AgentAnalysisDataFieldTypeNullableJsonConverter();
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
                    0 => new CampaignsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}