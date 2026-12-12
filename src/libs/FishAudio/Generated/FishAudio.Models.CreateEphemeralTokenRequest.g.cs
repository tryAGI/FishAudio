
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateEphemeralTokenRequest
    {
        /// <summary>
        /// Requested ephemeral inference/session scopes. Must be a non-empty subset of both the parent API key's scopes and allowed ephemeral scopes (`tts:write`, `stt:write`, `voice_design:write`, `realtime:write`, `agents:session`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Scopes { get; set; }

        /// <summary>
        /// Whether the token is consumed atomically on its first connection. Phase 1 requires `true`.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("single_use")]
        public bool? SingleUse { get; set; }

        /// <summary>
        /// Time-to-live before the token must be redeemed, in seconds (30-900, default 900).<br/>
        /// Default Value: 900
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttl_seconds")]
        public int? TtlSeconds { get; set; }

        /// <summary>
        /// Maximum duration of a WebSocket session established with this token, in seconds (60-14400, default 3600).<br/>
        /// Default Value: 3600
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_session_duration_seconds")]
        public int? MaxSessionDurationSeconds { get; set; }

        /// <summary>
        /// Optional list of allowed browser `Origin` values (e.g. `https://app.example.com`). When set, redemption requires a matching `Origin`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_origins")]
        public global::System.Collections.Generic.IList<string>? AllowedOrigins { get; set; }

        /// <summary>
        /// Optional customer-supplied end-user identifier for audit and attribution.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_user_id")]
        public string? EndUserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEphemeralTokenRequest" /> class.
        /// </summary>
        /// <param name="scopes">
        /// Requested ephemeral inference/session scopes. Must be a non-empty subset of both the parent API key's scopes and allowed ephemeral scopes (`tts:write`, `stt:write`, `voice_design:write`, `realtime:write`, `agents:session`).
        /// </param>
        /// <param name="singleUse">
        /// Whether the token is consumed atomically on its first connection. Phase 1 requires `true`.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="ttlSeconds">
        /// Time-to-live before the token must be redeemed, in seconds (30-900, default 900).<br/>
        /// Default Value: 900
        /// </param>
        /// <param name="maxSessionDurationSeconds">
        /// Maximum duration of a WebSocket session established with this token, in seconds (60-14400, default 3600).<br/>
        /// Default Value: 3600
        /// </param>
        /// <param name="allowedOrigins">
        /// Optional list of allowed browser `Origin` values (e.g. `https://app.example.com`). When set, redemption requires a matching `Origin`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endUserId">
        /// Optional customer-supplied end-user identifier for audit and attribution.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateEphemeralTokenRequest(
            global::System.Collections.Generic.IList<string> scopes,
            bool? singleUse,
            int? ttlSeconds,
            int? maxSessionDurationSeconds,
            global::System.Collections.Generic.IList<string>? allowedOrigins,
            string? endUserId)
        {
            this.Scopes = scopes ?? throw new global::System.ArgumentNullException(nameof(scopes));
            this.SingleUse = singleUse;
            this.TtlSeconds = ttlSeconds;
            this.MaxSessionDurationSeconds = maxSessionDurationSeconds;
            this.AllowedOrigins = allowedOrigins;
            this.EndUserId = endUserId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateEphemeralTokenRequest" /> class.
        /// </summary>
        public CreateEphemeralTokenRequest()
        {
        }

    }
}