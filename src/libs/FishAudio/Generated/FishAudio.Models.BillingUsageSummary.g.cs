
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BillingUsageSummary
    {
        /// <summary>
        /// Total metered usage cost in USD across available days in the requested window (after rate discounts and refunds, before credits). Null when no requested day has available usage data.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost_usd")]
        public string? CostUsd { get; set; }

        /// <summary>
        /// Total USD covered by credit packages across the window. Null when any available day in the window lacks ledger funding breakdown.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("covered_by_credits_usd")]
        public string? CoveredByCreditsUsd { get; set; }

        /// <summary>
        /// Total USD debited from prepaid API credit balance across the window. Null when any available day in the window lacks ledger funding breakdown.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("paid_from_balance_usd")]
        public string? PaidFromBalanceUsd { get; set; }

        /// <summary>
        /// Total metered overage in USD beyond credits and balance across the window. Null when any available day in the window lacks ledger funding breakdown.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("overage_usd")]
        public string? OverageUsd { get; set; }

        /// <summary>
        /// Total USD not covered by credit packages (paid_from_balance_usd + overage_usd). Null when any available day in the window lacks ledger funding breakdown.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("net_of_credits_usd")]
        public string? NetOfCreditsUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingUsageSummary" /> class.
        /// </summary>
        /// <param name="costUsd">
        /// Total metered usage cost in USD across available days in the requested window (after rate discounts and refunds, before credits). Null when no requested day has available usage data.
        /// </param>
        /// <param name="coveredByCreditsUsd">
        /// Total USD covered by credit packages across the window. Null when any available day in the window lacks ledger funding breakdown.
        /// </param>
        /// <param name="paidFromBalanceUsd">
        /// Total USD debited from prepaid API credit balance across the window. Null when any available day in the window lacks ledger funding breakdown.
        /// </param>
        /// <param name="overageUsd">
        /// Total metered overage in USD beyond credits and balance across the window. Null when any available day in the window lacks ledger funding breakdown.
        /// </param>
        /// <param name="netOfCreditsUsd">
        /// Total USD not covered by credit packages (paid_from_balance_usd + overage_usd). Null when any available day in the window lacks ledger funding breakdown.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingUsageSummary(
            string? costUsd,
            string? coveredByCreditsUsd,
            string? paidFromBalanceUsd,
            string? overageUsd,
            string? netOfCreditsUsd)
        {
            this.CostUsd = costUsd;
            this.CoveredByCreditsUsd = coveredByCreditsUsd;
            this.PaidFromBalanceUsd = paidFromBalanceUsd;
            this.OverageUsd = overageUsd;
            this.NetOfCreditsUsd = netOfCreditsUsd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingUsageSummary" /> class.
        /// </summary>
        public BillingUsageSummary()
        {
        }

    }
}