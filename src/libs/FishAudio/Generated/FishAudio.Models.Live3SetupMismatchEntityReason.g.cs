
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// unsupported_language: live3 does not speak the language, or one of its own voices meets a language other than English. invalid_config: the voice is no Voice Library voice or clone the workspace can use.
    /// </summary>
    public enum Live3SetupMismatchEntityReason
    {
        /// <summary>
        /// live3 does not speak the language, or one of its own voices meets a language other than English. invalid_config: the voice is no Voice Library voice or clone the workspace can use.
        /// </summary>
        InvalidConfig,
        /// <summary>
        /// live3 does not speak the language, or one of its own voices meets a language other than English. invalid_config: the voice is no Voice Library voice or clone the workspace can use.
        /// </summary>
        UnsupportedLanguage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Live3SetupMismatchEntityReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Live3SetupMismatchEntityReason value)
        {
            return value switch
            {
                Live3SetupMismatchEntityReason.InvalidConfig => "invalid_config",
                Live3SetupMismatchEntityReason.UnsupportedLanguage => "unsupported_language",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Live3SetupMismatchEntityReason? ToEnum(string value)
        {
            return value switch
            {
                "invalid_config" => Live3SetupMismatchEntityReason.InvalidConfig,
                "unsupported_language" => Live3SetupMismatchEntityReason.UnsupportedLanguage,
                _ => null,
            };
        }
    }
}