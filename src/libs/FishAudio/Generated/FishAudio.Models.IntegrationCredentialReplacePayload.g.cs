
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Swap what a static-credential connection holds in place: the<br/>
    /// connection id and every agent attachment survive; the new credentials<br/>
    /// must belong to the same provider account. A field left out of<br/>
    /// `credentials` keeps the value the connection has.
    /// </summary>
    public sealed partial class IntegrationCredentialReplacePayload
    {
        /// <summary>
        /// The token of a provider that takes a single one. The same as sending it in `credentials` under `token`. Send `credential` or `credentials`, not both.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credential")]
        public string? Credential { get; set; }

        /// <summary>
        /// The values of the provider's connect form by field key (the provider's `credential.fields`). Secret fields are stored encrypted and never returned. A field left out keeps the value the connection has.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credentials")]
        public global::System.Collections.Generic.Dictionary<string, string>? Credentials { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationCredentialReplacePayload" /> class.
        /// </summary>
        /// <param name="credential">
        /// The token of a provider that takes a single one. The same as sending it in `credentials` under `token`. Send `credential` or `credentials`, not both.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="credentials">
        /// The values of the provider's connect form by field key (the provider's `credential.fields`). Secret fields are stored encrypted and never returned. A field left out keeps the value the connection has.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IntegrationCredentialReplacePayload(
            string? credential,
            global::System.Collections.Generic.Dictionary<string, string>? credentials)
        {
            this.Credential = credential;
            this.Credentials = credentials;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationCredentialReplacePayload" /> class.
        /// </summary>
        public IntegrationCredentialReplacePayload()
        {
        }

    }
}