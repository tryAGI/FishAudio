
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One audit event. Delivery is at least once: dedupe on ``id``.
    /// </summary>
    public sealed partial class AuditLogV1Event
    {
        /// <summary>
        /// Version of this event's shape.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schema_version")]
        public string? SchemaVersion { get; set; }

        /// <summary>
        /// Unique, immutable event ID. Dedupe on it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        /// Normalized product slug, e.g. fish_audio or fish_ai.<br/>
        /// Default Value: fish_audio
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product")]
        public string? Product { get; set; }

        /// <summary>
        /// When the action happened (UTC).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("occurred_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime OccurredAt { get; set; }

        /// <summary>
        /// When the event entered the log pipeline (UTC); the order events are served in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("published_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime PublishedAt { get; set; }

        /// <summary>
        /// auth, api_key, voice_model, team, ...
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("category")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Category { get; set; }

        /// <summary>
        /// Dot-delimited event name, e.g. auth.sign_in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AuditLogV1EventOutcomeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AuditLogV1EventOutcome Outcome { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string? ErrorCode { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("http_status")]
        public int? HttpStatus { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AuditLogV1Actor Actor { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target")]
        public global::FishAudio.AuditLogV1Target? Target { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_ip")]
        public string? SourceIp { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_agent")]
        public string? UserAgent { get; set; }

        /// <summary>
        /// ISO 3166-1 alpha-2, from the edge.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("country")]
        public string? Country { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Event-specific, redacted context.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogV1Event" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique, immutable event ID. Dedupe on it.
        /// </param>
        /// <param name="teamId"></param>
        /// <param name="occurredAt">
        /// When the action happened (UTC).
        /// </param>
        /// <param name="publishedAt">
        /// When the event entered the log pipeline (UTC); the order events are served in.
        /// </param>
        /// <param name="category">
        /// auth, api_key, voice_model, team, ...
        /// </param>
        /// <param name="action">
        /// Dot-delimited event name, e.g. auth.sign_in.
        /// </param>
        /// <param name="outcome"></param>
        /// <param name="actor"></param>
        /// <param name="schemaVersion">
        /// Version of this event's shape.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="product">
        /// Normalized product slug, e.g. fish_audio or fish_ai.<br/>
        /// Default Value: fish_audio
        /// </param>
        /// <param name="errorCode">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="httpStatus">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="target">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sourceIp">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="userAgent">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="country">
        /// ISO 3166-1 alpha-2, from the edge.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="metadata">
        /// Event-specific, redacted context.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogV1Event(
            string id,
            string teamId,
            global::System.DateTime occurredAt,
            global::System.DateTime publishedAt,
            string category,
            string action,
            global::FishAudio.AuditLogV1EventOutcome outcome,
            global::FishAudio.AuditLogV1Actor actor,
            string? schemaVersion,
            string? product,
            string? errorCode,
            int? httpStatus,
            global::FishAudio.AuditLogV1Target? target,
            string? sourceIp,
            string? userAgent,
            string? country,
            string? requestId,
            object? metadata)
        {
            this.SchemaVersion = schemaVersion;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.Product = product;
            this.OccurredAt = occurredAt;
            this.PublishedAt = publishedAt;
            this.Category = category ?? throw new global::System.ArgumentNullException(nameof(category));
            this.Action = action ?? throw new global::System.ArgumentNullException(nameof(action));
            this.Outcome = outcome;
            this.ErrorCode = errorCode;
            this.HttpStatus = httpStatus;
            this.Actor = actor ?? throw new global::System.ArgumentNullException(nameof(actor));
            this.Target = target;
            this.SourceIp = sourceIp;
            this.UserAgent = userAgent;
            this.Country = country;
            this.RequestId = requestId;
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogV1Event" /> class.
        /// </summary>
        public AuditLogV1Event()
        {
        }

    }
}