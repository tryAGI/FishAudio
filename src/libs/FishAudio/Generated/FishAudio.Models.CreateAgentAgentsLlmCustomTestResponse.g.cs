
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Result of testing a custom LLM endpoint. A problem with your endpoint is<br/>
    /// reported here, not as an HTTP error: `error` explains it and `type` and<br/>
    /// `reason` name it.
    /// </summary>
    public sealed partial class CreateAgentAgentsLlmCustomTestResponse
    {
        /// <summary>
        /// HTTP status your endpoint returned; null when it was never reached.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_code")]
        public int? StatusCode { get; set; }

        /// <summary>
        /// True when your endpoint streamed at least one chunk with text or a tool call.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("streams_content")]
        public bool? StreamsContent { get; set; }

        /// <summary>
        /// Number of the agent's tools included in the request, in OpenAI function format.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools_sent")]
        public int? ToolsSent { get; set; }

        /// <summary>
        /// Number of distinct tool calls your endpoint streamed back.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_calls_returned")]
        public int? ToolCallsReturned { get; set; }

        /// <summary>
        /// Milliseconds from sending the request to the first chunk with text or a tool call; null when none arrived.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttft_ms")]
        public int? TtftMs { get; set; }

        /// <summary>
        /// Total test time in milliseconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latency_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int LatencyMs { get; set; }

        /// <summary>
        /// Readable explanation when the test failed; null on success. It is written for people and may change, so branch on `type` and `reason` instead.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// Kind of failure, with the same values as `type` in a session's `llm_endpoint_errors`: `http_error` (your endpoint answered with a non-2xx status), `timeout`, `connection_error` (no answer) or `invalid_response` (a 2xx reply that was not usable). Null when the test succeeded.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public global::FishAudio.CreateAgentAgentsLlmCustomTestResponseType? Type { get; set; }

        /// <summary>
        /// Detail for `connection_error` and `invalid_response`, with the same values as `reason` in `llm_endpoint_errors`. For `connection_error`: `dns_failed`, `connection_refused`, `connection_reset`, `tls_failed`, `address_not_allowed` (an address Fish does not call) or `unknown`. For `invalid_response`: `not_event_stream` (the reply was not a stream), `empty_reply` (no text and no tool call) or `unknown` (the stream carried an error). Null otherwise.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsLlmCustomTestResponse" /> class.
        /// </summary>
        /// <param name="latencyMs">
        /// Total test time in milliseconds.
        /// </param>
        /// <param name="statusCode">
        /// HTTP status your endpoint returned; null when it was never reached.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="streamsContent">
        /// True when your endpoint streamed at least one chunk with text or a tool call.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="toolsSent">
        /// Number of the agent's tools included in the request, in OpenAI function format.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="toolCallsReturned">
        /// Number of distinct tool calls your endpoint streamed back.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="ttftMs">
        /// Milliseconds from sending the request to the first chunk with text or a tool call; null when none arrived.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="error">
        /// Readable explanation when the test failed; null on success. It is written for people and may change, so branch on `type` and `reason` instead.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="type">
        /// Kind of failure, with the same values as `type` in a session's `llm_endpoint_errors`: `http_error` (your endpoint answered with a non-2xx status), `timeout`, `connection_error` (no answer) or `invalid_response` (a 2xx reply that was not usable). Null when the test succeeded.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="reason">
        /// Detail for `connection_error` and `invalid_response`, with the same values as `reason` in `llm_endpoint_errors`. For `connection_error`: `dns_failed`, `connection_refused`, `connection_reset`, `tls_failed`, `address_not_allowed` (an address Fish does not call) or `unknown`. For `invalid_response`: `not_event_stream` (the reply was not a stream), `empty_reply` (no text and no tool call) or `unknown` (the stream carried an error). Null otherwise.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentAgentsLlmCustomTestResponse(
            int latencyMs,
            int? statusCode,
            bool? streamsContent,
            int? toolsSent,
            int? toolCallsReturned,
            int? ttftMs,
            string? error,
            global::FishAudio.CreateAgentAgentsLlmCustomTestResponseType? type,
            global::FishAudio.CreateAgentAgentsLlmCustomTestResponseReason? reason)
        {
            this.StatusCode = statusCode;
            this.StreamsContent = streamsContent;
            this.ToolsSent = toolsSent;
            this.ToolCallsReturned = toolCallsReturned;
            this.TtftMs = ttftMs;
            this.LatencyMs = latencyMs;
            this.Error = error;
            this.Type = type;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsLlmCustomTestResponse" /> class.
        /// </summary>
        public CreateAgentAgentsLlmCustomTestResponse()
        {
        }

    }
}