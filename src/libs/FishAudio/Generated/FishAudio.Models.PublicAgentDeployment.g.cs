
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One change of the live version.
    /// </summary>
    public sealed partial class PublicAgentDeployment
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deployment_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DeploymentId { get; set; }

        /// <summary>
        /// `publish`: a published draft became a new version and went live. `rollback`: the live version moved to an existing version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.PublicAgentDeploymentActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentDeploymentAction Action { get; set; }

        /// <summary>
        /// The version that went live.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int VersionNumber { get; set; }

        /// <summary>
        /// The version that was live before; null on the first publish.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_version_number")]
        public int? PreviousVersionNumber { get; set; }

        /// <summary>
        /// Where the change was made. `unknown` marks changes from before deployments were recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.PublicAgentDeploymentSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentDeploymentSource Source { get; set; }

        /// <summary>
        /// The `reason` given on a rollback; null otherwise.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentDeployment" /> class.
        /// </summary>
        /// <param name="deploymentId"></param>
        /// <param name="action">
        /// `publish`: a published draft became a new version and went live. `rollback`: the live version moved to an existing version.
        /// </param>
        /// <param name="versionNumber">
        /// The version that went live.
        /// </param>
        /// <param name="source">
        /// Where the change was made. `unknown` marks changes from before deployments were recorded.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="previousVersionNumber">
        /// The version that was live before; null on the first publish.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="reason">
        /// The `reason` given on a rollback; null otherwise.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentDeployment(
            string deploymentId,
            global::FishAudio.PublicAgentDeploymentAction action,
            int versionNumber,
            global::FishAudio.PublicAgentDeploymentSource source,
            global::System.DateTime createdAt,
            int? previousVersionNumber,
            string? reason)
        {
            this.DeploymentId = deploymentId ?? throw new global::System.ArgumentNullException(nameof(deploymentId));
            this.Action = action;
            this.VersionNumber = versionNumber;
            this.PreviousVersionNumber = previousVersionNumber;
            this.Source = source;
            this.Reason = reason;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentDeployment" /> class.
        /// </summary>
        public PublicAgentDeployment()
        {
        }

    }
}