
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentSessionEngineRefusalReason
    {
        /// <summary>
        ///
        /// </summary>
        EngineUnavailable,
        /// <summary>
        ///
        /// </summary>
        InvalidConfig,
        /// <summary>
        ///
        /// </summary>
        UnsupportedLanguage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentSessionEngineRefusalReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSessionEngineRefusalReason value)
        {
            return value switch
            {
                AgentSessionEngineRefusalReason.EngineUnavailable => "engine_unavailable",
                AgentSessionEngineRefusalReason.InvalidConfig => "invalid_config",
                AgentSessionEngineRefusalReason.UnsupportedLanguage => "unsupported_language",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSessionEngineRefusalReason? ToEnum(string value)
        {
            return value switch
            {
                "engine_unavailable" => AgentSessionEngineRefusalReason.EngineUnavailable,
                "invalid_config" => AgentSessionEngineRefusalReason.InvalidConfig,
                "unsupported_language" => AgentSessionEngineRefusalReason.UnsupportedLanguage,
                _ => null,
            };
        }
    }
}