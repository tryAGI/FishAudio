
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Connect Cal.com or Calendly with a pasted token. The provider goes in<br/>
    /// the body; unknown fields are rejected.
    /// </summary>
    public sealed partial class PublicIntegrationConnectionCreate
    {
        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credential")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Credential { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public object? Options { get; set; }

        /// <summary>
        /// `calcom` or `calendly`. `google_calendar` connects through OAuth in the dashboard.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProviderKey { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicIntegrationConnectionCreate" /> class.
        /// </summary>
        /// <param name="credential"></param>
        /// <param name="providerKey">
        /// `calcom` or `calendly`. `google_calendar` connects through OAuth in the dashboard.
        /// </param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="options">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicIntegrationConnectionCreate(
            string credential,
            string providerKey,
            string? name,
            object? options)
        {
            this.Name = name;
            this.Credential = credential ?? throw new global::System.ArgumentNullException(nameof(credential));
            this.Options = options;
            this.ProviderKey = providerKey ?? throw new global::System.ArgumentNullException(nameof(providerKey));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicIntegrationConnectionCreate" /> class.
        /// </summary>
        public PublicIntegrationConnectionCreate()
        {
        }

    }
}