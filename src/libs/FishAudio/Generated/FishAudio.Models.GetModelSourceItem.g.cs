
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelSourceItem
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
    public static class GetModelSourceItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelSourceItem value)
        {
            return value switch
            {
                GetModelSourceItem.Licensed => "licensed",
                GetModelSourceItem.Normal => "normal",
                GetModelSourceItem.Pvc => "pvc",
                GetModelSourceItem.VoiceDesign => "voice_design",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelSourceItem? ToEnum(string value)
        {
            return value switch
            {
                "licensed" => GetModelSourceItem.Licensed,
                "normal" => GetModelSourceItem.Normal,
                "pvc" => GetModelSourceItem.Pvc,
                "voice_design" => GetModelSourceItem.VoiceDesign,
                _ => null,
            };
        }
    }
}