
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Result of one real request to a webhook tool's endpoint. A failure to<br/>
    /// reach your endpoint is reported in `error`, not as an HTTP error.
    /// </summary>
    public sealed partial class CreateAgentToolsTestResponse
    {
        /// <summary>
        /// HTTP status your endpoint returned; null when it was never reached.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_code")]
        public int? StatusCode { get; set; }

        /// <summary>
        /// Reason phrase that came with the status, if any.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_text")]
        public string? StatusText { get; set; }

        /// <summary>
        /// Time from sending the request to the response, in milliseconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latency_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int LatencyMs { get; set; }

        /// <summary>
        /// Response body as text, cut to a size limit (see `response_truncated`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_body")]
        public string? ResponseBody { get; set; }

        /// <summary>
        /// Response headers from your endpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? ResponseHeaders { get; set; }

        /// <summary>
        /// True when `response_body` was cut because the response was larger than the limit.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_truncated")]
        public bool? ResponseTruncated { get; set; }

        /// <summary>
        /// Short reason when the request could not be completed; null when your endpoint answered.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentToolsTestResponse" /> class.
        /// </summary>
        /// <param name="latencyMs">
        /// Time from sending the request to the response, in milliseconds.
        /// </param>
        /// <param name="statusCode">
        /// HTTP status your endpoint returned; null when it was never reached.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="statusText">
        /// Reason phrase that came with the status, if any.
        /// </param>
        /// <param name="responseBody">
        /// Response body as text, cut to a size limit (see `response_truncated`).
        /// </param>
        /// <param name="responseHeaders">
        /// Response headers from your endpoint.
        /// </param>
        /// <param name="responseTruncated">
        /// True when `response_body` was cut because the response was larger than the limit.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="error">
        /// Short reason when the request could not be completed; null when your endpoint answered.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentToolsTestResponse(
            int latencyMs,
            int? statusCode,
            string? statusText,
            string? responseBody,
            global::System.Collections.Generic.Dictionary<string, string>? responseHeaders,
            bool? responseTruncated,
            string? error)
        {
            this.StatusCode = statusCode;
            this.StatusText = statusText;
            this.LatencyMs = latencyMs;
            this.ResponseBody = responseBody;
            this.ResponseHeaders = responseHeaders;
            this.ResponseTruncated = responseTruncated;
            this.Error = error;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentToolsTestResponse" /> class.
        /// </summary>
        public CreateAgentToolsTestResponse()
        {
        }

    }
}