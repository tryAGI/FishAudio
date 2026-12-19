
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BillingUsageItem
    {
        /// <summary>
        /// Product family (for example `tts`, `asr`, `agent`, `agent-llm`, `voice-design`, `sound-effects`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Product { get; set; }

        /// <summary>
        /// Canonical model or channel name within the product; null when grouped by product or not applicable.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// Optional billing subcategory (such as token category for `agent-llm` items).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("category")]
        public string? Category { get; set; }

        /// <summary>
        /// Canonical billing SKU (`&lt;product&gt;:&lt;model&gt;` or `&lt;product&gt;:&lt;model&gt;:&lt;category&gt;`); null when grouped by product.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sku")]
        public string? Sku { get; set; }

        /// <summary>
        /// Metering unit for `quantity` (for example `bytes`, `chars`, `seconds`, `tokens`, `requests`, `usd`); null when mixed across a product rollup.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// How this line was priced: `metered` (ordinary priced usage), `included_free` (free tier or contracted free window), or `deferred_to_invoice` (metered at $0 at call time and priced on the period-end invoice).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pricing")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.BillingUsageItemPricingJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.BillingUsageItemPricing Pricing { get; set; }

        /// <summary>
        /// Refund-adjusted metered quantity in `unit` as an exact decimal string; null when unavailable or mixed across units.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantity")]
        public string? Quantity { get; set; }

        /// <summary>
        /// Effective usage cost in USD dollars (exact decimal string, after rate discounts and refunds, before credits).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CostUsd { get; set; }

        /// <summary>
        /// Portion of `cost_usd` covered by credit packages (exact decimal string; null for `legacy_stats` days).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("covered_by_credits_usd")]
        public string? CoveredByCreditsUsd { get; set; }

        /// <summary>
        /// Portion of `cost_usd` debited from prepaid API credit balance (exact decimal string; null for `legacy_stats` days).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("paid_from_balance_usd")]
        public string? PaidFromBalanceUsd { get; set; }

        /// <summary>
        /// Portion of `cost_usd` recorded as overage beyond credits and balance (exact decimal string; null for `legacy_stats` days).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overage_usd")]
        public string? OverageUsd { get; set; }

        /// <summary>
        /// Portion of `cost_usd` not covered by credits (`paid_from_balance_usd + overage_usd`; null for `legacy_stats` days).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("net_of_credits_usd")]
        public string? NetOfCreditsUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingUsageItem" /> class.
        /// </summary>
        /// <param name="product">
        /// Product family (for example `tts`, `asr`, `agent`, `agent-llm`, `voice-design`, `sound-effects`).
        /// </param>
        /// <param name="pricing">
        /// How this line was priced: `metered` (ordinary priced usage), `included_free` (free tier or contracted free window), or `deferred_to_invoice` (metered at $0 at call time and priced on the period-end invoice).
        /// </param>
        /// <param name="costUsd">
        /// Effective usage cost in USD dollars (exact decimal string, after rate discounts and refunds, before credits).
        /// </param>
        /// <param name="model">
        /// Canonical model or channel name within the product; null when grouped by product or not applicable.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="category">
        /// Optional billing subcategory (such as token category for `agent-llm` items).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sku">
        /// Canonical billing SKU (`&lt;product&gt;:&lt;model&gt;` or `&lt;product&gt;:&lt;model&gt;:&lt;category&gt;`); null when grouped by product.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="unit">
        /// Metering unit for `quantity` (for example `bytes`, `chars`, `seconds`, `tokens`, `requests`, `usd`); null when mixed across a product rollup.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="quantity">
        /// Refund-adjusted metered quantity in `unit` as an exact decimal string; null when unavailable or mixed across units.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="coveredByCreditsUsd">
        /// Portion of `cost_usd` covered by credit packages (exact decimal string; null for `legacy_stats` days).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="paidFromBalanceUsd">
        /// Portion of `cost_usd` debited from prepaid API credit balance (exact decimal string; null for `legacy_stats` days).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="overageUsd">
        /// Portion of `cost_usd` recorded as overage beyond credits and balance (exact decimal string; null for `legacy_stats` days).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="netOfCreditsUsd">
        /// Portion of `cost_usd` not covered by credits (`paid_from_balance_usd + overage_usd`; null for `legacy_stats` days).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingUsageItem(
            string product,
            global::FishAudio.BillingUsageItemPricing pricing,
            string costUsd,
            string? model,
            string? category,
            string? sku,
            string? unit,
            string? quantity,
            string? coveredByCreditsUsd,
            string? paidFromBalanceUsd,
            string? overageUsd,
            string? netOfCreditsUsd)
        {
            this.Product = product ?? throw new global::System.ArgumentNullException(nameof(product));
            this.Model = model;
            this.Category = category;
            this.Sku = sku;
            this.Unit = unit;
            this.Pricing = pricing;
            this.Quantity = quantity;
            this.CostUsd = costUsd ?? throw new global::System.ArgumentNullException(nameof(costUsd));
            this.CoveredByCreditsUsd = coveredByCreditsUsd;
            this.PaidFromBalanceUsd = paidFromBalanceUsd;
            this.OverageUsd = overageUsd;
            this.NetOfCreditsUsd = netOfCreditsUsd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingUsageItem" /> class.
        /// </summary>
        public BillingUsageItem()
        {
        }

    }
}