
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentCampaignsResumeResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PhoneNumberIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_at")]
        public string? StartAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_at")]
        public string? EndAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calling_hours")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CallingHours CallingHours { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retries")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry> Retries { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_concurrency")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxConcurrency { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_message_on")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateAgentCampaignsResumeResponseVoicemailMessageOnJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn VoicemailMessageOn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_dynamic_variables")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object DefaultDynamicVariables { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcomes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CampaignOutcomes Outcomes { get; set; }

        /// <summary>
        /// True while earlier calls are being sorted, after outcomes were written on a campaign that had made calls or after `POST /v1/agent/campaigns/{campaign_id}/outcomes/rejudge`. The report moves until it is false.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcomes_judging")]
        public bool? OutcomesJudging { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ContactFields { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateAgentCampaignsResumeResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CreateAgentCampaignsResumeResponseStatus Status { get; set; }

        /// <summary>
        /// Paused only: `manual`, or the reason a dial was refused with, as on the phone calls API.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pause_reason")]
        public string? PauseReason { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pause_details")]
        public object? PauseDetails { get; set; }

        /// <summary>
        /// Stopped only: `manual` or `end_at_reached`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stop_reason")]
        public string? StopReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("counts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CampaignCounts Counts { get; set; }

        /// <summary>
        /// Running with no call under way (or draft with contacts on read and update): the earliest call the campaign waits for. Null when a contact is due now.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_call")]
        public global::FishAudio.CampaignNextCall? NextCall { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        public string? StartedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_at")]
        public string? FinishedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentCampaignsResumeResponse" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="workspaceId"></param>
        /// <param name="name"></param>
        /// <param name="agentId"></param>
        /// <param name="phoneNumberIds"></param>
        /// <param name="callingHours"></param>
        /// <param name="retries"></param>
        /// <param name="maxConcurrency"></param>
        /// <param name="voicemailMessageOn"></param>
        /// <param name="defaultDynamicVariables"></param>
        /// <param name="outcomes"></param>
        /// <param name="contactFields"></param>
        /// <param name="status"></param>
        /// <param name="counts"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="startAt"></param>
        /// <param name="endAt"></param>
        /// <param name="outcomesJudging">
        /// True while earlier calls are being sorted, after outcomes were written on a campaign that had made calls or after `POST /v1/agent/campaigns/{campaign_id}/outcomes/rejudge`. The report moves until it is false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="pauseReason">
        /// Paused only: `manual`, or the reason a dial was refused with, as on the phone calls API.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="pauseDetails">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="stopReason">
        /// Stopped only: `manual` or `end_at_reached`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="nextCall">
        /// Running with no call under way (or draft with contacts on read and update): the earliest call the campaign waits for. Null when a contact is due now.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="startedAt"></param>
        /// <param name="finishedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentCampaignsResumeResponse(
            string id,
            string workspaceId,
            string name,
            string agentId,
            global::System.Collections.Generic.IList<string> phoneNumberIds,
            global::FishAudio.CallingHours callingHours,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry> retries,
            int maxConcurrency,
            global::FishAudio.CreateAgentCampaignsResumeResponseVoicemailMessageOn voicemailMessageOn,
            object defaultDynamicVariables,
            global::FishAudio.CampaignOutcomes outcomes,
            global::System.Collections.Generic.IList<string> contactFields,
            global::FishAudio.CreateAgentCampaignsResumeResponseStatus status,
            global::FishAudio.CampaignCounts counts,
            string createdAt,
            string updatedAt,
            string? startAt,
            string? endAt,
            bool? outcomesJudging,
            string? pauseReason,
            object? pauseDetails,
            string? stopReason,
            global::FishAudio.CampaignNextCall? nextCall,
            string? startedAt,
            string? finishedAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.PhoneNumberIds = phoneNumberIds ?? throw new global::System.ArgumentNullException(nameof(phoneNumberIds));
            this.StartAt = startAt;
            this.EndAt = endAt;
            this.CallingHours = callingHours ?? throw new global::System.ArgumentNullException(nameof(callingHours));
            this.Retries = retries ?? throw new global::System.ArgumentNullException(nameof(retries));
            this.MaxConcurrency = maxConcurrency;
            this.VoicemailMessageOn = voicemailMessageOn;
            this.DefaultDynamicVariables = defaultDynamicVariables ?? throw new global::System.ArgumentNullException(nameof(defaultDynamicVariables));
            this.Outcomes = outcomes ?? throw new global::System.ArgumentNullException(nameof(outcomes));
            this.OutcomesJudging = outcomesJudging;
            this.ContactFields = contactFields ?? throw new global::System.ArgumentNullException(nameof(contactFields));
            this.Status = status;
            this.PauseReason = pauseReason;
            this.PauseDetails = pauseDetails;
            this.StopReason = stopReason;
            this.Counts = counts ?? throw new global::System.ArgumentNullException(nameof(counts));
            this.NextCall = nextCall;
            this.StartedAt = startedAt;
            this.FinishedAt = finishedAt;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.UpdatedAt = updatedAt ?? throw new global::System.ArgumentNullException(nameof(updatedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentCampaignsResumeResponse" /> class.
        /// </summary>
        public CreateAgentCampaignsResumeResponse()
        {
        }

    }
}