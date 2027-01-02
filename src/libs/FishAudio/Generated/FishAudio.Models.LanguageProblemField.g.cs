
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum LanguageProblemField
    {
        /// <summary>
        ///
        /// </summary>
        VoiceAdditionalVoices,
        /// <summary>
        ///
        /// </summary>
        VoiceSpeakingLanguage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LanguageProblemFieldExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LanguageProblemField value)
        {
            return value switch
            {
                LanguageProblemField.VoiceAdditionalVoices => "voice.additional_voices",
                LanguageProblemField.VoiceSpeakingLanguage => "voice.speaking_language",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LanguageProblemField? ToEnum(string value)
        {
            return value switch
            {
                "voice.additional_voices" => LanguageProblemField.VoiceAdditionalVoices,
                "voice.speaking_language" => LanguageProblemField.VoiceSpeakingLanguage,
                _ => null,
            };
        }
    }
}