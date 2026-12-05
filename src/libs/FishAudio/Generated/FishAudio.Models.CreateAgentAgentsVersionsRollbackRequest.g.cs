
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentAgentsVersionsRollbackRequest
    {
        /// <summary>
        /// Switch only while this is the live version number. Otherwise 409 with reason `live_changed` and nothing is written.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_live_version")]
        public int? ExpectedLiveVersion { get; set; }

        /// <summary>
        /// Why the live version is moving. Kept on the deployment record.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsVersionsRollbackRequest" /> class.
        /// </summary>
        /// <param name="expectedLiveVersion">
        /// Switch only while this is the live version number. Otherwise 409 with reason `live_changed` and nothing is written.
        /// </param>
        /// <param name="reason">
        /// Why the live version is moving. Kept on the deployment record.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentAgentsVersionsRollbackRequest(
            int? expectedLiveVersion,
            string? reason)
        {
            this.ExpectedLiveVersion = expectedLiveVersion;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsVersionsRollbackRequest" /> class.
        /// </summary>
        public CreateAgentAgentsVersionsRollbackRequest()
        {
        }

    }
}