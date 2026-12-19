
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: s3-pro
    /// </summary>
    public enum CreateTtsStreamWithTimestampModel
    {
        /// <summary>
        ///
        /// </summary>
        Drama3,
        /// <summary>
        ///
        /// </summary>
        S1,
        /// <summary>
        ///
        /// </summary>
        S2Pro,
        /// <summary>
        ///
        /// </summary>
        S21Pro,
        /// <summary>
        ///
        /// </summary>
        S21ProFree,
        /// <summary>
        ///
        /// </summary>
        S3Pro,
        /// <summary>
        ///
        /// </summary>
        S3ProFree,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateTtsStreamWithTimestampModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTtsStreamWithTimestampModel value)
        {
            return value switch
            {
                CreateTtsStreamWithTimestampModel.Drama3 => "drama-3",
                CreateTtsStreamWithTimestampModel.S1 => "s1",
                CreateTtsStreamWithTimestampModel.S2Pro => "s2-pro",
                CreateTtsStreamWithTimestampModel.S21Pro => "s2.1-pro",
                CreateTtsStreamWithTimestampModel.S21ProFree => "s2.1-pro-free",
                CreateTtsStreamWithTimestampModel.S3Pro => "s3-pro",
                CreateTtsStreamWithTimestampModel.S3ProFree => "s3-pro-free",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTtsStreamWithTimestampModel? ToEnum(string value)
        {
            return value switch
            {
                "drama-3" => CreateTtsStreamWithTimestampModel.Drama3,
                "s1" => CreateTtsStreamWithTimestampModel.S1,
                "s2-pro" => CreateTtsStreamWithTimestampModel.S2Pro,
                "s2.1-pro" => CreateTtsStreamWithTimestampModel.S21Pro,
                "s2.1-pro-free" => CreateTtsStreamWithTimestampModel.S21ProFree,
                "s3-pro" => CreateTtsStreamWithTimestampModel.S3Pro,
                "s3-pro-free" => CreateTtsStreamWithTimestampModel.S3ProFree,
                _ => null,
            };
        }
    }
}