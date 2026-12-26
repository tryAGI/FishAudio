
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A Single Turn or Tool run's tested turn: what the agent said and the<br/>
    /// tools it ran, in the entries a simulation result has.
    /// </summary>
    public sealed partial class AgentTestSingleStepResult
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestTranscriptMessage>? Transcript { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_calls")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallRecord>? ToolCalls { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTestSingleStepResult" /> class.
        /// </summary>
        /// <param name="transcript"></param>
        /// <param name="toolCalls"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentTestSingleStepResult(
            global::System.Collections.Generic.IList<global::FishAudio.AgentTestTranscriptMessage>? transcript,
            global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolCallRecord>? toolCalls)
        {
            this.Transcript = transcript;
            this.ToolCalls = toolCalls;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTestSingleStepResult" /> class.
        /// </summary>
        public AgentTestSingleStepResult()
        {
        }

    }
}