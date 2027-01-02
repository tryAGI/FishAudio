
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentLLMCustomConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BaseUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// Sent to your endpoint as the Authorization bearer token; write-only, reads return null. Required when introducing `custom`; omit to keep the stored key when updating.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key")]
        public string? ApiKey { get; set; }

        /// <summary>
        /// Extra headers sent on every request to your endpoint, such as `x-vercel-protection-bypass`. Reads return the stored map. Omit to keep the stored headers, `{}` clears them.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// Milliseconds each request waits for your endpoint to start its response (the response headers, not the first token), 1000 to 60000. Past it the request fails as a `timeout` and is sent once more; once the response has started nothing limits it. Default 10000 (10 seconds). Omit to keep the stored value; send 10000 to go back to the default. With `llm.fallback.mode` `manual` the endpoint's `llm.fallback.primary.ttft_timeout_ms` applies instead.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_timeout_ms")]
        public int? ResponseTimeoutMs { get; set; }

        /// <summary>
        /// Add a top-level `session` object to every request to your endpoint: `agent_id`, `channel`, `caller_number`, `dialed_number`, `caller_id_withheld`, `timezone`, `language`, `dynamic_variables`, `metadata` and `omitted`. `dynamic_variables` and `metadata` are each left out above 16 KB and named in `omitted`. Never sent to OpenAI's own or Azure OpenAI hosts, which reject fields they do not know. Default `false`. Omit to keep the stored value while `base_url` stays the same; a new `base_url` starts at `false`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("send_session_context")]
        public bool? SendSessionContext { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentLLMCustomConfig" /> class.
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <param name="model"></param>
        /// <param name="apiKey">
        /// Sent to your endpoint as the Authorization bearer token; write-only, reads return null. Required when introducing `custom`; omit to keep the stored key when updating.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="headers">
        /// Extra headers sent on every request to your endpoint, such as `x-vercel-protection-bypass`. Reads return the stored map. Omit to keep the stored headers, `{}` clears them.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="responseTimeoutMs">
        /// Milliseconds each request waits for your endpoint to start its response (the response headers, not the first token), 1000 to 60000. Past it the request fails as a `timeout` and is sent once more; once the response has started nothing limits it. Default 10000 (10 seconds). Omit to keep the stored value; send 10000 to go back to the default. With `llm.fallback.mode` `manual` the endpoint's `llm.fallback.primary.ttft_timeout_ms` applies instead.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sendSessionContext">
        /// Add a top-level `session` object to every request to your endpoint: `agent_id`, `channel`, `caller_number`, `dialed_number`, `caller_id_withheld`, `timezone`, `language`, `dynamic_variables`, `metadata` and `omitted`. `dynamic_variables` and `metadata` are each left out above 16 KB and named in `omitted`. Never sent to OpenAI's own or Azure OpenAI hosts, which reject fields they do not know. Default `false`. Omit to keep the stored value while `base_url` stays the same; a new `base_url` starts at `false`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentLLMCustomConfig(
            string baseUrl,
            string model,
            string? apiKey,
            global::System.Collections.Generic.Dictionary<string, string>? headers,
            int? responseTimeoutMs,
            bool? sendSessionContext)
        {
            this.BaseUrl = baseUrl ?? throw new global::System.ArgumentNullException(nameof(baseUrl));
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.ApiKey = apiKey;
            this.Headers = headers;
            this.ResponseTimeoutMs = responseTimeoutMs;
            this.SendSessionContext = sendSessionContext;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentLLMCustomConfig" /> class.
        /// </summary>
        public PublicAgentLLMCustomConfig()
        {
        }

    }
}