
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// An error. Errors from the speech-to-text models (`transcribe-2-pro`, `transcribe-1-pro`) carry `status`, `message`, `code` and `request_id`; platform errors (authentication, credit, concurrency) carry `status` and `message` only. Some errors from the network edge, such as some 413 and 5xx responses, have no JSON body: handle them by HTTP status.
    /// </summary>
    public sealed partial class ASRErrorEntity
    {
        /// <summary>
        /// The HTTP status code.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Status { get; set; }

        /// <summary>
        /// A human-readable description of the problem. Do not parse it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Pro models only. A stable, machine-readable error class: branch on it, not on `message`. One of `invalid_request`, `invalid_parameter`, `invalid_audio`, `audio_too_long`, `audio_too_short`, `request_too_large`, `unsupported_media_type`, `upstream_rejected`, `internal_error`, `upstream_unavailable`, `upstream_timeout`, `excessive_repetition` or `diarization_failed`. New codes may be added: handle an unknown code by its HTTP status.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// Pro models only. The request's ID, as in a successful response.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRErrorEntity" /> class.
        /// </summary>
        /// <param name="status">
        /// The HTTP status code.
        /// </param>
        /// <param name="message">
        /// A human-readable description of the problem. Do not parse it.
        /// </param>
        /// <param name="code">
        /// Pro models only. A stable, machine-readable error class: branch on it, not on `message`. One of `invalid_request`, `invalid_parameter`, `invalid_audio`, `audio_too_long`, `audio_too_short`, `request_too_large`, `unsupported_media_type`, `upstream_rejected`, `internal_error`, `upstream_unavailable`, `upstream_timeout`, `excessive_repetition` or `diarization_failed`. New codes may be added: handle an unknown code by its HTTP status.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestId">
        /// Pro models only. The request's ID, as in a successful response.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ASRErrorEntity(
            int status,
            string message,
            string? code,
            string? requestId)
        {
            this.Status = status;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Code = code;
            this.RequestId = requestId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRErrorEntity" /> class.
        /// </summary>
        public ASRErrorEntity()
        {
        }

    }
}