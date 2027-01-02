
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// How this line was priced: `metered` (ordinary priced usage), `included_free` (free tier or contracted free window), or `deferred_to_invoice` (metered at $0 at call time and priced on the period-end invoice).
    /// </summary>
    public enum BillingUsageItemPricing
    {
        /// <summary>
        /// `metered` (ordinary priced usage), `included_free` (free tier or contracted free window), or `deferred_to_invoice` (metered at $0 at call time and priced on the period-end invoice).
        /// </summary>
        DeferredToInvoice,
        /// <summary>
        /// `metered` (ordinary priced usage), `included_free` (free tier or contracted free window), or `deferred_to_invoice` (metered at $0 at call time and priced on the period-end invoice).
        /// </summary>
        IncludedFree,
        /// <summary>
        /// `metered` (ordinary priced usage), `included_free` (free tier or contracted free window), or `deferred_to_invoice` (metered at $0 at call time and priced on the period-end invoice).
        /// </summary>
        Metered,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BillingUsageItemPricingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BillingUsageItemPricing value)
        {
            return value switch
            {
                BillingUsageItemPricing.DeferredToInvoice => "deferred_to_invoice",
                BillingUsageItemPricing.IncludedFree => "included_free",
                BillingUsageItemPricing.Metered => "metered",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BillingUsageItemPricing? ToEnum(string value)
        {
            return value switch
            {
                "deferred_to_invoice" => BillingUsageItemPricing.DeferredToInvoice,
                "included_free" => BillingUsageItemPricing.IncludedFree,
                "metered" => BillingUsageItemPricing.Metered,
                _ => null,
            };
        }
    }
}