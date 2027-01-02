
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Another way to connect a provider, with its own fields.
    /// </summary>
    public sealed partial class IntegrationCredentialFormEntity
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_kind")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AuthKind { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFieldEntity> Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationCredentialFormEntity" /> class.
        /// </summary>
        /// <param name="authKind"></param>
        /// <param name="label"></param>
        /// <param name="helpUrl"></param>
        /// <param name="helpText"></param>
        /// <param name="fields"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IntegrationCredentialFormEntity(
            string authKind,
            string label,
            string helpUrl,
            string helpText,
            global::System.Collections.Generic.IList<global::FishAudio.IntegrationCredentialFieldEntity> fields)
        {
            this.AuthKind = authKind ?? throw new global::System.ArgumentNullException(nameof(authKind));
            this.Label = label ?? throw new global::System.ArgumentNullException(nameof(label));
            this.HelpUrl = helpUrl ?? throw new global::System.ArgumentNullException(nameof(helpUrl));
            this.HelpText = helpText ?? throw new global::System.ArgumentNullException(nameof(helpText));
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationCredentialFormEntity" /> class.
        /// </summary>
        public IntegrationCredentialFormEntity()
        {
        }

    }
}