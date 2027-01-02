
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetAgentCampaignsContactsResponse6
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
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CampaignId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("to_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variables")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object DynamicVariables { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// The IANA time zone(s) this contact's calling hours are read on.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_timezone")]
        public string? ResolvedTimezone { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_at")]
        public string? StartAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.GetAgentCampaignsContactsResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.GetAgentCampaignsContactsResponseStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AttemptCount { get; set; }

        /// <summary>
        /// Pending only: the earliest instant of the next call, moved into the calling hours.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_attempt_at")]
        public string? NextAttemptAt { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_attempt_callback")]
        public bool? NextAttemptCallback { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("removal_pending")]
        public bool? RemovalPending { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_call")]
        public global::FishAudio.CampaignCall? LastCall { get; set; }

        /// <summary>
        /// What the contact's last call a person answered was sorted into. Null when nobody answered yet, the campaign has no outcomes and the person did not ask to be left alone, the call is not sorted yet, or its content is past its retention.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        public global::FishAudio.CampaignContactOutcome? Outcome { get; set; }

        /// <summary>
        /// The campaign's `contact_fields` on that same call, by name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public object? Fields { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callback_summary")]
        public string? CallbackSummary { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CampaignCall> Calls { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis")]
        public global::FishAudio.CampaignContactAnalysis? Analysis { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentCampaignsContactsResponse6" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="campaignId"></param>
        /// <param name="toNumber"></param>
        /// <param name="dynamicVariables"></param>
        /// <param name="metadata"></param>
        /// <param name="status"></param>
        /// <param name="attemptCount"></param>
        /// <param name="createdAt"></param>
        /// <param name="calls"></param>
        /// <param name="timezone"></param>
        /// <param name="resolvedTimezone">
        /// The IANA time zone(s) this contact's calling hours are read on.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="startAt"></param>
        /// <param name="nextAttemptAt">
        /// Pending only: the earliest instant of the next call, moved into the calling hours.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="nextAttemptCallback">
        /// Default Value: false
        /// </param>
        /// <param name="removalPending">
        /// Default Value: false
        /// </param>
        /// <param name="lastCall">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcome">
        /// What the contact's last call a person answered was sorted into. Null when nobody answered yet, the campaign has no outcomes and the person did not ask to be left alone, the call is not sorted yet, or its content is past its retention.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="fields">
        /// The campaign's `contact_fields` on that same call, by name.
        /// </param>
        /// <param name="callbackSummary">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="analysis">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAgentCampaignsContactsResponse6(
            string id,
            string campaignId,
            string toNumber,
            object dynamicVariables,
            object metadata,
            global::FishAudio.GetAgentCampaignsContactsResponseStatus status,
            int attemptCount,
            string createdAt,
            global::System.Collections.Generic.IList<global::FishAudio.CampaignCall> calls,
            string? timezone,
            string? resolvedTimezone,
            string? startAt,
            string? nextAttemptAt,
            bool? nextAttemptCallback,
            bool? removalPending,
            global::FishAudio.CampaignCall? lastCall,
            global::FishAudio.CampaignContactOutcome? outcome,
            object? fields,
            string? callbackSummary,
            global::FishAudio.CampaignContactAnalysis? analysis)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CampaignId = campaignId ?? throw new global::System.ArgumentNullException(nameof(campaignId));
            this.ToNumber = toNumber ?? throw new global::System.ArgumentNullException(nameof(toNumber));
            this.DynamicVariables = dynamicVariables ?? throw new global::System.ArgumentNullException(nameof(dynamicVariables));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.Timezone = timezone;
            this.ResolvedTimezone = resolvedTimezone;
            this.StartAt = startAt;
            this.Status = status;
            this.AttemptCount = attemptCount;
            this.NextAttemptAt = nextAttemptAt;
            this.NextAttemptCallback = nextAttemptCallback;
            this.RemovalPending = removalPending;
            this.LastCall = lastCall;
            this.Outcome = outcome;
            this.Fields = fields;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.CallbackSummary = callbackSummary;
            this.Calls = calls ?? throw new global::System.ArgumentNullException(nameof(calls));
            this.Analysis = analysis;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAgentCampaignsContactsResponse6" /> class.
        /// </summary>
        public GetAgentCampaignsContactsResponse6()
        {
        }

    }
}