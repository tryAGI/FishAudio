
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentSessionsDeleteResponse
    {
        /// <summary>
        /// One result per requested session ID, in the order the IDs were first listed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("results")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.AgentSessionDeleteResult> Results { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentSessionsDeleteResponse" /> class.
        /// </summary>
        /// <param name="results">
        /// One result per requested session ID, in the order the IDs were first listed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentSessionsDeleteResponse(
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionDeleteResult> results)
        {
            this.Results = results ?? throw new global::System.ArgumentNullException(nameof(results));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentSessionsDeleteResponse" /> class.
        /// </summary>
        public CreateAgentSessionsDeleteResponse()
        {
        }

    }
}