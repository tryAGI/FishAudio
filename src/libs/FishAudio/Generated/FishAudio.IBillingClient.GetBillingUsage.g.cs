#nullable enable

namespace FishAudio
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Get daily billing usage and cost breakdown<br/>
        /// Returns account-wide daily UTC usage costs in USD dollars broken down by<br/>
        /// model/SKU (or product) for the authenticated team across all API keys.<br/>
        /// Requires an API key with the `billing:read` scope (or a classic key held by<br/>
        /// an active `owner`, `admin`, or `billing` team member). `cost_usd` reflects<br/>
        /// metered usage valued at effective rates (after refunds and contracted, tier,<br/>
        /// or promotional discounts), before credit packages or prepaid balance, with<br/>
        /// funding broken out into `covered_by_credits_usd`, `paid_from_balance_usd`,<br/>
        /// `overage_usd`, and `net_of_credits_usd`.<br/>
        /// Past days may be restated due to refunds, late usage settlement, or credit<br/>
        /// adjustments; scheduled jobs should re-pull the trailing 7 days and use<br/>
        /// `days[].last_changed_at` to detect updates. Invoices remain authoritative<br/>
        /// for minimums, fixed fees, overage premiums, deferred invoice lines, and<br/>
        /// adjustments.
        /// </summary>
        /// <param name="from">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="to">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="groupBy">
        /// Default Value: sku
        /// </param>
        /// <param name="product">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="model">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="includeEmptyDays">
        /// Default Value: true
        /// </param>
        /// <param name="teamId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="xTeamId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetBillingUsageResponse> GetBillingUsageAsync(
            string? from = default,
            string? to = default,
            global::FishAudio.GetBillingUsageGroupBy? groupBy = default,
            string? product = default,
            string? model = default,
            bool? includeEmptyDays = default,
            string? teamId = default,
            string? xTeamId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get daily billing usage and cost breakdown<br/>
        /// Returns account-wide daily UTC usage costs in USD dollars broken down by<br/>
        /// model/SKU (or product) for the authenticated team across all API keys.<br/>
        /// Requires an API key with the `billing:read` scope (or a classic key held by<br/>
        /// an active `owner`, `admin`, or `billing` team member). `cost_usd` reflects<br/>
        /// metered usage valued at effective rates (after refunds and contracted, tier,<br/>
        /// or promotional discounts), before credit packages or prepaid balance, with<br/>
        /// funding broken out into `covered_by_credits_usd`, `paid_from_balance_usd`,<br/>
        /// `overage_usd`, and `net_of_credits_usd`.<br/>
        /// Past days may be restated due to refunds, late usage settlement, or credit<br/>
        /// adjustments; scheduled jobs should re-pull the trailing 7 days and use<br/>
        /// `days[].last_changed_at` to detect updates. Invoices remain authoritative<br/>
        /// for minimums, fixed fees, overage premiums, deferred invoice lines, and<br/>
        /// adjustments.
        /// </summary>
        /// <param name="from">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="to">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="groupBy">
        /// Default Value: sku
        /// </param>
        /// <param name="product">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="model">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="includeEmptyDays">
        /// Default Value: true
        /// </param>
        /// <param name="teamId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="xTeamId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetBillingUsageResponse>> GetBillingUsageAsResponseAsync(
            string? from = default,
            string? to = default,
            global::FishAudio.GetBillingUsageGroupBy? groupBy = default,
            string? product = default,
            string? model = default,
            bool? includeEmptyDays = default,
            string? teamId = default,
            string? xTeamId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}