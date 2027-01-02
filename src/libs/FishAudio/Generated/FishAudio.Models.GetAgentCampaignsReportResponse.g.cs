
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// What a campaign's calls reached and what came of its contacts. A<br/>
    /// removed contact leaves the contact counts. One removed after the content<br/>
    /// of its call was gone stays in them: what it was counted as cannot be<br/>
    /// taken out any more. The calls of a removed contact stay in the call<br/>
    /// counts.
    /// </summary>
    public sealed partial class GetAgentCampaignsReportResponse
    {
        /// <summary>
        /// Contacts called at least once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("called")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Called { get; set; }

        /// <summary>
        /// Contacts a person answered at least once, whatever their status now: one waiting for a callback and one who asked not to be called again are among them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("answered")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Answered { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_results")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignCallResultCount> CallResults { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls_by_attempt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignAttemptCount> CallsByAttempt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls_by_hour")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignHourCount> CallsByHour { get; set; }

        /// <summary>
        /// The data fields of the agent's published post-call analysis: what the campaign's `contact_fields` can name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis_fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisDataField> AnalysisFields { get; set; }

        /// <summary>
        /// The contacts a person answered, by what their last such call was<br/>
        /// sorted into. Each is in one place.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcomes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CampaignOutcomeCounts Outcomes { get; set; }

        /// <summary>
        /// The contacts no person has answered, by whether a call was placed to them and by their status. With `answered` they are every contact of the campaign.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_answered")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignNotAnsweredCount> NotAnswered { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentCampaignsReportResponse" /> class.
        /// </summary>
        /// <param name="called">
        /// Contacts called at least once.
        /// </param>
        /// <param name="answered">
        /// Contacts a person answered at least once, whatever their status now: one waiting for a callback and one who asked not to be called again are among them.
        /// </param>
        /// <param name="callResults"></param>
        /// <param name="callsByAttempt"></param>
        /// <param name="callsByHour"></param>
        /// <param name="analysisFields">
        /// The data fields of the agent's published post-call analysis: what the campaign's `contact_fields` can name.
        /// </param>
        /// <param name="outcomes">
        /// The contacts a person answered, by what their last such call was<br/>
        /// sorted into. Each is in one place.
        /// </param>
        /// <param name="notAnswered">
        /// The contacts no person has answered, by whether a call was placed to them and by their status. With `answered` they are every contact of the campaign.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAgentCampaignsReportResponse(
            int called,
            int answered,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignCallResultCount> callResults,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignAttemptCount> callsByAttempt,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignHourCount> callsByHour,
            global::System.Collections.Generic.IList<global::FishAudio.AgentAnalysisDataField> analysisFields,
            global::FishAudio.CampaignOutcomeCounts outcomes,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignNotAnsweredCount> notAnswered)
        {
            this.Called = called;
            this.Answered = answered;
            this.CallResults = callResults ?? throw new global::System.ArgumentNullException(nameof(callResults));
            this.CallsByAttempt = callsByAttempt ?? throw new global::System.ArgumentNullException(nameof(callsByAttempt));
            this.CallsByHour = callsByHour ?? throw new global::System.ArgumentNullException(nameof(callsByHour));
            this.AnalysisFields = analysisFields ?? throw new global::System.ArgumentNullException(nameof(analysisFields));
            this.Outcomes = outcomes ?? throw new global::System.ArgumentNullException(nameof(outcomes));
            this.NotAnswered = notAnswered ?? throw new global::System.ArgumentNullException(nameof(notAnswered));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentCampaignsReportResponse" /> class.
        /// </summary>
        public GetAgentCampaignsReportResponse()
        {
        }

    }
}