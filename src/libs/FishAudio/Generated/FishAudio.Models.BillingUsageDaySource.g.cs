
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum BillingUsageDaySource
    {
        /// <summary>
        ///
        /// </summary>
        Ledger,
        /// <summary>
        ///
        /// </summary>
        LegacyStats,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BillingUsageDaySourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BillingUsageDaySource value)
        {
            return value switch
            {
                BillingUsageDaySource.Ledger => "ledger",
                BillingUsageDaySource.LegacyStats => "legacy_stats",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BillingUsageDaySource? ToEnum(string value)
        {
            return value switch
            {
                "ledger" => BillingUsageDaySource.Ledger,
                "legacy_stats" => BillingUsageDaySource.LegacyStats,
                _ => null,
            };
        }
    }
}