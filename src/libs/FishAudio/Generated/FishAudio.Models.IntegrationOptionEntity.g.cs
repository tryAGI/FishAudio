
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A provider-declared switch the dashboard renders without knowing the<br/>
    /// provider: connect options are stored in connection settings, attachment<br/>
    /// options in the agent attachment settings, both under `key`.
    /// </summary>
    public sealed partial class IntegrationOptionEntity
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.IntegrationOptionEntityKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.IntegrationOptionEntityKind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, string>))]
        public global::FishAudio.AnyOf<bool?, string>? Default { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionChoiceEntity> Choices { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationOptionEntity" /> class.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="kind"></param>
        /// <param name="label"></param>
        /// <param name="description"></param>
        /// <param name="choices"></param>
        /// <param name="default"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IntegrationOptionEntity(
            string key,
            global::FishAudio.IntegrationOptionEntityKind kind,
            string label,
            string description,
            global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionChoiceEntity> choices,
            global::FishAudio.AnyOf<bool?, string>? @default)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Kind = kind;
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Default = @default;
            this.Choices = choices ?? throw new global::System.ArgumentNullException(nameof(choices));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationOptionEntity" /> class.
        /// </summary>
        public IntegrationOptionEntity()
        {
        }

    }
}