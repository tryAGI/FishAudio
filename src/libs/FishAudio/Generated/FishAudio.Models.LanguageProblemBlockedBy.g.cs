
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum LanguageProblemBlockedBy
    {
        /// <summary>
        ///
        /// </summary>
        AsrModel,
        /// <summary>
        ///
        /// </summary>
        Engine,
        /// <summary>
        ///
        /// </summary>
        Voice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LanguageProblemBlockedByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LanguageProblemBlockedBy value)
        {
            return value switch
            {
                LanguageProblemBlockedBy.AsrModel => "asr_model",
                LanguageProblemBlockedBy.Engine => "engine",
                LanguageProblemBlockedBy.Voice => "voice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LanguageProblemBlockedBy? ToEnum(string value)
        {
            return value switch
            {
                "asr_model" => LanguageProblemBlockedBy.AsrModel,
                "engine" => LanguageProblemBlockedBy.Engine,
                "voice" => LanguageProblemBlockedBy.Voice,
                _ => null,
            };
        }
    }
}