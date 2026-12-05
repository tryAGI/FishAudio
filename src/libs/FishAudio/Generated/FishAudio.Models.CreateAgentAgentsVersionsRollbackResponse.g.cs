
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentAgentsVersionsRollbackResponse
    {
        /// <summary>
        /// The version that is live now (`is_live: true`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicAgentVersionSummary Version { get; set; }

        /// <summary>
        /// The version that was live before the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previous_version_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int PreviousVersionNumber { get; set; }

        /// <summary>
        /// Whether the live version moved. False when the target was already live; nothing is written then.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("changed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Changed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsVersionsRollbackResponse" /> class.
        /// </summary>
        /// <param name="version">
        /// The version that is live now (`is_live: true`).
        /// </param>
        /// <param name="previousVersionNumber">
        /// The version that was live before the call.
        /// </param>
        /// <param name="changed">
        /// Whether the live version moved. False when the target was already live; nothing is written then.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentAgentsVersionsRollbackResponse(
            global::FishAudio.PublicAgentVersionSummary version,
            int previousVersionNumber,
            bool changed)
        {
            this.Version = version ?? throw new global::System.ArgumentNullException(nameof(version));
            this.PreviousVersionNumber = previousVersionNumber;
            this.Changed = changed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsVersionsRollbackResponse" /> class.
        /// </summary>
        public CreateAgentAgentsVersionsRollbackResponse()
        {
        }

    }
}