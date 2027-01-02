
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Gallery and setup-form text in one UI locale, already localized.
    /// </summary>
    public sealed partial class AgentTemplateLocaleText
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("setup_items")]
        public global::System.Collections.Generic.IList<string>? SetupItems { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("notes")]
        public global::System.Collections.Generic.IList<string>? Notes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateFieldText>? Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTemplateLocaleText" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="agentName"></param>
        /// <param name="tags"></param>
        /// <param name="setupItems"></param>
        /// <param name="notes"></param>
        /// <param name="fields"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentTemplateLocaleText(
            string name,
            string description,
            string agentName,
            global::System.Collections.Generic.IList<string>? tags,
            global::System.Collections.Generic.IList<string>? setupItems,
            global::System.Collections.Generic.IList<string>? notes,
            global::System.Collections.Generic.Dictionary<string, global::FishAudio.AgentTemplateFieldText>? fields)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.AgentName = agentName ?? throw new global::System.ArgumentNullException(nameof(agentName));
            this.Tags = tags;
            this.SetupItems = setupItems;
            this.Notes = notes;
            this.Fields = fields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTemplateLocaleText" /> class.
        /// </summary>
        public AgentTemplateLocaleText()
        {
        }

    }
}