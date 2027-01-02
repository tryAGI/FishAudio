
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsTemplatesGetResponse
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsTemplatesGetResponseDirectionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsTemplatesGetResponseDirection Direction { get; set; }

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
        public required global::System.Collections.Generic.IList<global::FishAudio.AgentsTemplatesGetResponseLanguage> Languages { get; set; }

        /// <summary>
        /// The template's text in each UI language it has. A language may leave a field's label out, then the `en` label stands in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("i18n")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateLocaleText> I18n { get; set; }

        /// <summary>
        /// The values to give when creating an agent from the template.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateField> Fields { get; set; }

        /// <summary>
        /// What an agent made from the template has, by conversation language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateContent> Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsTemplatesGetResponse" /> class.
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
        /// The template's text in each UI language it has. A language may leave a field's label out, then the `en` label stands in.
        /// </param>
        /// <param name="fields">
        /// The values to give when creating an agent from the template.
        /// </param>
        /// <param name="content">
        /// What an agent made from the template has, by conversation language.
        /// </param>
        /// <param name="industry"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsTemplatesGetResponse(
            string key,
            int version,
            global::FishAudio.AgentsTemplatesGetResponseDirection direction,
            string icon,
            global::System.Collections.Generic.IList<global::FishAudio.AgentsTemplatesGetResponseLanguage> languages,
            global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateLocaleText> i18n,
            global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTemplateField> fields,
            global::System.Collections.Generic.Dictionary<string, global::FishAudio.PublicAgentTemplateContent> content,
            string? industry)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Version = version;
            this.Direction = direction;
            this.Industry = industry;
            this.Icon = icon ?? throw new global::System.ArgumentNullException(nameof(icon));
            this.Languages = languages ?? throw new global::System.ArgumentNullException(nameof(languages));
            this.I18n = i18n ?? throw new global::System.ArgumentNullException(nameof(i18n));
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsTemplatesGetResponse" /> class.
        /// </summary>
        public AgentsTemplatesGetResponse()
        {
        }

    }
}