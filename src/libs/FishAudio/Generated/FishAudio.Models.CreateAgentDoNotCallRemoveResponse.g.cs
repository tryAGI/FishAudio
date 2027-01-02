
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentDoNotCallRemoveResponse
    {
        /// <summary>
        /// Numbers taken off the list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("removed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Removed { get; set; }

        /// <summary>
        /// Numbers that were not on it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_listed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int NotListed { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateAgentDoNotCallRemoveResponse" /> class.
        /// </summary>
        /// <param name="removed">
        /// Numbers taken off the list.
        /// </param>
        /// <param name="notListed">
        /// Numbers that were not on it.
        /// </param>
        /// <param name="invalid">
        /// Values that are not phone numbers in E.164, as sent.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentDoNotCallRemoveResponse(
            int removed,
            int notListed,
            global::System.Collections.Generic.IList<string> invalid)
        {
            this.Removed = removed;
            this.NotListed = notListed;
            this.Invalid = invalid ?? throw new global::System.ArgumentNullException(nameof(invalid));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentDoNotCallRemoveResponse" /> class.
        /// </summary>
        public CreateAgentDoNotCallRemoveResponse()
        {
        }

    }
}