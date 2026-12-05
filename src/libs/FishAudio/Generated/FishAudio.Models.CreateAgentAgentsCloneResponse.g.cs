
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentAgentsCloneResponse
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateAgentAgentsCloneResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CreateAgentAgentsCloneResponseStatus Status { get; set; }

        /// <summary>
        /// `live` once at least one version is published; `draft` agents cannot take sessions yet.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("publication_state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateAgentAgentsCloneResponsePublicationStateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CreateAgentAgentsCloneResponsePublicationState PublicationState { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overrides_allowed")]
        public global::System.Collections.Generic.IList<global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem>? OverridesAllowed { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateAgentAgentsCloneResponse" /> class.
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
        /// <param name="overridesAllowed"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentAgentsCloneResponse(
            string agentId,
            string workspaceId,
            string name,
            global::FishAudio.CreateAgentAgentsCloneResponseStatus status,
            global::FishAudio.CreateAgentAgentsCloneResponsePublicationState publicationState,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? description,
            bool? publicEnabled,
            global::System.Collections.Generic.IList<string>? allowedOrigins,
            bool? restrictOrigins,
            global::System.Collections.Generic.IList<global::FishAudio.CreateAgentAgentsCloneResponseOverridesAllowedItem>? overridesAllowed)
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
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsCloneResponse" /> class.
        /// </summary>
        public CreateAgentAgentsCloneResponse()
        {
        }

    }
}