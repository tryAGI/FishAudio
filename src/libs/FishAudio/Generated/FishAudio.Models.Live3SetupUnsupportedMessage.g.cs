
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Live3SetupUnsupportedMessage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"live3_setup_unsupported"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string Reason { get; set; } = "live3_setup_unsupported";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Each reason live3 cannot run it, one entry per mismatch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mismatches")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.Live3SetupMismatchEntity> Mismatches { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Live3SetupUnsupportedMessage" /> class.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="message"></param>
        /// <param name="mismatches">
        /// Each reason live3 cannot run it, one entry per mismatch.
        /// </param>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Live3SetupUnsupportedMessage(
            int status,
            string message,
            global::System.Collections.Generic.IList<global::FishAudio.Live3SetupMismatchEntity> mismatches,
            string reason = "live3_setup_unsupported")
        {
            this.Status = status;
            this.Reason = reason;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Mismatches = mismatches ?? throw new global::System.ArgumentNullException(nameof(mismatches));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Live3SetupUnsupportedMessage" /> class.
        /// </summary>
        public Live3SetupUnsupportedMessage()
        {
        }

    }
}