
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignCreatePayload
    {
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
        /// The number the campaign calls from. One for now.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PhoneNumberIds { get; set; }

        /// <summary>
        /// The earliest call. Null starts as soon as `start` is called.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_at")]
        public global::System.DateTime? StartAt { get; set; }

        /// <summary>
        /// No call is placed after it, and the campaign stops.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_at")]
        public global::System.DateTime? EndAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calling_hours")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CallingHours CallingHours { get; set; }

        /// <summary>
        /// The redials after the first call, in order. Omitted: 1 hour, 1 day and 3 days. An empty list: no redial.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retries")]
        public global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>? Retries { get; set; }

        /// <summary>
        /// Calls of this campaign in progress at once. Omitted: half of the team's lines.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_concurrency")]
        public int? MaxConcurrency { get; set; }

        /// <summary>
        /// Default Value: last_call
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_message_on")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CampaignCreatePayloadVoicemailMessageOnJsonConverter))]
        public global::FishAudio.CampaignCreatePayloadVoicemailMessageOn? VoicemailMessageOn { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_dynamic_variables")]
        public object? DefaultDynamicVariables { get; set; }

        /// <summary>
        /// Omitted: none, and no call is sorted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcomes")]
        public global::FishAudio.CampaignOutcomesInput? Outcomes { get; set; }

        /// <summary>
        /// Fields of the agent's post-call analysis that the contact list returns for each contact, from its last call a person answered.<br/>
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
        /// Initializes a new instance of the <see cref="CampaignCreatePayload" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="agentId"></param>
        /// <param name="phoneNumberIds">
        /// The number the campaign calls from. One for now.
        /// </param>
        /// <param name="callingHours"></param>
        /// <param name="startAt">
        /// The earliest call. Null starts as soon as `start` is called.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endAt">
        /// No call is placed after it, and the campaign stops.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="retries">
        /// The redials after the first call, in order. Omitted: 1 hour, 1 day and 3 days. An empty list: no redial.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxConcurrency">
        /// Calls of this campaign in progress at once. Omitted: half of the team's lines.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voicemailMessageOn">
        /// Default Value: last_call
        /// </param>
        /// <param name="defaultDynamicVariables">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcomes">
        /// Omitted: none, and no call is sorted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="contactFields">
        /// Fields of the agent's post-call analysis that the contact list returns for each contact, from its last call a person answered.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignCreatePayload(
            string name,
            string agentId,
            global::System.Collections.Generic.IList<string> phoneNumberIds,
            global::FishAudio.CallingHours callingHours,
            global::System.DateTime? startAt,
            global::System.DateTime? endAt,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>? retries,
            int? maxConcurrency,
            global::FishAudio.CampaignCreatePayloadVoicemailMessageOn? voicemailMessageOn,
            object? defaultDynamicVariables,
            global::FishAudio.CampaignOutcomesInput? outcomes,
            global::System.Collections.Generic.IList<string>? contactFields)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.PhoneNumberIds = phoneNumberIds ?? throw new global::System.ArgumentNullException(nameof(phoneNumberIds));
            this.StartAt = startAt;
            this.EndAt = endAt;
            this.CallingHours = callingHours ?? throw new global::System.ArgumentNullException(nameof(callingHours));
            this.Retries = retries;
            this.MaxConcurrency = maxConcurrency;
            this.VoicemailMessageOn = voicemailMessageOn;
            this.DefaultDynamicVariables = defaultDynamicVariables;
            this.Outcomes = outcomes;
            this.ContactFields = contactFields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignCreatePayload" /> class.
        /// </summary>
        public CampaignCreatePayload()
        {
        }

    }
}