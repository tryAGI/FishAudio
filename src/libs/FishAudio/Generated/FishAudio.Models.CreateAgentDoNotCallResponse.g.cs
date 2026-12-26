
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentDoNotCallResponse
    {
        /// <summary>
        /// Numbers put on the list by this request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("added")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Added { get; set; }

        /// <summary>
        /// Numbers that were on it already.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("already_listed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AlreadyListed { get; set; }

        /// <summary>
        /// Values that are not phone numbers in E.164, as sent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Invalid { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentDoNotCallResponse" /> class.
        /// </summary>
        /// <param name="added">
        /// Numbers put on the list by this request.
        /// </param>
        /// <param name="alreadyListed">
        /// Numbers that were on it already.
        /// </param>
        /// <param name="invalid">
        /// Values that are not phone numbers in E.164, as sent.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentDoNotCallResponse(
            int added,
            int alreadyListed,
            global::System.Collections.Generic.IList<string> invalid)
        {
            this.Added = added;
            this.AlreadyListed = alreadyListed;
            this.Invalid = invalid ?? throw new global::System.ArgumentNullException(nameof(invalid));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentDoNotCallResponse" /> class.
        /// </summary>
        public CreateAgentDoNotCallResponse()
        {
        }

    }
}