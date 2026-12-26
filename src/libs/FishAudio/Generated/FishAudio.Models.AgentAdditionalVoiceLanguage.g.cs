
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A language the agent may switch to mid-call. Same codes as voice.speaking_language.
    /// </summary>
    public enum AgentAdditionalVoiceLanguage
    {
        /// <summary>
        ///
        /// </summary>
        Af,
        /// <summary>
        ///
        /// </summary>
        Ar,
        /// <summary>
        ///
        /// </summary>
        Bg,
        /// <summary>
        ///
        /// </summary>
        Bn,
        /// <summary>
        ///
        /// </summary>
        Ca,
        /// <summary>
        ///
        /// </summary>
        Cs,
        /// <summary>
        ///
        /// </summary>
        Da,
        /// <summary>
        ///
        /// </summary>
        De,
        /// <summary>
        ///
        /// </summary>
        El,
        /// <summary>
        ///
        /// </summary>
        En,
        /// <summary>
        ///
        /// </summary>
        Es,
        /// <summary>
        ///
        /// </summary>
        Et,
        /// <summary>
        ///
        /// </summary>
        Fa,
        /// <summary>
        ///
        /// </summary>
        Fi,
        /// <summary>
        ///
        /// </summary>
        Fr,
        /// <summary>
        ///
        /// </summary>
        Gu,
        /// <summary>
        ///
        /// </summary>
        He,
        /// <summary>
        ///
        /// </summary>
        Hi,
        /// <summary>
        ///
        /// </summary>
        Hr,
        /// <summary>
        ///
        /// </summary>
        Hu,
        /// <summary>
        ///
        /// </summary>
        Hy,
        /// <summary>
        ///
        /// </summary>
        Id,
        /// <summary>
        ///
        /// </summary>
        It,
        /// <summary>
        ///
        /// </summary>
        Ja,
        /// <summary>
        ///
        /// </summary>
        Ka,
        /// <summary>
        ///
        /// </summary>
        Kk,
        /// <summary>
        ///
        /// </summary>
        Kn,
        /// <summary>
        ///
        /// </summary>
        Ko,
        /// <summary>
        ///
        /// </summary>
        Lt,
        /// <summary>
        ///
        /// </summary>
        Lv,
        /// <summary>
        ///
        /// </summary>
        Mr,
        /// <summary>
        ///
        /// </summary>
        Ms,
        /// <summary>
        ///
        /// </summary>
        Ne,
        /// <summary>
        ///
        /// </summary>
        Nl,
        /// <summary>
        ///
        /// </summary>
        No,
        /// <summary>
        ///
        /// </summary>
        Pa,
        /// <summary>
        ///
        /// </summary>
        Pl,
        /// <summary>
        ///
        /// </summary>
        Pt,
        /// <summary>
        ///
        /// </summary>
        Ro,
        /// <summary>
        ///
        /// </summary>
        Ru,
        /// <summary>
        ///
        /// </summary>
        Sk,
        /// <summary>
        ///
        /// </summary>
        Sr,
        /// <summary>
        ///
        /// </summary>
        Sv,
        /// <summary>
        ///
        /// </summary>
        Ta,
        /// <summary>
        ///
        /// </summary>
        Te,
        /// <summary>
        ///
        /// </summary>
        Th,
        /// <summary>
        ///
        /// </summary>
        Tl,
        /// <summary>
        ///
        /// </summary>
        Tr,
        /// <summary>
        ///
        /// </summary>
        Uk,
        /// <summary>
        ///
        /// </summary>
        Ur,
        /// <summary>
        ///
        /// </summary>
        Vi,
        /// <summary>
        ///
        /// </summary>
        Zh,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentAdditionalVoiceLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentAdditionalVoiceLanguage value)
        {
            return value switch
            {
                AgentAdditionalVoiceLanguage.Af => "af",
                AgentAdditionalVoiceLanguage.Ar => "ar",
                AgentAdditionalVoiceLanguage.Bg => "bg",
                AgentAdditionalVoiceLanguage.Bn => "bn",
                AgentAdditionalVoiceLanguage.Ca => "ca",
                AgentAdditionalVoiceLanguage.Cs => "cs",
                AgentAdditionalVoiceLanguage.Da => "da",
                AgentAdditionalVoiceLanguage.De => "de",
                AgentAdditionalVoiceLanguage.El => "el",
                AgentAdditionalVoiceLanguage.En => "en",
                AgentAdditionalVoiceLanguage.Es => "es",
                AgentAdditionalVoiceLanguage.Et => "et",
                AgentAdditionalVoiceLanguage.Fa => "fa",
                AgentAdditionalVoiceLanguage.Fi => "fi",
                AgentAdditionalVoiceLanguage.Fr => "fr",
                AgentAdditionalVoiceLanguage.Gu => "gu",
                AgentAdditionalVoiceLanguage.He => "he",
                AgentAdditionalVoiceLanguage.Hi => "hi",
                AgentAdditionalVoiceLanguage.Hr => "hr",
                AgentAdditionalVoiceLanguage.Hu => "hu",
                AgentAdditionalVoiceLanguage.Hy => "hy",
                AgentAdditionalVoiceLanguage.Id => "id",
                AgentAdditionalVoiceLanguage.It => "it",
                AgentAdditionalVoiceLanguage.Ja => "ja",
                AgentAdditionalVoiceLanguage.Ka => "ka",
                AgentAdditionalVoiceLanguage.Kk => "kk",
                AgentAdditionalVoiceLanguage.Kn => "kn",
                AgentAdditionalVoiceLanguage.Ko => "ko",
                AgentAdditionalVoiceLanguage.Lt => "lt",
                AgentAdditionalVoiceLanguage.Lv => "lv",
                AgentAdditionalVoiceLanguage.Mr => "mr",
                AgentAdditionalVoiceLanguage.Ms => "ms",
                AgentAdditionalVoiceLanguage.Ne => "ne",
                AgentAdditionalVoiceLanguage.Nl => "nl",
                AgentAdditionalVoiceLanguage.No => "no",
                AgentAdditionalVoiceLanguage.Pa => "pa",
                AgentAdditionalVoiceLanguage.Pl => "pl",
                AgentAdditionalVoiceLanguage.Pt => "pt",
                AgentAdditionalVoiceLanguage.Ro => "ro",
                AgentAdditionalVoiceLanguage.Ru => "ru",
                AgentAdditionalVoiceLanguage.Sk => "sk",
                AgentAdditionalVoiceLanguage.Sr => "sr",
                AgentAdditionalVoiceLanguage.Sv => "sv",
                AgentAdditionalVoiceLanguage.Ta => "ta",
                AgentAdditionalVoiceLanguage.Te => "te",
                AgentAdditionalVoiceLanguage.Th => "th",
                AgentAdditionalVoiceLanguage.Tl => "tl",
                AgentAdditionalVoiceLanguage.Tr => "tr",
                AgentAdditionalVoiceLanguage.Uk => "uk",
                AgentAdditionalVoiceLanguage.Ur => "ur",
                AgentAdditionalVoiceLanguage.Vi => "vi",
                AgentAdditionalVoiceLanguage.Zh => "zh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentAdditionalVoiceLanguage? ToEnum(string value)
        {
            return value switch
            {
                "af" => AgentAdditionalVoiceLanguage.Af,
                "ar" => AgentAdditionalVoiceLanguage.Ar,
                "bg" => AgentAdditionalVoiceLanguage.Bg,
                "bn" => AgentAdditionalVoiceLanguage.Bn,
                "ca" => AgentAdditionalVoiceLanguage.Ca,
                "cs" => AgentAdditionalVoiceLanguage.Cs,
                "da" => AgentAdditionalVoiceLanguage.Da,
                "de" => AgentAdditionalVoiceLanguage.De,
                "el" => AgentAdditionalVoiceLanguage.El,
                "en" => AgentAdditionalVoiceLanguage.En,
                "es" => AgentAdditionalVoiceLanguage.Es,
                "et" => AgentAdditionalVoiceLanguage.Et,
                "fa" => AgentAdditionalVoiceLanguage.Fa,
                "fi" => AgentAdditionalVoiceLanguage.Fi,
                "fr" => AgentAdditionalVoiceLanguage.Fr,
                "gu" => AgentAdditionalVoiceLanguage.Gu,
                "he" => AgentAdditionalVoiceLanguage.He,
                "hi" => AgentAdditionalVoiceLanguage.Hi,
                "hr" => AgentAdditionalVoiceLanguage.Hr,
                "hu" => AgentAdditionalVoiceLanguage.Hu,
                "hy" => AgentAdditionalVoiceLanguage.Hy,
                "id" => AgentAdditionalVoiceLanguage.Id,
                "it" => AgentAdditionalVoiceLanguage.It,
                "ja" => AgentAdditionalVoiceLanguage.Ja,
                "ka" => AgentAdditionalVoiceLanguage.Ka,
                "kk" => AgentAdditionalVoiceLanguage.Kk,
                "kn" => AgentAdditionalVoiceLanguage.Kn,
                "ko" => AgentAdditionalVoiceLanguage.Ko,
                "lt" => AgentAdditionalVoiceLanguage.Lt,
                "lv" => AgentAdditionalVoiceLanguage.Lv,
                "mr" => AgentAdditionalVoiceLanguage.Mr,
                "ms" => AgentAdditionalVoiceLanguage.Ms,
                "ne" => AgentAdditionalVoiceLanguage.Ne,
                "nl" => AgentAdditionalVoiceLanguage.Nl,
                "no" => AgentAdditionalVoiceLanguage.No,
                "pa" => AgentAdditionalVoiceLanguage.Pa,
                "pl" => AgentAdditionalVoiceLanguage.Pl,
                "pt" => AgentAdditionalVoiceLanguage.Pt,
                "ro" => AgentAdditionalVoiceLanguage.Ro,
                "ru" => AgentAdditionalVoiceLanguage.Ru,
                "sk" => AgentAdditionalVoiceLanguage.Sk,
                "sr" => AgentAdditionalVoiceLanguage.Sr,
                "sv" => AgentAdditionalVoiceLanguage.Sv,
                "ta" => AgentAdditionalVoiceLanguage.Ta,
                "te" => AgentAdditionalVoiceLanguage.Te,
                "th" => AgentAdditionalVoiceLanguage.Th,
                "tl" => AgentAdditionalVoiceLanguage.Tl,
                "tr" => AgentAdditionalVoiceLanguage.Tr,
                "uk" => AgentAdditionalVoiceLanguage.Uk,
                "ur" => AgentAdditionalVoiceLanguage.Ur,
                "vi" => AgentAdditionalVoiceLanguage.Vi,
                "zh" => AgentAdditionalVoiceLanguage.Zh,
                _ => null,
            };
        }
    }
}