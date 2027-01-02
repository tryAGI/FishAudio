
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: s3-pro
    /// </summary>
    public enum CreateTtsModel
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
    public static class CreateTtsModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateTtsModel value)
        {
            return value switch
            {
                CreateTtsModel.Drama3 => "drama-3",
                CreateTtsModel.S1 => "s1",
                CreateTtsModel.S2Pro => "s2-pro",
                CreateTtsModel.S21Pro => "s2.1-pro",
                CreateTtsModel.S21ProFree => "s2.1-pro-free",
                CreateTtsModel.S3Pro => "s3-pro",
                CreateTtsModel.S3ProFree => "s3-pro-free",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateTtsModel? ToEnum(string value)
        {
            return value switch
            {
                "drama-3" => CreateTtsModel.Drama3,
                "s1" => CreateTtsModel.S1,
                "s2-pro" => CreateTtsModel.S2Pro,
                "s2.1-pro" => CreateTtsModel.S21Pro,
                "s2.1-pro-free" => CreateTtsModel.S21ProFree,
                "s3-pro" => CreateTtsModel.S3Pro,
                "s3-pro-free" => CreateTtsModel.S3ProFree,
                _ => null,
            };
        }
    }
}