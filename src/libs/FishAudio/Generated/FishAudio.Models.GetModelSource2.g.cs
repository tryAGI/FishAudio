
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelSource2
    {
        /// <summary>
        ///
        /// </summary>
        Licensed,
        /// <summary>
        ///
        /// </summary>
        Normal,
        /// <summary>
        ///
        /// </summary>
        Pvc,
        /// <summary>
        ///
        /// </summary>
        VoiceDesign,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetModelSource2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelSource2 value)
        {
            return value switch
            {
                GetModelSource2.Licensed => "licensed",
                GetModelSource2.Normal => "normal",
                GetModelSource2.Pvc => "pvc",
                GetModelSource2.VoiceDesign => "voice_design",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelSource2? ToEnum(string value)
        {
            return value switch
            {
                "licensed" => GetModelSource2.Licensed,
                "normal" => GetModelSource2.Normal,
                "pvc" => GetModelSource2.Pvc,
                "voice_design" => GetModelSource2.VoiceDesign,
                _ => null,
            };
        }
    }
}