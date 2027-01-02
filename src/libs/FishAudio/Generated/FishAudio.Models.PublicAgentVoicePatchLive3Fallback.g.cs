
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentVoicePatchLive3Fallback
    {
        /// <summary>
        ///
        /// </summary>
        FishTts,
        /// <summary>
        ///
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicAgentVoicePatchLive3FallbackExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentVoicePatchLive3Fallback value)
        {
            return value switch
            {
                PublicAgentVoicePatchLive3Fallback.FishTts => "fish_tts",
                PublicAgentVoicePatchLive3Fallback.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentVoicePatchLive3Fallback? ToEnum(string value)
        {
            return value switch
            {
                "fish_tts" => PublicAgentVoicePatchLive3Fallback.FishTts,
                "none" => PublicAgentVoicePatchLive3Fallback.None,
                _ => null,
            };
        }
    }
}