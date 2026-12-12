
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetWalletApiCreditResponse
    {
        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_billing_history")]
        public bool? HasBillingHistory { get; set; }

        /// <summary>
        /// Default Value: normal
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("balance_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.GetWalletApiCreditResponseBalanceStatusJsonConverter))]
        public global::FishAudio.GetWalletApiCreditResponseBalanceStatus? BalanceStatus { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("package_credit")]
        public string? PackageCredit { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reserved_credit")]
        public string? ReservedCredit { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("available_credit")]
        public string? AvailableCredit { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_credit")]
        public bool? HasCredit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Credit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cumulative_top_up")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CumulativeTopUp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_phone_sha256")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasPhoneSha256 { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_free_credit")]
        public bool? HasFreeCredit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWalletApiCreditResponse" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <param name="credit"></param>
        /// <param name="cumulativeTopUp"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="hasPhoneSha256"></param>
        /// <param name="hasBillingHistory">
        /// Default Value: false
        /// </param>
        /// <param name="balanceStatus">
        /// Default Value: normal
        /// </param>
        /// <param name="packageCredit">
        /// Default Value: 0
        /// </param>
        /// <param name="reservedCredit">
        /// Default Value: 0
        /// </param>
        /// <param name="availableCredit">
        /// Default Value: 0
        /// </param>
        /// <param name="hasCredit">
        /// Default Value: false
        /// </param>
        /// <param name="hasFreeCredit">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetWalletApiCreditResponse(
            string id,
            string userId,
            string credit,
            string cumulativeTopUp,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            bool hasPhoneSha256,
            bool? hasBillingHistory,
            global::FishAudio.GetWalletApiCreditResponseBalanceStatus? balanceStatus,
            string? packageCredit,
            string? reservedCredit,
            string? availableCredit,
            bool? hasCredit,
            bool? hasFreeCredit)
        {
            this.HasBillingHistory = hasBillingHistory;
            this.BalanceStatus = balanceStatus;
            this.PackageCredit = packageCredit;
            this.ReservedCredit = reservedCredit;
            this.AvailableCredit = availableCredit;
            this.HasCredit = hasCredit;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.Credit = credit ?? throw new global::System.ArgumentNullException(nameof(credit));
            this.CumulativeTopUp = cumulativeTopUp ?? throw new global::System.ArgumentNullException(nameof(cumulativeTopUp));
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.HasPhoneSha256 = hasPhoneSha256;
            this.HasFreeCredit = hasFreeCredit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetWalletApiCreditResponse" /> class.
        /// </summary>
        public GetWalletApiCreditResponse()
        {
        }

    }
}