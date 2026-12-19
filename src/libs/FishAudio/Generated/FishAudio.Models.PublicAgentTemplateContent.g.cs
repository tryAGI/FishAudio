
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentTemplateContent
    {
        /// <summary>
        /// The agent config of the template in this conversation language, in the shape of the body of `PATCH /v1/agent/agents/{agent_id}/config`. Only the settings the template sets are present.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.PublicTemplateConfig Config { get; set; }

        /// <summary>
        /// Simulation tests that suit an agent made from the template.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tests")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.AgentTemplateTest> Tests { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTemplateContent" /> class.
        /// </summary>
        /// <param name="config">
        /// The agent config of the template in this conversation language, in the shape of the body of `PATCH /v1/agent/agents/{agent_id}/config`. Only the settings the template sets are present.
        /// </param>
        /// <param name="tests">
        /// Simulation tests that suit an agent made from the template.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentTemplateContent(
            global::FishAudio.PublicTemplateConfig config,
            global::System.Collections.Generic.IList<global::FishAudio.AgentTemplateTest> tests)
        {
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
            this.Tests = tests ?? throw new global::System.ArgumentNullException(nameof(tests));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTemplateContent" /> class.
        /// </summary>
        public PublicAgentTemplateContent()
        {
        }

    }
}