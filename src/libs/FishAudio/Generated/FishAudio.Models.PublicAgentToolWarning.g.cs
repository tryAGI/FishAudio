
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentToolWarning
    {
        /// <summary>
        /// `parameters_not_sent`: the tool sends a request body but has no `body_template`, and these parameters appear in neither `url` nor `headers`, so they never reach the endpoint.
        /// </summary>
        /// <default>"parameters_not_sent"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string Code { get; set; } = "parameters_not_sent";

        /// <summary>
        /// Names of the parameters the endpoint will not receive.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Parameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentToolWarning" /> class.
        /// </summary>
        /// <param name="parameters">
        /// Names of the parameters the endpoint will not receive.
        /// </param>
        /// <param name="message"></param>
        /// <param name="code">
        /// `parameters_not_sent`: the tool sends a request body but has no `body_template`, and these parameters appear in neither `url` nor `headers`, so they never reach the endpoint.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentToolWarning(
            global::System.Collections.Generic.IList<string> parameters,
            string message,
            string code = "parameters_not_sent")
        {
            this.Code = code;
            this.Parameters = parameters ?? throw new global::System.ArgumentNullException(nameof(parameters));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentToolWarning" /> class.
        /// </summary>
        public PublicAgentToolWarning()
        {
        }

    }
}