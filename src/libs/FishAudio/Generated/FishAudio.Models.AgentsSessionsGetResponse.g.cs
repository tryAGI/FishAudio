
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsSessionsGetResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SessionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentName { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_user_id")]
        public string? EndUserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsSessionsGetResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsSessionsGetResponseStatus Status { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_reason")]
        public global::FishAudio.AgentsSessionsGetResponseEndReason? EndReason { get; set; }

        /// <summary>
        /// How the conversation went, derived from `status` and `end_reason`. Current values: `active` is still going; `resolved` ended normally, which does not mean the caller's problem was solved; `escalated` was transferred to a person; `missed` is a call nobody connected to, or one the caller left before the agent started; `error` is a conversation the platform ended because something failed; `deleted` is a session your team deleted (see `deleted_at`). New values may be added, so treat an unknown value as a status you do not recognise rather than an error. Filter the list with `conversation_status`, which accepts every value above but `deleted`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation_status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConversationStatus { get; set; }

        /// <summary>
        /// Why an inbound phone call was refused before entering a session (when end_reason is call_rejected). Null on all other sessions.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rejection_reason")]
        public global::FishAudio.AgentsSessionsGetResponseRejectionReason? RejectionReason { get; set; }

        /// <summary>
        /// Human-readable detail for rejection_reason when extra context is available, such as missing dynamic variable names or phone number status. Null when no extra context applies. Intended for display, wording is not guaranteed to stay stable.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rejection_detail")]
        public string? RejectionDetail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsSessionsGetResponseSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsSessionsGetResponseSource Source { get; set; }

        /// <summary>
        /// Default Value: inbound
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsSessionsGetResponseDirectionJsonConverter))]
        public global::FishAudio.AgentsSessionsGetResponseDirection? Direction { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dial_status")]
        public global::FishAudio.AgentsSessionsGetResponseDialStatus? DialStatus { get; set; }

        /// <summary>
        /// busy, no_answer and failed: the final SIP response code the carrier or your SIP trunk gave to the outbound dial. Null on an answered call and when it gave none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dial_sip_status")]
        public int? DialSipStatus { get; set; }

        /// <summary>
        /// The reason text the carrier or your SIP trunk sent with dial_sip_status, verbatim, for example `Busy here`. Null when it sent none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dial_sip_reason")]
        public string? DialSipReason { get; set; }

        /// <summary>
        /// Who picked up an answered outbound call. `voicemail` when a voicemail was recognized during the call or read from the transcript after it. `human` when a person reacted to the agent in words. `unknown` until the call was read after it ended, and when nothing reacted to the agent: silence, a phone menu, call screening, a pickup followed by a hangup. The final value is the one in `call.analyzed`, or in a later read when `do_not_call_requested` is null there.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("answered_by")]
        public global::FishAudio.AgentsSessionsGetResponseAnsweredBy? AnsweredBy { get; set; }

        /// <summary>
        /// Answered outbound calls: whether the person asked not to be called again, read from the transcript after the call ended. Null until then, when the call could not be read, and on other sessions.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("do_not_call_requested")]
        public bool? DoNotCallRequested { get; set; }

        /// <summary>
        /// Answered outbound calls: whether the other side asked for the call to be made again at another time, read from the transcript after the call ended. Null until then, when the call could not be read, and on other sessions.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callback_requested")]
        public bool? CallbackRequested { get; set; }

        /// <summary>
        /// When to call again, UTC, worked out from what was said and the callee's local time when the call ended. Null when no time was said and when `callback_requested` is not true.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callback_at")]
        public string? CallbackAt { get; set; }

        /// <summary>
        /// Whether `callback_at` is a clock time or a delay that the person the call was for said themselves. False for a part of the day, a day with no time, a time someone else gave and a time the agent proposed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callback_time_stated")]
        public bool? CallbackTimeStated { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("caller_number")]
        public string? CallerNumber { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("caller_id_withheld")]
        public bool? CallerIdWithheld { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialed_number")]
        public string? DialedNumber { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sip_call_id")]
        public string? SipCallId { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_sid")]
        public string? CallSid { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        public string? StartedAt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended_at")]
        public string? EndedAt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_seconds")]
        public int? DurationSeconds { get; set; }

        /// <summary>
        /// Seconds of the session that were billed at the silence rate: of every stretch in which neither side spoke, the part past its first 10 seconds. They are part of the billed agent seconds. Null when none were: the session had no such silence, is not billed yet, or is priced by an Enterprise contract, which bills silence as the contract says.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("silence_duration_seconds")]
        public int? SilenceDurationSeconds { get; set; }

        /// <summary>
        /// What the silence rate took off the session's bill, in USD as a decimal string with six decimals, for example `0.066500`: the price of silence_duration_seconds at the session's own agent minute, less what they were billed. Null whenever silence_duration_seconds is null.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("silence_saved_amount")]
        public string? SilenceSavedAmount { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("participant_identity")]
        public string? ParticipantIdentity { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_participant_identity")]
        public string? AgentParticipantIdentity { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_joined_at")]
        public string? AgentJoinedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content_purged_at")]
        public string? ContentPurgedAt { get; set; }

        /// <summary>
        /// When your team deleted the session, as an RFC 3339 timestamp in UTC. Null on a session that was not deleted. A deleted session stays in the list and in `total`. Its `conversation_status` is `deleted` and it keeps `session_id`, `agent_id`, `agent_name`, `status`, `source`, `direction`, `created_at` and `campaign`. Every other field is null or empty, and its detail has no items, analysis or recording.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted_at")]
        public string? DeletedAt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keypad_menu")]
        public global::FishAudio.AgentSessionKeypadMenu? KeypadMenu { get; set; }

        /// <summary>
        /// The outbound campaign that placed this call and the contact it called. Null on every other session.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("campaign")]
        public global::FishAudio.SessionCampaign? Campaign { get; set; }

        /// <summary>
        /// The overrides the session ran with, in the shape of `PATCH /v1/agent/agents/{agent_id}/config`: only what was overridden. Deprecated flat fields come back at their new paths. Credentials (`api_key`, `auth_password`, the custom LLM's `headers`) are never returned. `{}` when nothing was overridden, null once the session's content is deleted under its data retention.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overrides")]
        public object? Overrides { get; set; }

        /// <summary>
        /// What the agent's conversation-init webhook answered that this inbound call left out, in order. Null when no webhook was asked, and once the session's content is deleted under its data retention.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("init_webhook_ignored")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionInitWebhookIgnored>? InitWebhookIgnored { get; set; }

        /// <summary>
        /// The stretches of the session that were billed at the silence rate, oldest first, never overlapping. Each lies inside the seconds billed at the agent rate. Their time adds up to silence_duration_seconds in whole seconds, except for a silence whose position was not recorded, which has no window. Empty when silence_duration_seconds is null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("silence_windows")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSilenceWindow>? SilenceWindows { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unattributed_llm_usage")]
        public global::System.Collections.Generic.IList<global::FishAudio.LLMMessageUsage>? UnattributedLlmUsage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::FishAudio.ItemsItem>? Items { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis")]
        public global::FishAudio.AgentSessionAnalysisResult? Analysis { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_endpoint_errors")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmEndpointError>? LlmEndpointErrors { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_fallbacks")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmFallback>? LlmFallbacks { get; set; }

        /// <summary>
        /// The speech engine, text-to-speech model and voice the session opened with, as the runtime recorded them when it started, `overrides` included. A session that fell back as it started shows what spoke instead. When it changed during the session, `engine_fallbacks` says when and to what. When the agent has `voice.additional_voices` and the session switches language and voice mid-call, this remains the opening voice and those switches are not in `engine_fallbacks`. `tts_model` is set for fish_tts only. `voice_id` is null when the engine spoke its default voice. Null when the session had no speech or never started, when it is older than this record or the record cannot be read, and once the session's content is deleted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice")]
        public global::FishAudio.AgentSessionEngineRef? Voice { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine_fallbacks")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionEngineFallback>? EngineFallbacks { get; set; }

        /// <summary>
        /// Why the session ended without running. Set only when the agent's `voice.engine` is live3, its `voice.live3_fallback` is none and live3 could not run the session, which then ended with conversation_status error and end_reason internal_error. Null for every other session. Same fields as an `engine_fallbacks` item without `to`, since nothing spoke instead.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine_refusal")]
        public global::FishAudio.AgentSessionEngineRefusal? EngineRefusal { get; set; }

        /// <summary>
        /// Per-turn latency, ascending by `turn_id`. Only returned when `include=turns` is set; null otherwise. A turn's messages and tool calls are in `items` with the same `turn_id`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turns")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTurn>? Turns { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsSessionsGetResponse" /> class.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="agentId"></param>
        /// <param name="agentName"></param>
        /// <param name="status"></param>
        /// <param name="conversationStatus">
        /// How the conversation went, derived from `status` and `end_reason`. Current values: `active` is still going; `resolved` ended normally, which does not mean the caller's problem was solved; `escalated` was transferred to a person; `missed` is a call nobody connected to, or one the caller left before the agent started; `error` is a conversation the platform ended because something failed; `deleted` is a session your team deleted (see `deleted_at`). New values may be added, so treat an unknown value as a status you do not recognise rather than an error. Filter the list with `conversation_status`, which accepts every value above but `deleted`.
        /// </param>
        /// <param name="source"></param>
        /// <param name="createdAt"></param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endUserId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endReason">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="rejectionReason">
        /// Why an inbound phone call was refused before entering a session (when end_reason is call_rejected). Null on all other sessions.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="rejectionDetail">
        /// Human-readable detail for rejection_reason when extra context is available, such as missing dynamic variable names or phone number status. Null when no extra context applies. Intended for display, wording is not guaranteed to stay stable.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="direction">
        /// Default Value: inbound
        /// </param>
        /// <param name="dialStatus">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="dialSipStatus">
        /// busy, no_answer and failed: the final SIP response code the carrier or your SIP trunk gave to the outbound dial. Null on an answered call and when it gave none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="dialSipReason">
        /// The reason text the carrier or your SIP trunk sent with dial_sip_status, verbatim, for example `Busy here`. Null when it sent none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="answeredBy">
        /// Who picked up an answered outbound call. `voicemail` when a voicemail was recognized during the call or read from the transcript after it. `human` when a person reacted to the agent in words. `unknown` until the call was read after it ended, and when nothing reacted to the agent: silence, a phone menu, call screening, a pickup followed by a hangup. The final value is the one in `call.analyzed`, or in a later read when `do_not_call_requested` is null there.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="doNotCallRequested">
        /// Answered outbound calls: whether the person asked not to be called again, read from the transcript after the call ended. Null until then, when the call could not be read, and on other sessions.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callbackRequested">
        /// Answered outbound calls: whether the other side asked for the call to be made again at another time, read from the transcript after the call ended. Null until then, when the call could not be read, and on other sessions.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callbackAt">
        /// When to call again, UTC, worked out from what was said and the callee's local time when the call ended. Null when no time was said and when `callback_requested` is not true.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callbackTimeStated">
        /// Whether `callback_at` is a clock time or a delay that the person the call was for said themselves. False for a part of the day, a day with no time, a time someone else gave and a time the agent proposed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callerNumber">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callerIdWithheld">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="dialedNumber">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sipCallId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="callSid">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="timezone">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="startedAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endedAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="durationSeconds">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="silenceDurationSeconds">
        /// Seconds of the session that were billed at the silence rate: of every stretch in which neither side spoke, the part past its first 10 seconds. They are part of the billed agent seconds. Null when none were: the session had no such silence, is not billed yet, or is priced by an Enterprise contract, which bills silence as the contract says.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="silenceSavedAmount">
        /// What the silence rate took off the session's bill, in USD as a decimal string with six decimals, for example `0.066500`: the price of silence_duration_seconds at the session's own agent minute, less what they were billed. Null whenever silence_duration_seconds is null.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="participantIdentity">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentParticipantIdentity">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentJoinedAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="contentPurgedAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="deletedAt">
        /// When your team deleted the session, as an RFC 3339 timestamp in UTC. Null on a session that was not deleted. A deleted session stays in the list and in `total`. Its `conversation_status` is `deleted` and it keeps `session_id`, `agent_id`, `agent_name`, `status`, `source`, `direction`, `created_at` and `campaign`. Every other field is null or empty, and its detail has no items, analysis or recording.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="keypadMenu">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="campaign">
        /// The outbound campaign that placed this call and the contact it called. Null on every other session.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="overrides">
        /// The overrides the session ran with, in the shape of `PATCH /v1/agent/agents/{agent_id}/config`: only what was overridden. Deprecated flat fields come back at their new paths. Credentials (`api_key`, `auth_password`, the custom LLM's `headers`) are never returned. `{}` when nothing was overridden, null once the session's content is deleted under its data retention.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="initWebhookIgnored">
        /// What the agent's conversation-init webhook answered that this inbound call left out, in order. Null when no webhook was asked, and once the session's content is deleted under its data retention.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="silenceWindows">
        /// The stretches of the session that were billed at the silence rate, oldest first, never overlapping. Each lies inside the seconds billed at the agent rate. Their time adds up to silence_duration_seconds in whole seconds, except for a silence whose position was not recorded, which has no window. Empty when silence_duration_seconds is null.
        /// </param>
        /// <param name="unattributedLlmUsage"></param>
        /// <param name="items"></param>
        /// <param name="analysis">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llmEndpointErrors"></param>
        /// <param name="llmFallbacks"></param>
        /// <param name="voice">
        /// The speech engine, text-to-speech model and voice the session opened with, as the runtime recorded them when it started, `overrides` included. A session that fell back as it started shows what spoke instead. When it changed during the session, `engine_fallbacks` says when and to what. When the agent has `voice.additional_voices` and the session switches language and voice mid-call, this remains the opening voice and those switches are not in `engine_fallbacks`. `tts_model` is set for fish_tts only. `voice_id` is null when the engine spoke its default voice. Null when the session had no speech or never started, when it is older than this record or the record cannot be read, and once the session's content is deleted.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="engineFallbacks"></param>
        /// <param name="engineRefusal">
        /// Why the session ended without running. Set only when the agent's `voice.engine` is live3, its `voice.live3_fallback` is none and live3 could not run the session, which then ended with conversation_status error and end_reason internal_error. Null for every other session. Same fields as an `engine_fallbacks` item without `to`, since nothing spoke instead.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="turns">
        /// Per-turn latency, ascending by `turn_id`. Only returned when `include=turns` is set; null otherwise. A turn's messages and tool calls are in `items` with the same `turn_id`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsSessionsGetResponse(
            string sessionId,
            string agentId,
            string agentName,
            global::FishAudio.AgentsSessionsGetResponseStatus status,
            string conversationStatus,
            global::FishAudio.AgentsSessionsGetResponseSource source,
            string createdAt,
            string? name,
            string? endUserId,
            global::FishAudio.AgentsSessionsGetResponseEndReason? endReason,
            global::FishAudio.AgentsSessionsGetResponseRejectionReason? rejectionReason,
            string? rejectionDetail,
            global::FishAudio.AgentsSessionsGetResponseDirection? direction,
            global::FishAudio.AgentsSessionsGetResponseDialStatus? dialStatus,
            int? dialSipStatus,
            string? dialSipReason,
            global::FishAudio.AgentsSessionsGetResponseAnsweredBy? answeredBy,
            bool? doNotCallRequested,
            bool? callbackRequested,
            string? callbackAt,
            bool? callbackTimeStated,
            string? callerNumber,
            bool? callerIdWithheld,
            string? dialedNumber,
            string? sipCallId,
            string? callSid,
            string? timezone,
            string? startedAt,
            string? endedAt,
            int? durationSeconds,
            int? silenceDurationSeconds,
            string? silenceSavedAmount,
            string? participantIdentity,
            string? agentParticipantIdentity,
            string? agentJoinedAt,
            object? metadata,
            string? contentPurgedAt,
            string? deletedAt,
            global::FishAudio.AgentSessionKeypadMenu? keypadMenu,
            global::FishAudio.SessionCampaign? campaign,
            object? overrides,
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionInitWebhookIgnored>? initWebhookIgnored,
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionSilenceWindow>? silenceWindows,
            global::System.Collections.Generic.IList<global::FishAudio.LLMMessageUsage>? unattributedLlmUsage,
            global::System.Collections.Generic.IList<global::FishAudio.ItemsItem>? items,
            global::FishAudio.AgentSessionAnalysisResult? analysis,
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmEndpointError>? llmEndpointErrors,
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionLlmFallback>? llmFallbacks,
            global::FishAudio.AgentSessionEngineRef? voice,
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionEngineFallback>? engineFallbacks,
            global::FishAudio.AgentSessionEngineRefusal? engineRefusal,
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionTurn>? turns)
        {
            this.SessionId = sessionId ?? throw new global::System.ArgumentNullException(nameof(sessionId));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.AgentName = agentName ?? throw new global::System.ArgumentNullException(nameof(agentName));
            this.Name = name;
            this.EndUserId = endUserId;
            this.Status = status;
            this.EndReason = endReason;
            this.ConversationStatus = conversationStatus ?? throw new global::System.ArgumentNullException(nameof(conversationStatus));
            this.RejectionReason = rejectionReason;
            this.RejectionDetail = rejectionDetail;
            this.Source = source;
            this.Direction = direction;
            this.DialStatus = dialStatus;
            this.DialSipStatus = dialSipStatus;
            this.DialSipReason = dialSipReason;
            this.AnsweredBy = answeredBy;
            this.DoNotCallRequested = doNotCallRequested;
            this.CallbackRequested = callbackRequested;
            this.CallbackAt = callbackAt;
            this.CallbackTimeStated = callbackTimeStated;
            this.CallerNumber = callerNumber;
            this.CallerIdWithheld = callerIdWithheld;
            this.DialedNumber = dialedNumber;
            this.SipCallId = sipCallId;
            this.CallSid = callSid;
            this.Timezone = timezone;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.StartedAt = startedAt;
            this.EndedAt = endedAt;
            this.DurationSeconds = durationSeconds;
            this.SilenceDurationSeconds = silenceDurationSeconds;
            this.SilenceSavedAmount = silenceSavedAmount;
            this.ParticipantIdentity = participantIdentity;
            this.AgentParticipantIdentity = agentParticipantIdentity;
            this.AgentJoinedAt = agentJoinedAt;
            this.Metadata = metadata;
            this.ContentPurgedAt = contentPurgedAt;
            this.DeletedAt = deletedAt;
            this.KeypadMenu = keypadMenu;
            this.Campaign = campaign;
            this.Overrides = overrides;
            this.InitWebhookIgnored = initWebhookIgnored;
            this.SilenceWindows = silenceWindows;
            this.UnattributedLlmUsage = unattributedLlmUsage;
            this.Items = items;
            this.Analysis = analysis;
            this.LlmEndpointErrors = llmEndpointErrors;
            this.LlmFallbacks = llmFallbacks;
            this.Voice = voice;
            this.EngineFallbacks = engineFallbacks;
            this.EngineRefusal = engineRefusal;
            this.Turns = turns;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsSessionsGetResponse" /> class.
        /// </summary>
        public AgentsSessionsGetResponse()
        {
        }

    }
}