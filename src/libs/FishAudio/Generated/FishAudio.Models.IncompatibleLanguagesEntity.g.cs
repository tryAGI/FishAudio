
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// 422 from publish, when the agent has voice.additional_voices, and from<br/>
    /// session creation, when the session overrides `voice` or `asr` and the<br/>
    /// config it runs, those overrides laid over the published one, has<br/>
    /// voice.additional_voices: the speech model, the speech recognition model<br/>
    /// or a language's voice cannot handle one of its languages. `field` names<br/>
    /// the config field. One problem per language and blocker, so a language two<br/>
    /// of them block appears twice.
    /// </summary>
    public sealed partial class IncompatibleLanguagesEntity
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
        /// <default>"incompatible_languages"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string Reason { get; set; } = "incompatible_languages";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("problems")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.LanguageProblem> Problems { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IncompatibleLanguagesEntity" /> class.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="message"></param>
        /// <param name="problems"></param>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IncompatibleLanguagesEntity(
            int status,
            string message,
            global::System.Collections.Generic.IList<global::FishAudio.LanguageProblem> problems,
            string reason = "incompatible_languages")
        {
            this.Status = status;
            this.Reason = reason;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Problems = problems ?? throw new global::System.ArgumentNullException(nameof(problems));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IncompatibleLanguagesEntity" /> class.
        /// </summary>
        public IncompatibleLanguagesEntity()
        {
        }

    }
}