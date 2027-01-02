
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsUpdateResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkspaceId { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsUpdateResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsUpdateResponseStatus Status { get; set; }

        /// <summary>
        /// `live` once at least one version is published; `draft` agents cannot take sessions yet.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("publication_state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsUpdateResponsePublicationStateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsUpdateResponsePublicationState PublicationState { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("public_enabled")]
        public bool? PublicEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_origins")]
        public global::System.Collections.Generic.IList<string>? AllowedOrigins { get; set; }

        /// <summary>
        /// Whether public access is limited to `allowed_origins`. When false, any origin can start a public session.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restrict_origins")]
        public bool? RestrictOrigins { get; set; }

        /// <summary>
        /// What a visitor without an API key may override when the agent is public: `voice_id` lets it pick the voice (`overrides.voice.voice_id`), `language` the language (`overrides.voice.speaking_language`). Sessions created with an API key are not limited by this list. `first_message`, `system_prompt`, `asr.model` and `llm.fallback` are deprecated: still accepted and returned, they no longer do anything.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overrides_allowed")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>? OverridesAllowed { get; set; }

        /// <summary>
        /// Custom avatar for the agent: either a two-color gradient orb or an HTTPS image URL. Null when using the built-in default avatar.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar")]
        public global::FishAudio.AvatarVariant15? Avatar { get; set; }

        /// <summary>
        /// The template this agent was created from, and which version of it. This is a record only: the agent is not kept in sync with later changes to the template. Null when the agent was not created from a template. Set when the agent is created and cannot be changed afterwards.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template")]
        public global::FishAudio.PublicAgentTemplateRef? Template { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsUpdateResponse" /> class.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="workspaceId"></param>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="publicationState">
        /// `live` once at least one version is published; `draft` agents cannot take sessions yet.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="description"></param>
        /// <param name="publicEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="allowedOrigins"></param>
        /// <param name="restrictOrigins">
        /// Whether public access is limited to `allowed_origins`. When false, any origin can start a public session.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="overridesAllowed">
        /// What a visitor without an API key may override when the agent is public: `voice_id` lets it pick the voice (`overrides.voice.voice_id`), `language` the language (`overrides.voice.speaking_language`). Sessions created with an API key are not limited by this list. `first_message`, `system_prompt`, `asr.model` and `llm.fallback` are deprecated: still accepted and returned, they no longer do anything.
        /// </param>
        /// <param name="avatar">
        /// Custom avatar for the agent: either a two-color gradient orb or an HTTPS image URL. Null when using the built-in default avatar.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="template">
        /// The template this agent was created from, and which version of it. This is a record only: the agent is not kept in sync with later changes to the template. Null when the agent was not created from a template. Set when the agent is created and cannot be changed afterwards.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsUpdateResponse(
            string agentId,
            string workspaceId,
            string name,
            global::FishAudio.AgentsUpdateResponseStatus status,
            global::FishAudio.AgentsUpdateResponsePublicationState publicationState,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? description,
            bool? publicEnabled,
            global::System.Collections.Generic.IList<string>? allowedOrigins,
            bool? restrictOrigins,
            global::System.Collections.Generic.IList<global::FishAudio.AgentsUpdateResponseOverridesAllowedItem>? overridesAllowed,
            global::FishAudio.AvatarVariant15? avatar,
            global::FishAudio.PublicAgentTemplateRef? template)
        {
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Status = status;
            this.PublicationState = publicationState;
            this.PublicEnabled = publicEnabled;
            this.AllowedOrigins = allowedOrigins;
            this.RestrictOrigins = restrictOrigins;
            this.OverridesAllowed = overridesAllowed;
            this.Avatar = avatar;
            this.Template = template;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsUpdateResponse" /> class.
        /// </summary>
        public AgentsUpdateResponse()
        {
        }

    }
}