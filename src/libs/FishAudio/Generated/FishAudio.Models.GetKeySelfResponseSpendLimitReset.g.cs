
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetKeySelfResponseSpendLimitReset
    {
        /// <summary>
        ///
        /// </summary>
        Daily,
        /// <summary>
        ///
        /// </summary>
        Monthly,
        /// <summary>
        ///
        /// </summary>
        Never,
        /// <summary>
        ///
        /// </summary>
        Weekly,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetKeySelfResponseSpendLimitResetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetKeySelfResponseSpendLimitReset value)
        {
            return value switch
            {
                GetKeySelfResponseSpendLimitReset.Daily => "daily",
                GetKeySelfResponseSpendLimitReset.Monthly => "monthly",
                GetKeySelfResponseSpendLimitReset.Never => "never",
                GetKeySelfResponseSpendLimitReset.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetKeySelfResponseSpendLimitReset? ToEnum(string value)
        {
            return value switch
            {
                "daily" => GetKeySelfResponseSpendLimitReset.Daily,
                "monthly" => GetKeySelfResponseSpendLimitReset.Monthly,
                "never" => GetKeySelfResponseSpendLimitReset.Never,
                "weekly" => GetKeySelfResponseSpendLimitReset.Weekly,
                _ => null,
            };
        }
    }
}