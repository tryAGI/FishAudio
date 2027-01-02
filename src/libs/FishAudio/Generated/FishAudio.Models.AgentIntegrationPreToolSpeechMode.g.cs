
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentIntegrationPreToolSpeechMode
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Off,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentIntegrationPreToolSpeechModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentIntegrationPreToolSpeechMode value)
        {
            return value switch
            {
                AgentIntegrationPreToolSpeechMode.Auto => "auto",
                AgentIntegrationPreToolSpeechMode.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentIntegrationPreToolSpeechMode? ToEnum(string value)
        {
            return value switch
            {
                "auto" => AgentIntegrationPreToolSpeechMode.Auto,
                "off" => AgentIntegrationPreToolSpeechMode.Off,
                _ => null,
            };
        }
    }
}