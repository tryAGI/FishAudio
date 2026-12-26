
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BillingUsagePricingBasis
    {
        /// <summary>
        /// Effective rates already reflect contracted, tier, and promotional discounts.<br/>
        /// Default Value: after_discounts
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("discounts")]
        public string? Discounts { get; set; }

        /// <summary>
        /// cost_usd is reported before credits; covered_by_credits_usd, paid_from_balance_usd, overage_usd, and net_of_credits_usd break out funding.<br/>
        /// Default Value: broken_out
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public string? Credits { get; set; }

        /// <summary>
        /// Invoices remain authoritative and may include minimums, fixed fees, overage premiums, deferred lines, offsets, and adjustments.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invoice_authoritative")]
        public bool? InvoiceAuthoritative { get; set; }

        /// <summary>
        /// Human-readable explanation of how costs, credits, and restatements are defined.<br/>
        /// Default Value: cost_usd is metered usage valued at your effective rates (after refunds and contracted, tier, or promotional rate discounts), before applying credit packages or prepaid balance. covered_by_credits_usd is the portion covered by included, contract, grant, or trial credit packages; paid_from_balance_usd is debited from prepaid API credit; overage_usd is metered usage beyond credits and balance; net_of_credits_usd equals paid_from_balance_usd + overage_usd. Invoices are authoritative and may additionally include monthly minimums, fixed platform fees, overage premiums, deferred usage lines (pricing='deferred_to_invoice'), invoice offsets, and adjustments. Past days may be restated due to refunds, late usage settlement, or credit adjustments; re-pull the trailing 7 days on each scheduled run. Days with source='legacy_stats' come from pre-ledger historical usage counters where credit/balance/overage splits are null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingUsagePricingBasis" /> class.
        /// </summary>
        /// <param name="discounts">
        /// Effective rates already reflect contracted, tier, and promotional discounts.<br/>
        /// Default Value: after_discounts
        /// </param>
        /// <param name="credits">
        /// cost_usd is reported before credits; covered_by_credits_usd, paid_from_balance_usd, overage_usd, and net_of_credits_usd break out funding.<br/>
        /// Default Value: broken_out
        /// </param>
        /// <param name="invoiceAuthoritative">
        /// Invoices remain authoritative and may include minimums, fixed fees, overage premiums, deferred lines, offsets, and adjustments.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="description">
        /// Human-readable explanation of how costs, credits, and restatements are defined.<br/>
        /// Default Value: cost_usd is metered usage valued at your effective rates (after refunds and contracted, tier, or promotional rate discounts), before applying credit packages or prepaid balance. covered_by_credits_usd is the portion covered by included, contract, grant, or trial credit packages; paid_from_balance_usd is debited from prepaid API credit; overage_usd is metered usage beyond credits and balance; net_of_credits_usd equals paid_from_balance_usd + overage_usd. Invoices are authoritative and may additionally include monthly minimums, fixed platform fees, overage premiums, deferred usage lines (pricing='deferred_to_invoice'), invoice offsets, and adjustments. Past days may be restated due to refunds, late usage settlement, or credit adjustments; re-pull the trailing 7 days on each scheduled run. Days with source='legacy_stats' come from pre-ledger historical usage counters where credit/balance/overage splits are null.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingUsagePricingBasis(
            string? discounts,
            string? credits,
            bool? invoiceAuthoritative,
            string? description)
        {
            this.Discounts = discounts;
            this.Credits = credits;
            this.InvoiceAuthoritative = invoiceAuthoritative;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingUsagePricingBasis" /> class.
        /// </summary>
        public BillingUsagePricingBasis()
        {
        }

    }
}