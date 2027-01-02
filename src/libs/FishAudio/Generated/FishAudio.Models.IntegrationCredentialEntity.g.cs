
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Static-credential providers: what the connect form asks for.
    /// </summary>
    public sealed partial class IntegrationCredentialEntity
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("help_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string HelpUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("help_text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string HelpText { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("placeholder")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Placeholder { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("required_scopes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> RequiredScopes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFieldEntity>? Fields { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alternatives")]
        public global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFormEntity>? Alternatives { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationCredentialEntity" /> class.
        /// </summary>
        /// <param name="label"></param>
        /// <param name="helpUrl"></param>
        /// <param name="helpText"></param>
        /// <param name="placeholder"></param>
        /// <param name="requiredScopes"></param>
        /// <param name="fields"></param>
        /// <param name="alternatives"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IntegrationCredentialEntity(
            string label,
            string helpUrl,
            string helpText,
            string placeholder,
            global::System.Collections.Generic.IList<string> requiredScopes,
            global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFieldEntity>? fields,
            global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFormEntity>? alternatives)
        {
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.HelpUrl = helpUrl ?? throw new global::System.ArgumentNullException(nameof(helpUrl));
            this.HelpText = helpText ?? throw new global::System.ArgumentNullException(nameof(helpText));
            this.Placeholder = placeholder ?? throw new global::System.ArgumentNullException(nameof(placeholder));
            this.RequiredScopes = requiredScopes ?? throw new global::System.ArgumentNullException(nameof(requiredScopes));
            this.Fields = fields;
            this.Alternatives = alternatives;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationCredentialEntity" /> class.
        /// </summary>
        public IntegrationCredentialEntity()
        {
        }

    }
}