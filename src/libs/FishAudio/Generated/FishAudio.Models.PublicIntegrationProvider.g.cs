
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicIntegrationProvider
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProviderKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_kind")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AuthKind { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credential")]
        public global::FishAudio.IntegrationCredentialEntity? Credential { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.IntegrationProviderToolEntity> Tools { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recommended_prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RecommendedPrompt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connect_options")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity> ConnectOptions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attachment_options")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity> AttachmentOptions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicIntegrationProvider" /> class.
        /// </summary>
        /// <param name="providerKey"></param>
        /// <param name="displayName"></param>
        /// <param name="description"></param>
        /// <param name="authKind"></param>
        /// <param name="tools"></param>
        /// <param name="recommendedPrompt"></param>
        /// <param name="connectOptions"></param>
        /// <param name="attachmentOptions"></param>
        /// <param name="credential">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicIntegrationProvider(
            string providerKey,
            string displayName,
            string description,
            string authKind,
            global::System.Collections.Generic.IList<global::FishAudio.IntegrationProviderToolEntity> tools,
            string recommendedPrompt,
            global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity> connectOptions,
            global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity> attachmentOptions,
            global::FishAudio.IntegrationCredentialEntity? credential)
        {
            this.ProviderKey = providerKey ?? throw new global::System.ArgumentNullException(nameof(providerKey));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.AuthKind = authKind ?? throw new global::System.ArgumentNullException(nameof(authKind));
            this.Credential = credential;
            this.Tools = tools ?? throw new global::System.ArgumentNullException(nameof(tools));
            this.RecommendedPrompt = recommendedPrompt ?? throw new global::System.ArgumentNullException(nameof(recommendedPrompt));
            this.ConnectOptions = connectOptions ?? throw new global::System.ArgumentNullException(nameof(connectOptions));
            this.AttachmentOptions = attachmentOptions ?? throw new global::System.ArgumentNullException(nameof(attachmentOptions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicIntegrationProvider" /> class.
        /// </summary>
        public PublicIntegrationProvider()
        {
        }

    }
}