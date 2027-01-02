
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Connect a provider with what its form asks for: a token, or several<br/>
    /// fields. The provider goes in the body, and unknown fields are rejected.
    /// </summary>
    public sealed partial class PublicIntegrationConnectionCreate
    {
        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The token of a provider that takes a single one. The same as sending it in `credentials` under `token`. Send `credential` or `credentials`, not both.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credential")]
        public string? Credential { get; set; }

        /// <summary>
        /// The values of the provider's connect form by field key (the provider's `credential.fields`). Secret fields are stored encrypted and never returned.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credentials")]
        public global::System.Collections.Generic.Dictionary<string, string>? Credentials { get; set; }

        /// <summary>
        /// Which of the provider's forms the values are for, when it has `credential.alternatives`. Left out: the provider's own.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_kind")]
        public string? AuthKind { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public object? Options { get; set; }

        /// <summary>
        /// A provider whose `auth_kind` in List Integration Providers is `api_key`, `bearer_token`, `basic_auth` or `oauth2_client_credentials`, such as `calendly` or `freshdesk`. One that connects through OAuth, such as `google_calendar` and `calcom`, is started with Create Integration Authorization.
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
        /// <param name="providerKey">
        /// A provider whose `auth_kind` in List Integration Providers is `api_key`, `bearer_token`, `basic_auth` or `oauth2_client_credentials`, such as `calendly` or `freshdesk`. One that connects through OAuth, such as `google_calendar` and `calcom`, is started with Create Integration Authorization.
        /// </param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="credential">
        /// The token of a provider that takes a single one. The same as sending it in `credentials` under `token`. Send `credential` or `credentials`, not both.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="credentials">
        /// The values of the provider's connect form by field key (the provider's `credential.fields`). Secret fields are stored encrypted and never returned.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="authKind">
        /// Which of the provider's forms the values are for, when it has `credential.alternatives`. Left out: the provider's own.<br/>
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
            string providerKey,
            string? name,
            string? credential,
            global::System.Collections.Generic.Dictionary<string, string>? credentials,
            string? authKind,
            object? options,
            string? workspaceId)
        {
            this.Name = name;
            this.Credential = credential;
            this.Credentials = credentials;
            this.AuthKind = authKind;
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