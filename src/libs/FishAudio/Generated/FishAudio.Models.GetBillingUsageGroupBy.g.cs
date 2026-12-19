
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: sku
    /// </summary>
    public enum GetBillingUsageGroupBy
    {
        /// <summary>
        /// `sku` (per model/SKU, default) or `product` (rolled up per product family).
        /// </summary>
        Product,
        /// <summary>
        /// `sku` (per model/SKU, default) or `product` (rolled up per product family).
        /// </summary>
        Sku,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetBillingUsageGroupByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetBillingUsageGroupBy value)
        {
            return value switch
            {
                GetBillingUsageGroupBy.Product => "product",
                GetBillingUsageGroupBy.Sku => "sku",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetBillingUsageGroupBy? ToEnum(string value)
        {
            return value switch
            {
                "product" => GetBillingUsageGroupBy.Product,
                "sku" => GetBillingUsageGroupBy.Sku,
                _ => null,
            };
        }
    }
}