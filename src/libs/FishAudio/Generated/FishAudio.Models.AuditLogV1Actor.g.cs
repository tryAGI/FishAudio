
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AuditLogV1Actor
    {
        /// <summary>
        /// user, api_key, deploy_token, service_account, system, anonymous or support.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AuditLogV1ActorTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AuditLogV1ActorType Type { get; set; }

        /// <summary>
        /// The user, API key, deploy token or service account ID. Never a secret.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Human-readable actor, such as an email.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// The user behind an API key or deploy token.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogV1Actor" /> class.
        /// </summary>
        /// <param name="type">
        /// user, api_key, deploy_token, service_account, system, anonymous or support.
        /// </param>
        /// <param name="id">
        /// The user, API key, deploy token or service account ID. Never a secret.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="label">
        /// Human-readable actor, such as an email.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="userId">
        /// The user behind an API key or deploy token.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogV1Actor(
            global::FishAudio.AuditLogV1ActorType type,
            string? id,
            string? label,
            string? userId)
        {
            this.Type = type;
            this.Id = id;
            this.Label = label;
            this.UserId = userId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogV1Actor" /> class.
        /// </summary>
        public AuditLogV1Actor()
        {
        }

    }
}