
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentConfigPatchPayloadMode
    {
        /// <summary>
        ///
        /// </summary>
        Pipeline,
        /// <summary>
        ///
        /// </summary>
        Realtime,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicAgentConfigPatchPayloadModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentConfigPatchPayloadMode value)
        {
            return value switch
            {
                PublicAgentConfigPatchPayloadMode.Pipeline => "pipeline",
                PublicAgentConfigPatchPayloadMode.Realtime => "realtime",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentConfigPatchPayloadMode? ToEnum(string value)
        {
            return value switch
            {
                "pipeline" => PublicAgentConfigPatchPayloadMode.Pipeline,
                "realtime" => PublicAgentConfigPatchPayloadMode.Realtime,
                _ => null,
            };
        }
    }
}