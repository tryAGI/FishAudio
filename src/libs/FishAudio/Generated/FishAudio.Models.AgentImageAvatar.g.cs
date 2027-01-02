
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentImageAvatar
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"image"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "image";

        /// <summary>
        /// HTTPS image URL displayed in place of the default avatar (`https://` only, no embedded credentials or whitespace, up to 2,048 characters).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentImageAvatar" /> class.
        /// </summary>
        /// <param name="url">
        /// HTTPS image URL displayed in place of the default avatar (`https://` only, no embedded credentials or whitespace, up to 2,048 characters).
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentImageAvatar(
            string url,
            string type = "image")
        {
            this.Type = type;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentImageAvatar" /> class.
        /// </summary>
        public AgentImageAvatar()
        {
        }

        /// <summary>
        /// Creates a new <see cref="AgentImageAvatar"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static AgentImageAvatar FromUrl(string url)
        {
            return new AgentImageAvatar
            {
                Url = url,
            };
        }

    }
}