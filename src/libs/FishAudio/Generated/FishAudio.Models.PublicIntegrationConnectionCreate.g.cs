
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Connect a provider with a pasted token. The provider goes in the body,<br/>
    /// and unknown fields are rejected.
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
        /// A provider whose `auth_kind` in List Integration Providers is `api_key` or `bearer_token`, such as `calendly`. One that connects through OAuth, such as `google_calendar` and `calcom`, is started with Create Integration Authorization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProviderKey { get; set; }

        /// <summary>
        /// The workspace the connection is created in. Defaults to the default workspace of the API key's owner.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        public string? WorkspaceId { get; set; }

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
        /// A provider whose `auth_kind` in List Integration Providers is `api_key` or `bearer_token`, such as `calendly`. One that connects through OAuth, such as `google_calendar` and `calcom`, is started with Create Integration Authorization.
        /// </param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="options">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="workspaceId">
        /// The workspace the connection is created in. Defaults to the default workspace of the API key's owner.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicIntegrationConnectionCreate(
            string credential,
            string providerKey,
            string? name,
            object? options,
            string? workspaceId)
        {
            this.Name = name;
            this.Credential = credential ?? throw new global::System.ArgumentNullException(nameof(credential));
            this.Options = options;
            this.ProviderKey = providerKey ?? throw new global::System.ArgumentNullException(nameof(providerKey));
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicIntegrationConnectionCreate" /> class.
        /// </summary>
        public PublicIntegrationConnectionCreate()
        {
        }

    }
}