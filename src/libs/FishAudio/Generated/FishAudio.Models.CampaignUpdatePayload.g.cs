
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Only the fields sent change. Which ones may change depends on the<br/>
    /// campaign's status.
    /// </summary>
    public sealed partial class CampaignUpdatePayload
    {
        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number_ids")]
        public global::System.Collections.Generic.IList<string>? PhoneNumberIds { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_at")]
        public global::System.DateTime? StartAt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_at")]
        public global::System.DateTime? EndAt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calling_hours")]
        public global::FishAudio.CallingHours? CallingHours { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retries")]
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>? Retries { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_concurrency")]
        public int? MaxConcurrency { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_message_on")]
        public global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn? VoicemailMessageOn { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_dynamic_variables")]
        public object? DefaultDynamicVariables { get; set; }

        /// <summary>
        /// Replaced whole. Calls sorted before the change keep their outcome, until `POST /v1/agent/campaigns/{campaign_id}/outcomes/rejudge` sorts them again. Calls a person answered while the campaign had no outcomes are sorted now, as far as their content is still kept.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcomes")]
        public global::FishAudio.CampaignOutcomesInput? Outcomes { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_fields")]
        public global::System.Collections.Generic.IList<string>? ContactFields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignUpdatePayload" /> class.
        /// </summary>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="phoneNumberIds">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="startAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callingHours">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="retries">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxConcurrency">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voicemailMessageOn">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="defaultDynamicVariables">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcomes">
        /// Replaced whole. Calls sorted before the change keep their outcome, until `POST /v1/agent/campaigns/{campaign_id}/outcomes/rejudge` sorts them again. Calls a person answered while the campaign had no outcomes are sorted now, as far as their content is still kept.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="contactFields">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignUpdatePayload(
            string? name,
            string? agentId,
            global::System.Collections.Generic.IList<string>? phoneNumberIds,
            global::System.DateTime? startAt,
            global::System.DateTime? endAt,
            global::FishAudio.CallingHours? callingHours,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>? retries,
            int? maxConcurrency,
            global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn? voicemailMessageOn,
            object? defaultDynamicVariables,
            global::FishAudio.CampaignOutcomesInput? outcomes,
            global::System.Collections.Generic.IList<string>? contactFields)
        {
            this.Name = name;
            this.AgentId = agentId;
            this.PhoneNumberIds = phoneNumberIds;
            this.StartAt = startAt;
            this.EndAt = endAt;
            this.CallingHours = callingHours;
            this.Retries = retries;
            this.MaxConcurrency = maxConcurrency;
            this.VoicemailMessageOn = voicemailMessageOn;
            this.DefaultDynamicVariables = defaultDynamicVariables;
            this.Outcomes = outcomes;
            this.ContactFields = contactFields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignUpdatePayload" /> class.
        /// </summary>
        public CampaignUpdatePayload()
        {
        }

    }
}