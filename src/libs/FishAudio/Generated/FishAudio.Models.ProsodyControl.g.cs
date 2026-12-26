
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Controls for adjusting the prosody (rhythm and intonation) of generated speech. Free developer models (`s3-pro-free`, `s2.1-pro-free`) only support default speed (1.0) and volume (0.0) and return 400 if custom speed or volume values are passed.
    /// </summary>
    public sealed partial class ProsodyControl
    {
        /// <summary>
        /// Speaking rate multiplier. Valid range: 0.5 to 2.0. 1.0 = normal speed, 0.5 = half speed, 2.0 = double speed. Useful for adjusting pacing without regenerating audio.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// Volume adjustment in decibels (dB). 0 = no change, positive values = louder, negative values = quieter.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("volume")]
        public double? Volume { get; set; }

        /// <summary>
        /// Normalize output loudness for more consistent perceived volume. Applies to the S2 family (`s2-pro`, `s2.1-pro`, `s2.1-pro-free`); on `s1` it is accepted but has no effect.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("normalize_loudness")]
        public bool? NormalizeLoudness { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProsodyControl" /> class.
        /// </summary>
        /// <param name="speed">
        /// Speaking rate multiplier. Valid range: 0.5 to 2.0. 1.0 = normal speed, 0.5 = half speed, 2.0 = double speed. Useful for adjusting pacing without regenerating audio.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="volume">
        /// Volume adjustment in decibels (dB). 0 = no change, positive values = louder, negative values = quieter.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="normalizeLoudness">
        /// Normalize output loudness for more consistent perceived volume. Applies to the S2 family (`s2-pro`, `s2.1-pro`, `s2.1-pro-free`); on `s1` it is accepted but has no effect.<br/>
        /// Default Value: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProsodyControl(
            double? speed,
            double? volume,
            bool? normalizeLoudness)
        {
            this.Speed = speed;
            this.Volume = volume;
            this.NormalizeLoudness = normalizeLoudness;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProsodyControl" /> class.
        /// </summary>
        public ProsodyControl()
        {
        }

    }
}