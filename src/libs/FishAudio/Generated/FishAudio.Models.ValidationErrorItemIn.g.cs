
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum ValidationErrorItemIn
    {
        /// <summary>
        ///
        /// </summary>
        Body,
        /// <summary>
        ///
        /// </summary>
        Cookie,
        /// <summary>
        ///
        /// </summary>
        Header,
        /// <summary>
        ///
        /// </summary>
        Query,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ValidationErrorItemInExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ValidationErrorItemIn value)
        {
            return value switch
            {
                ValidationErrorItemIn.Body => "body",
                ValidationErrorItemIn.Cookie => "cookie",
                ValidationErrorItemIn.Header => "header",
                ValidationErrorItemIn.Query => "query",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ValidationErrorItemIn? ToEnum(string value)
        {
            return value switch
            {
                "body" => ValidationErrorItemIn.Body,
                "cookie" => ValidationErrorItemIn.Cookie,
                "header" => ValidationErrorItemIn.Header,
                "query" => ValidationErrorItemIn.Query,
                _ => null,
            };
        }
    }
}