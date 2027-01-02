
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentOrbAvatar
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"orb"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "orb";

        /// <summary>
        /// Primary orb gradient color as a 6-digit hex value (e.g. `#7cc4ff`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("color_1")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Color1 { get; set; }

        /// <summary>
        /// Secondary orb gradient color as a 6-digit hex value (e.g. `#0a3f8f`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("color_2")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Color2 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentOrbAvatar" /> class.
        /// </summary>
        /// <param name="color1">
        /// Primary orb gradient color as a 6-digit hex value (e.g. `#7cc4ff`).
        /// </param>
        /// <param name="color2">
        /// Secondary orb gradient color as a 6-digit hex value (e.g. `#0a3f8f`).
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentOrbAvatar(
            string color1,
            string color2,
            string type = "orb")
        {
            this.Type = type;
            this.Color1 = color1 ?? throw new global::System.ArgumentNullException(nameof(color1));
            this.Color2 = color2 ?? throw new global::System.ArgumentNullException(nameof(color2));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentOrbAvatar" /> class.
        /// </summary>
        public AgentOrbAvatar()
        {
        }

    }
}