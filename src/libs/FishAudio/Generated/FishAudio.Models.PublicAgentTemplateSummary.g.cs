
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentTemplateSummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// Starts at 1 and goes up when the template's fields, text or content change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Version { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.PublicAgentTemplateSummaryDirectionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentTemplateSummaryDirection Direction { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("industry")]
        public string? Industry { get; set; }

        /// <summary>
        /// A lucide icon name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("icon")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Icon { get; set; }

        /// <summary>
        /// The conversation languages the template has content in, sorted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummaryLanguage> Languages { get; set; }

        /// <summary>
        /// Name, description and tags in each UI language the template has.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("i18n")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateCardText> I18n { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTemplateSummary" /> class.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="version">
        /// Starts at 1 and goes up when the template's fields, text or content change.
        /// </param>
        /// <param name="direction"></param>
        /// <param name="icon">
        /// A lucide icon name.
        /// </param>
        /// <param name="languages">
        /// The conversation languages the template has content in, sorted.
        /// </param>
        /// <param name="i18n">
        /// Name, description and tags in each UI language the template has.
        /// </param>
        /// <param name="industry"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentTemplateSummary(
            string key,
            int version,
            global::FishAudio.PublicAgentTemplateSummaryDirection direction,
            string icon,
            global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateSummaryLanguage> languages,
            global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateCardText> i18n,
            string? industry)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Version = version;
            this.Direction = direction;
            this.Industry = industry;
            this.Icon = icon ?? throw new global::System.ArgumentNullException(nameof(icon));
            this.Languages = languages ?? throw new global::System.ArgumentNullException(nameof(languages));
            this.I18n = i18n ?? throw new global::System.ArgumentNullException(nameof(i18n));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTemplateSummary" /> class.
        /// </summary>
        public PublicAgentTemplateSummary()
        {
        }

    }
}