
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One input of a connect form.
    /// </summary>
    public sealed partial class IntegrationCredentialFieldEntity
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
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Secret { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("placeholder")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Placeholder { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("help_text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string HelpText { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationCredentialFieldEntity" /> class.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="label"></param>
        /// <param name="secret"></param>
        /// <param name="placeholder"></param>
        /// <param name="helpText"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IntegrationCredentialFieldEntity(
            string key,
            string label,
            bool secret,
            string placeholder,
            string helpText)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.Secret = secret;
            this.Placeholder = placeholder ?? throw new global::System.ArgumentNullException(nameof(placeholder));
            this.HelpText = helpText ?? throw new global::System.ArgumentNullException(nameof(helpText));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationCredentialFieldEntity" /> class.
        /// </summary>
        public IntegrationCredentialFieldEntity()
        {
        }

    }
}