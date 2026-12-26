
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum LanguageProblemLanguage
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
    public static class LanguageProblemLanguageExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LanguageProblemLanguage value)
        {
            return value switch
            {
                LanguageProblemLanguage.Af => "af",
                LanguageProblemLanguage.Ar => "ar",
                LanguageProblemLanguage.Bg => "bg",
                LanguageProblemLanguage.Bn => "bn",
                LanguageProblemLanguage.Ca => "ca",
                LanguageProblemLanguage.Cs => "cs",
                LanguageProblemLanguage.Da => "da",
                LanguageProblemLanguage.De => "de",
                LanguageProblemLanguage.El => "el",
                LanguageProblemLanguage.En => "en",
                LanguageProblemLanguage.Es => "es",
                LanguageProblemLanguage.Et => "et",
                LanguageProblemLanguage.Fa => "fa",
                LanguageProblemLanguage.Fi => "fi",
                LanguageProblemLanguage.Fr => "fr",
                LanguageProblemLanguage.Gu => "gu",
                LanguageProblemLanguage.He => "he",
                LanguageProblemLanguage.Hi => "hi",
                LanguageProblemLanguage.Hr => "hr",
                LanguageProblemLanguage.Hu => "hu",
                LanguageProblemLanguage.Hy => "hy",
                LanguageProblemLanguage.Id => "id",
                LanguageProblemLanguage.It => "it",
                LanguageProblemLanguage.Ja => "ja",
                LanguageProblemLanguage.Ka => "ka",
                LanguageProblemLanguage.Kk => "kk",
                LanguageProblemLanguage.Kn => "kn",
                LanguageProblemLanguage.Ko => "ko",
                LanguageProblemLanguage.Lt => "lt",
                LanguageProblemLanguage.Lv => "lv",
                LanguageProblemLanguage.Mr => "mr",
                LanguageProblemLanguage.Ms => "ms",
                LanguageProblemLanguage.Ne => "ne",
                LanguageProblemLanguage.Nl => "nl",
                LanguageProblemLanguage.No => "no",
                LanguageProblemLanguage.Pa => "pa",
                LanguageProblemLanguage.Pl => "pl",
                LanguageProblemLanguage.Pt => "pt",
                LanguageProblemLanguage.Ro => "ro",
                LanguageProblemLanguage.Ru => "ru",
                LanguageProblemLanguage.Sk => "sk",
                LanguageProblemLanguage.Sr => "sr",
                LanguageProblemLanguage.Sv => "sv",
                LanguageProblemLanguage.Ta => "ta",
                LanguageProblemLanguage.Te => "te",
                LanguageProblemLanguage.Th => "th",
                LanguageProblemLanguage.Tl => "tl",
                LanguageProblemLanguage.Tr => "tr",
                LanguageProblemLanguage.Uk => "uk",
                LanguageProblemLanguage.Ur => "ur",
                LanguageProblemLanguage.Vi => "vi",
                LanguageProblemLanguage.Zh => "zh",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LanguageProblemLanguage? ToEnum(string value)
        {
            return value switch
            {
                "af" => LanguageProblemLanguage.Af,
                "ar" => LanguageProblemLanguage.Ar,
                "bg" => LanguageProblemLanguage.Bg,
                "bn" => LanguageProblemLanguage.Bn,
                "ca" => LanguageProblemLanguage.Ca,
                "cs" => LanguageProblemLanguage.Cs,
                "da" => LanguageProblemLanguage.Da,
                "de" => LanguageProblemLanguage.De,
                "el" => LanguageProblemLanguage.El,
                "en" => LanguageProblemLanguage.En,
                "es" => LanguageProblemLanguage.Es,
                "et" => LanguageProblemLanguage.Et,
                "fa" => LanguageProblemLanguage.Fa,
                "fi" => LanguageProblemLanguage.Fi,
                "fr" => LanguageProblemLanguage.Fr,
                "gu" => LanguageProblemLanguage.Gu,
                "he" => LanguageProblemLanguage.He,
                "hi" => LanguageProblemLanguage.Hi,
                "hr" => LanguageProblemLanguage.Hr,
                "hu" => LanguageProblemLanguage.Hu,
                "hy" => LanguageProblemLanguage.Hy,
                "id" => LanguageProblemLanguage.Id,
                "it" => LanguageProblemLanguage.It,
                "ja" => LanguageProblemLanguage.Ja,
                "ka" => LanguageProblemLanguage.Ka,
                "kk" => LanguageProblemLanguage.Kk,
                "kn" => LanguageProblemLanguage.Kn,
                "ko" => LanguageProblemLanguage.Ko,
                "lt" => LanguageProblemLanguage.Lt,
                "lv" => LanguageProblemLanguage.Lv,
                "mr" => LanguageProblemLanguage.Mr,
                "ms" => LanguageProblemLanguage.Ms,
                "ne" => LanguageProblemLanguage.Ne,
                "nl" => LanguageProblemLanguage.Nl,
                "no" => LanguageProblemLanguage.No,
                "pa" => LanguageProblemLanguage.Pa,
                "pl" => LanguageProblemLanguage.Pl,
                "pt" => LanguageProblemLanguage.Pt,
                "ro" => LanguageProblemLanguage.Ro,
                "ru" => LanguageProblemLanguage.Ru,
                "sk" => LanguageProblemLanguage.Sk,
                "sr" => LanguageProblemLanguage.Sr,
                "sv" => LanguageProblemLanguage.Sv,
                "ta" => LanguageProblemLanguage.Ta,
                "te" => LanguageProblemLanguage.Te,
                "th" => LanguageProblemLanguage.Th,
                "tl" => LanguageProblemLanguage.Tl,
                "tr" => LanguageProblemLanguage.Tr,
                "uk" => LanguageProblemLanguage.Uk,
                "ur" => LanguageProblemLanguage.Ur,
                "vi" => LanguageProblemLanguage.Vi,
                "zh" => LanguageProblemLanguage.Zh,
                _ => null,
            };
        }
    }
}