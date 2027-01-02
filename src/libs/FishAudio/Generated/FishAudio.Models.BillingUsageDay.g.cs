
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BillingUsageDay
    {
        /// <summary>
        /// UTC calendar date (`YYYY-MM-DD`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("date")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Date { get; set; }

        /// <summary>
        /// True when usage data is available for this UTC day; false for dates prior to retained billing history.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("available")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Available { get; set; }

        /// <summary>
        /// Backing data source for this day (`ledger` or `legacy_stats`); null when `available` is false.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public global::FishAudio.BillingUsageDaySource? Source { get; set; }

        /// <summary>
        /// True only for the current in-progress UTC day; false for completed UTC days.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_partial")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsPartial { get; set; }

        /// <summary>
        /// UTC timestamp when this day's figures were last materialized or computed live. Changes when a past day is restated.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_changed_at")]
        public global::System.DateTime? LastChangedAt { get; set; }

        /// <summary>
        /// Total metered usage cost for this UTC day in USD dollars; null when `available` is false.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost_usd")]
        public string? CostUsd { get; set; }

        /// <summary>
        /// Total USD covered by credit packages on this day; null for `legacy_stats` or unavailable days.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("covered_by_credits_usd")]
        public string? CoveredByCreditsUsd { get; set; }

        /// <summary>
        /// Total USD debited from prepaid API credit balance on this day; null for `legacy_stats` or unavailable days.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("paid_from_balance_usd")]
        public string? PaidFromBalanceUsd { get; set; }

        /// <summary>
        /// Total metered overage in USD on this day; null for `legacy_stats` or unavailable days.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overage_usd")]
        public string? OverageUsd { get; set; }

        /// <summary>
        /// Total USD not covered by credit packages (`paid_from_balance_usd + overage_usd`); null for `legacy_stats` or unavailable days.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("net_of_credits_usd")]
        public string? NetOfCreditsUsd { get; set; }

        /// <summary>
        /// Per-model/SKU (or per-product when `group_by=product`) breakdown for this UTC day.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::FishAudio.BillingUsageItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingUsageDay" /> class.
        /// </summary>
        /// <param name="date">
        /// UTC calendar date (`YYYY-MM-DD`).
        /// </param>
        /// <param name="available">
        /// True when usage data is available for this UTC day; false for dates prior to retained billing history.
        /// </param>
        /// <param name="isPartial">
        /// True only for the current in-progress UTC day; false for completed UTC days.
        /// </param>
        /// <param name="source">
        /// Backing data source for this day (`ledger` or `legacy_stats`); null when `available` is false.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="lastChangedAt">
        /// UTC timestamp when this day's figures were last materialized or computed live. Changes when a past day is restated.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="costUsd">
        /// Total metered usage cost for this UTC day in USD dollars; null when `available` is false.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="coveredByCreditsUsd">
        /// Total USD covered by credit packages on this day; null for `legacy_stats` or unavailable days.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="paidFromBalanceUsd">
        /// Total USD debited from prepaid API credit balance on this day; null for `legacy_stats` or unavailable days.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="overageUsd">
        /// Total metered overage in USD on this day; null for `legacy_stats` or unavailable days.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="netOfCreditsUsd">
        /// Total USD not covered by credit packages (`paid_from_balance_usd + overage_usd`); null for `legacy_stats` or unavailable days.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="items">
        /// Per-model/SKU (or per-product when `group_by=product`) breakdown for this UTC day.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingUsageDay(
            string date,
            bool available,
            bool isPartial,
            global::FishAudio.BillingUsageDaySource? source,
            global::System.DateTime? lastChangedAt,
            string? costUsd,
            string? coveredByCreditsUsd,
            string? paidFromBalanceUsd,
            string? overageUsd,
            string? netOfCreditsUsd,
            global::System.Collections.Generic.IList<global::FishAudio.BillingUsageItem>? items)
        {
            this.Date = date ?? throw new global::System.ArgumentNullException(nameof(date));
            this.Available = available;
            this.Source = source;
            this.IsPartial = isPartial;
            this.LastChangedAt = lastChangedAt;
            this.CostUsd = costUsd;
            this.CoveredByCreditsUsd = coveredByCreditsUsd;
            this.PaidFromBalanceUsd = paidFromBalanceUsd;
            this.OverageUsd = overageUsd;
            this.NetOfCreditsUsd = netOfCreditsUsd;
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingUsageDay" /> class.
        /// </summary>
        public BillingUsageDay()
        {
        }

    }
}