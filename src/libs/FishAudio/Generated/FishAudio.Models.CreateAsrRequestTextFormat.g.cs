
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.<br/>
    /// Default Value: written
    /// </summary>
    public enum CreateAsrRequestTextFormat
    {
        /// <summary>
        /// in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.
        /// </summary>
        Spoken,
        /// <summary>
        /// in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.
        /// </summary>
        Written,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAsrRequestTextFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAsrRequestTextFormat value)
        {
            return value switch
            {
                CreateAsrRequestTextFormat.Spoken => "spoken",
                CreateAsrRequestTextFormat.Written => "written",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAsrRequestTextFormat? ToEnum(string value)
        {
            return value switch
            {
                "spoken" => CreateAsrRequestTextFormat.Spoken,
                "written" => CreateAsrRequestTextFormat.Written,
                _ => null,
            };
        }
    }
}