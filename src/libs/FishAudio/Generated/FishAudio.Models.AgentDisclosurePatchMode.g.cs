
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentDisclosurePatchMode
    {
        /// <summary>
        ///
        /// </summary>
        Audio,
        /// <summary>
        ///
        /// </summary>
        Off,
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentDisclosurePatchModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentDisclosurePatchMode value)
        {
            return value switch
            {
                AgentDisclosurePatchMode.Audio => "audio",
                AgentDisclosurePatchMode.Off => "off",
                AgentDisclosurePatchMode.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentDisclosurePatchMode? ToEnum(string value)
        {
            return value switch
            {
                "audio" => AgentDisclosurePatchMode.Audio,
                "off" => AgentDisclosurePatchMode.Off,
                "text" => AgentDisclosurePatchMode.Text,
                _ => null,
            };
        }
    }
}