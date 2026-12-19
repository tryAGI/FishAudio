
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicTemplateConfigMode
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
    public static class PublicTemplateConfigModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicTemplateConfigMode value)
        {
            return value switch
            {
                PublicTemplateConfigMode.Pipeline => "pipeline",
                PublicTemplateConfigMode.Realtime => "realtime",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicTemplateConfigMode? ToEnum(string value)
        {
            return value switch
            {
                "pipeline" => PublicTemplateConfigMode.Pipeline,
                "realtime" => PublicTemplateConfigMode.Realtime,
                _ => null,
            };
        }
    }
}