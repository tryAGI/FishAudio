
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentToolsTestRequest
    {
        /// <summary>
        /// Values for the tool's arguments, as the agent would supply them during a call. Omit for none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arguments")]
        public object? Arguments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentToolsTestRequest" /> class.
        /// </summary>
        /// <param name="arguments">
        /// Values for the tool's arguments, as the agent would supply them during a call. Omit for none.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentToolsTestRequest(
            object? arguments)
        {
            this.Arguments = arguments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentToolsTestRequest" /> class.
        /// </summary>
        public CreateAgentToolsTestRequest()
        {
        }

    }
}