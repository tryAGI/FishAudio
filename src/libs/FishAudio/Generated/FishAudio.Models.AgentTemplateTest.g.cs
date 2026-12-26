
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A simulation test created with the agent. Limits are the agent tests'<br/>
    /// (testing/schemas.py); success conditions are the simulation's own<br/>
    /// `{name, description}` conditions.
    /// </summary>
    public sealed partial class AgentTemplateTest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenario")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Scenario { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success_conditions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.AgentTestSuccessCondition> SuccessConditions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTemplateTest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="scenario"></param>
        /// <param name="successConditions"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentTemplateTest(
            string name,
            string scenario,
            global::System.Collections.Generic.IList<global::FishAudio.AgentTestSuccessCondition> successConditions)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Scenario = scenario ?? throw new global::System.ArgumentNullException(nameof(scenario));
            this.SuccessConditions = successConditions ?? throw new global::System.ArgumentNullException(nameof(successConditions));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTemplateTest" /> class.
        /// </summary>
        public AgentTemplateTest()
        {
        }

    }
}