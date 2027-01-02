
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentTestRunModels
    {
        /// <summary>
        /// The model the agent draft was configured with when the run started, as `llm.model` names it; on a custom LLM the model name of its endpoint. A run recorded before the configured model was kept gives the model name it stored: as stored on a custom LLM, a model id where it maps to one, otherwise null.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public string? Agent { get; set; }

        /// <summary>
        /// The model id that played the simulated user. Null when the run did not get as far as naming it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("simulated_user")]
        public string? SimulatedUser { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTestRunModels" /> class.
        /// </summary>
        /// <param name="agent">
        /// The model the agent draft was configured with when the run started, as `llm.model` names it; on a custom LLM the model name of its endpoint. A run recorded before the configured model was kept gives the model name it stored: as stored on a custom LLM, a model id where it maps to one, otherwise null.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="simulatedUser">
        /// The model id that played the simulated user. Null when the run did not get as far as naming it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentTestRunModels(
            string? agent,
            string? simulatedUser)
        {
            this.Agent = agent;
            this.SimulatedUser = simulatedUser;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTestRunModels" /> class.
        /// </summary>
        public PublicAgentTestRunModels()
        {
        }

    }
}