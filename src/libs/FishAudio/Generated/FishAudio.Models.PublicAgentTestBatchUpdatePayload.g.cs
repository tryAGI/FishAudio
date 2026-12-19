
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicAgentTestBatchUpdatePayload
    {
        /// <summary>
        /// The new name. 1 to 120 characters after leading and trailing whitespace is removed, and a blank name is rejected. null removes the name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTestBatchUpdatePayload" /> class.
        /// </summary>
        /// <param name="name">
        /// The new name. 1 to 120 characters after leading and trailing whitespace is removed, and a blank name is rejected. null removes the name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentTestBatchUpdatePayload(
            string? name)
        {
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentTestBatchUpdatePayload" /> class.
        /// </summary>
        public PublicAgentTestBatchUpdatePayload()
        {
        }

    }
}