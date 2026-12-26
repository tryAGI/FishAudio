
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Live3SetupMismatchEntity
    {
        /// <summary>
        /// unsupported_language: live3 does not speak the language, or one of its own voices meets a language other than English. invalid_config: the voice is no Voice Library voice or clone the workspace can use.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.Live3SetupMismatchEntityReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.Live3SetupMismatchEntityReason Reason { get; set; }

        /// <summary>
        /// The language for unsupported_language, not_found for invalid_config.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Detail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Live3SetupMismatchEntity" /> class.
        /// </summary>
        /// <param name="reason">
        /// unsupported_language: live3 does not speak the language, or one of its own voices meets a language other than English. invalid_config: the voice is no Voice Library voice or clone the workspace can use.
        /// </param>
        /// <param name="detail">
        /// The language for unsupported_language, not_found for invalid_config.
        /// </param>
        /// <param name="message"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Live3SetupMismatchEntity(
            global::FishAudio.Live3SetupMismatchEntityReason reason,
            string detail,
            string message)
        {
            this.Reason = reason;
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Live3SetupMismatchEntity" /> class.
        /// </summary>
        public Live3SetupMismatchEntity()
        {
        }

    }
}