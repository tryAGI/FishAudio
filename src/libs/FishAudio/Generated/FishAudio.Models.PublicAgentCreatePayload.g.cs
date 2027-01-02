
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentCreatePayload
    {
        /// <summary>
        /// Guard creation against a changed default workspace. A mismatch returns 409 before writing.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_workspace_id")]
        public string? ExpectedWorkspaceId { get; set; }

        /// <summary>
        /// Optional random 32-character lowercase hex transfer ID. Reuse for retries. Only one agent can be created for this ID per team. Replays return 409. After a timeout, GET the first 32 hex digits of SHA-256 of the UTF-8 string agent-import-v1:{team_id}:{import_id} as the agent ID and verify the draft.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("import_id")]
        public string? ImportId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Start from a published template. The agent's config is laid in this order, each layer over the one before: the platform defaults, the template's `config` in `template.language`, then this request's `config` (a setting you send replaces the template's setting, a list replaces the whole list, `variables.defaults` replaces the whole map, and `llm.custom`, `llm.fallback` and `webhooks.conversation_init` are replaced whole; a `null` means what it means in the config PATCH, which is to leave the template's value except where the PATCH clears the setting). The field values in `template.fields` are written into `variables.defaults` last, key by key. The result goes through the same checks as a `config` sent without a template, before anything is created. The agent records `{key, version}` and returns it as `template`. The console's own rules (speaking language, engine, voice, opener mode, summary language) are not added: write them in `config`. The template's test cases are not created.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template")]
        public global::FishAudio.PublicAgentCreateTemplate? Template { get; set; }

        /// <summary>
        /// Optional initial draft configuration, applied atop the platform defaults (and atop the template's config, when `template` is sent); one call provisions a fully configured agent.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        public global::FishAudio.PublicAgentConfigPatchPayload? Config { get; set; }

        /// <summary>
        /// Optional custom avatar for the agent: either a two-color gradient orb or an HTTPS image URL. Omit or send null for the default avatar.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar")]
        public global::FishAudio.AvatarVariant17? Avatar { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentCreatePayload" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="expectedWorkspaceId">
        /// Guard creation against a changed default workspace. A mismatch returns 409 before writing.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="importId">
        /// Optional random 32-character lowercase hex transfer ID. Reuse for retries. Only one agent can be created for this ID per team. Replays return 409. After a timeout, GET the first 32 hex digits of SHA-256 of the UTF-8 string agent-import-v1:{team_id}:{import_id} as the agent ID and verify the draft.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="description"></param>
        /// <param name="template">
        /// Start from a published template. The agent's config is laid in this order, each layer over the one before: the platform defaults, the template's `config` in `template.language`, then this request's `config` (a setting you send replaces the template's setting, a list replaces the whole list, `variables.defaults` replaces the whole map, and `llm.custom`, `llm.fallback` and `webhooks.conversation_init` are replaced whole; a `null` means what it means in the config PATCH, which is to leave the template's value except where the PATCH clears the setting). The field values in `template.fields` are written into `variables.defaults` last, key by key. The result goes through the same checks as a `config` sent without a template, before anything is created. The agent records `{key, version}` and returns it as `template`. The console's own rules (speaking language, engine, voice, opener mode, summary language) are not added: write them in `config`. The template's test cases are not created.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="config">
        /// Optional initial draft configuration, applied atop the platform defaults (and atop the template's config, when `template` is sent); one call provisions a fully configured agent.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="avatar">
        /// Optional custom avatar for the agent: either a two-color gradient orb or an HTTPS image URL. Omit or send null for the default avatar.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentCreatePayload(
            string name,
            string? expectedWorkspaceId,
            string? importId,
            string? description,
            global::FishAudio.PublicAgentCreateTemplate? template,
            global::FishAudio.PublicAgentConfigPatchPayload? config,
            global::FishAudio.AvatarVariant17? avatar)
        {
            this.ExpectedWorkspaceId = expectedWorkspaceId;
            this.ImportId = importId;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Template = template;
            this.Config = config;
            this.Avatar = avatar;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentCreatePayload" /> class.
        /// </summary>
        public PublicAgentCreatePayload()
        {
        }

    }
}