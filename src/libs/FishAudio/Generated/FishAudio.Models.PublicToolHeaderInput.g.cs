
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A header on the PATCH request: same as the create payload except that<br/>
    /// `value` may be null.
    /// </summary>
    public sealed partial class PublicToolHeaderInput
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Header value, always present. A string sets the value (up to 4000 characters, may contain `{{variables}}`); an empty string clears it; null keeps the value already stored for the header with the same name (case-insensitive) and kind, so a header read back from Get Tool with `value: null` can be sent back unchanged. null is accepted only for write-only headers: the credential kinds (authorization_bearer / authorization_basic) and custom headers whose name looks like a credential (containing auth, token, secret, password, cookie, signature, credential, bearer, jwt, api-key or a standalone key). Returns 422 when null is sent for any other header, when the same name appears twice alongside a null, or when no stored header has that name and kind.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public string? Value { get; set; }

        /// <summary>
        /// Default Value: custom
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.PublicToolHeaderInputKindJsonConverter))]
        public global::FishAudio.PublicToolHeaderInputKind? Kind { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicToolHeaderInput" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value">
        /// Header value, always present. A string sets the value (up to 4000 characters, may contain `{{variables}}`); an empty string clears it; null keeps the value already stored for the header with the same name (case-insensitive) and kind, so a header read back from Get Tool with `value: null` can be sent back unchanged. null is accepted only for write-only headers: the credential kinds (authorization_bearer / authorization_basic) and custom headers whose name looks like a credential (containing auth, token, secret, password, cookie, signature, credential, bearer, jwt, api-key or a standalone key). Returns 422 when null is sent for any other header, when the same name appears twice alongside a null, or when no stored header has that name and kind.
        /// </param>
        /// <param name="kind">
        /// Default Value: custom
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicToolHeaderInput(
            string name,
            string? value,
            global::FishAudio.PublicToolHeaderInputKind? kind)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Value = value;
            this.Kind = kind;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicToolHeaderInput" /> class.
        /// </summary>
        public PublicToolHeaderInput()
        {
        }

    }
}