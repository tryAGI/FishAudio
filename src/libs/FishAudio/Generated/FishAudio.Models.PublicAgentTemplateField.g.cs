
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentTemplateField
    {
        /// <summary>
        /// The key of the field, as `fields` in a create names it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("required")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Required { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTemplateField" /> class.
        /// </summary>
        /// <param name="key">
        /// The key of the field, as `fields` in a create names it.
        /// </param>
        /// <param name="required"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentTemplateField(
            string key,
            bool required)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Required = required;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTemplateField" /> class.
        /// </summary>
        public PublicAgentTemplateField()
        {
        }

    }
}