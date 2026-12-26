
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Self-introspection payload returned by ``GET /apikey/self`` (FISH-2376).
    /// </summary>
    public sealed partial class GetKeySelfResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("masked_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MaskedKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        /// Team display name when the requested agent context is available.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_name")]
        public string? TeamName { get; set; }

        /// <summary>
        /// Workspace used for new agents. Available with include_agent_context and Agent read or write access.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_workspace_id")]
        public string? AgentWorkspaceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.GetKeySelfResponseKeyTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.GetKeySelfResponseKeyType KeyType { get; set; }

        /// <summary>
        /// Explicit scopes stored on the key (empty for classic keys).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<string>? Scopes { get; set; }

        /// <summary>
        /// Effective capabilities of this key: explicit `scopes` for scoped keys, or the implicit classic capability set for classic keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effective_scopes")]
        public global::System.Collections.Generic.IList<string>? EffectiveScopes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_limit_usd")]
        public string? SpendLimitUsd { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_limit_reset")]
        public global::FishAudio.GetKeySelfResponseSpendLimitReset? SpendLimitReset { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_current_usd")]
        public string? SpendCurrentUsd { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_remaining_usd")]
        public string? SpendRemainingUsd { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_resets_at")]
        public global::System.DateTime? SpendResetsAt { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_limit_exceeded")]
        public bool? SpendLimitExceeded { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetKeySelfResponse" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="maskedKey"></param>
        /// <param name="teamId"></param>
        /// <param name="keyType"></param>
        /// <param name="name"></param>
        /// <param name="teamName">
        /// Team display name when the requested agent context is available.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentWorkspaceId">
        /// Workspace used for new agents. Available with include_agent_context and Agent read or write access.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="scopes">
        /// Explicit scopes stored on the key (empty for classic keys).
        /// </param>
        /// <param name="effectiveScopes">
        /// Effective capabilities of this key: explicit `scopes` for scoped keys, or the implicit classic capability set for classic keys.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="expiresAt"></param>
        /// <param name="spendLimitUsd">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="spendLimitReset">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="spendCurrentUsd">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="spendRemainingUsd">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="spendResetsAt">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="spendLimitExceeded">
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetKeySelfResponse(
            string id,
            string maskedKey,
            string teamId,
            global::FishAudio.GetKeySelfResponseKeyType keyType,
            string? name,
            string? teamName,
            string? agentWorkspaceId,
            global::System.Collections.Generic.IList<string>? scopes,
            global::System.Collections.Generic.IList<string>? effectiveScopes,
            global::System.DateTime? createdAt,
            global::System.DateTime? expiresAt,
            string? spendLimitUsd,
            global::FishAudio.GetKeySelfResponseSpendLimitReset? spendLimitReset,
            string? spendCurrentUsd,
            string? spendRemainingUsd,
            global::System.DateTime? spendResetsAt,
            bool? spendLimitExceeded)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name;
            this.MaskedKey = maskedKey ?? throw new global::System.ArgumentNullException(nameof(maskedKey));
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.TeamName = teamName;
            this.AgentWorkspaceId = agentWorkspaceId;
            this.KeyType = keyType;
            this.Scopes = scopes;
            this.EffectiveScopes = effectiveScopes;
            this.CreatedAt = createdAt;
            this.ExpiresAt = expiresAt;
            this.SpendLimitUsd = spendLimitUsd;
            this.SpendLimitReset = spendLimitReset;
            this.SpendCurrentUsd = spendCurrentUsd;
            this.SpendRemainingUsd = spendRemainingUsd;
            this.SpendResetsAt = spendResetsAt;
            this.SpendLimitExceeded = spendLimitExceeded;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetKeySelfResponse" /> class.
        /// </summary>
        public GetKeySelfResponse()
        {
        }

    }
}