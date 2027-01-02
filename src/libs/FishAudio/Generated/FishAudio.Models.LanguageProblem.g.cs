
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One language the agent's configuration cannot handle, and what blocks it.
    /// </summary>
    public sealed partial class LanguageProblem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.LanguageProblemFieldJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.LanguageProblemField Field { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.LanguageProblemLanguageJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.LanguageProblemLanguage Language { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("blocked_by")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.LanguageProblemBlockedByJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.LanguageProblemBlockedBy BlockedBy { get; set; }

        /// <summary>
        /// The engine (voice.engine, or realtime), the asr.model id the agent runs or the Live 3 voice name that language is set to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("blocker")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Blocker { get; set; }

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
        /// Initializes a new instance of the <see cref="LanguageProblem" /> class.
        /// </summary>
        /// <param name="field"></param>
        /// <param name="language"></param>
        /// <param name="blockedBy"></param>
        /// <param name="blocker">
        /// The engine (voice.engine, or realtime), the asr.model id the agent runs or the Live 3 voice name that language is set to.
        /// </param>
        /// <param name="message"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LanguageProblem(
            global::FishAudio.LanguageProblemField field,
            global::FishAudio.LanguageProblemLanguage language,
            global::FishAudio.LanguageProblemBlockedBy blockedBy,
            string blocker,
            string message)
        {
            this.Field = field;
            this.Language = language;
            this.BlockedBy = blockedBy;
            this.Blocker = blocker ?? throw new global::System.ArgumentNullException(nameof(blocker));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageProblem" /> class.
        /// </summary>
        public LanguageProblem()
        {
        }

    }
}