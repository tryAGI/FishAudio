#nullable enable

namespace FishAudio
{
    public partial interface IPhoneCallsClient
    {
        /// <summary>
        /// Create Phone Call<br/>
        /// Place an outbound call from one of your phone numbers. Platform numbers<br/>
        /// dial US, Canada or Japan destinations, and a domestic trunk 0 after +81<br/>
        /// (e.g. +81080...) is accepted and normalized to E.164 (+8180...).<br/>
        /// Imported SIP numbers dial through their own termination and may attach<br/>
        /// custom INVITE headers with `sip_headers`. Returns immediately with the<br/>
        /// session queued for dialing. Subscribe to the `phone_call.dial_finished`<br/>
        /// webhook or poll `GET /v1/agent/sessions/{session_id}` for the dial<br/>
        /// outcome and the leg's `sip_call_id`. Ringing is never billed: metering<br/>
        /// starts when the callee answers.<br/>
        /// Errors carry a machine-readable `reason` (e.g. `destination_not_allowed`,<br/>
        /// `insufficient_credit`, `concurrency_limit_exceeded`).<br/>
        /// `overrides` works as on `POST /v1/agent/sessions`: the agent config this<br/>
        /// call runs instead of the published one, in the shape of `PATCH<br/>
        /// /v1/agent/agents/{agent_id}/config`. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` needs the<br/>
        /// `agents:write` scope.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the call with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is dialed.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/phone-calls \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --header 'Idempotency-Key: &lt;unique-key&gt;' \<br/>
        ///   --data '{<br/>
        ///     "agent_id": "&lt;agent-id&gt;",<br/>
        ///     "phone_number_id": "&lt;phone-number-id&gt;",<br/>
        ///     "to_number": "+14155550123"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsCallsCreateResponse> AgentsCallsCreateAsync(

            global::FishAudio.PhoneCallCreatePayload request,
            string? idempotencyKey = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Phone Call<br/>
        /// Place an outbound call from one of your phone numbers. Platform numbers<br/>
        /// dial US, Canada or Japan destinations, and a domestic trunk 0 after +81<br/>
        /// (e.g. +81080...) is accepted and normalized to E.164 (+8180...).<br/>
        /// Imported SIP numbers dial through their own termination and may attach<br/>
        /// custom INVITE headers with `sip_headers`. Returns immediately with the<br/>
        /// session queued for dialing. Subscribe to the `phone_call.dial_finished`<br/>
        /// webhook or poll `GET /v1/agent/sessions/{session_id}` for the dial<br/>
        /// outcome and the leg's `sip_call_id`. Ringing is never billed: metering<br/>
        /// starts when the callee answers.<br/>
        /// Errors carry a machine-readable `reason` (e.g. `destination_not_allowed`,<br/>
        /// `insufficient_credit`, `concurrency_limit_exceeded`).<br/>
        /// `overrides` works as on `POST /v1/agent/sessions`: the agent config this<br/>
        /// call runs instead of the published one, in the shape of `PATCH<br/>
        /// /v1/agent/agents/{agent_id}/config`. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` needs the<br/>
        /// `agents:write` scope.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the call with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is dialed.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/phone-calls \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --header 'Idempotency-Key: &lt;unique-key&gt;' \<br/>
        ///   --data '{<br/>
        ///     "agent_id": "&lt;agent-id&gt;",<br/>
        ///     "phone_number_id": "&lt;phone-number-id&gt;",<br/>
        ///     "to_number": "+14155550123"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsCallsCreateResponse>> AgentsCallsCreateAsResponseAsync(

            global::FishAudio.PhoneCallCreatePayload request,
            string? idempotencyKey = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Phone Call<br/>
        /// Place an outbound call from one of your phone numbers. Platform numbers<br/>
        /// dial US, Canada or Japan destinations, and a domestic trunk 0 after +81<br/>
        /// (e.g. +81080...) is accepted and normalized to E.164 (+8180...).<br/>
        /// Imported SIP numbers dial through their own termination and may attach<br/>
        /// custom INVITE headers with `sip_headers`. Returns immediately with the<br/>
        /// session queued for dialing. Subscribe to the `phone_call.dial_finished`<br/>
        /// webhook or poll `GET /v1/agent/sessions/{session_id}` for the dial<br/>
        /// outcome and the leg's `sip_call_id`. Ringing is never billed: metering<br/>
        /// starts when the callee answers.<br/>
        /// Errors carry a machine-readable `reason` (e.g. `destination_not_allowed`,<br/>
        /// `insufficient_credit`, `concurrency_limit_exceeded`).<br/>
        /// `overrides` works as on `POST /v1/agent/sessions`: the agent config this<br/>
        /// call runs instead of the published one, in the shape of `PATCH<br/>
        /// /v1/agent/agents/{agent_id}/config`. Overriding `llm.custom`,<br/>
        /// `llm.fallback` or `conversation.transfer_destinations` needs the<br/>
        /// `agents:write` scope.<br/>
        /// An agent whose `voice.engine` is `live3` with `voice.live3_fallback`<br/>
        /// `none` answers 422 with `reason: "live3_setup_unsupported"` when live3<br/>
        /// cannot run the call with its overrides applied: a<br/>
        /// language live3 does not speak, one of live3's own voices with a language<br/>
        /// other than English, or a voice that is no Voice Library voice or clone<br/>
        /// of the workspace. `mismatches` lists each one as<br/>
        /// `{reason, detail, message}`. Nothing is dialed.
        /// </summary>
        /// <param name="idempotencyKey">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="phoneNumberId">
        /// The team-owned number to dial from (twilio provider only).
        /// </param>
        /// <param name="toNumber">
        /// Destination in E.164, e.g. +14155550123.
        /// </param>
        /// <param name="dynamicVariables">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="overrides">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="metadata">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="llmExtraBody">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sipHeaders">
        /// Custom SIP headers for this call's INVITE, imported SIP numbers only. Same rules as the number's termination_headers, and merged over them.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsCallsCreateResponse> AgentsCallsCreateAsync(
            string agentId,
            string phoneNumberId,
            string toNumber,
            string? idempotencyKey = default,
            object? dynamicVariables = default,
            global::FishAudio.AgentSessionOverridesPayload? overrides = default,
            object? metadata = default,
            object? llmExtraBody = default,
            global::System.Collections.Generic.Dictionary<string, string>? sipHeaders = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}