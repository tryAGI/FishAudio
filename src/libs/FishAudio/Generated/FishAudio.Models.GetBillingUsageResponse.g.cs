
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetBillingUsageResponse
    {
        /// <summary>
        /// Response schema version.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schema_version")]
        public string? SchemaVersion { get; set; }

        /// <summary>
        /// Team ID whose account-wide usage is returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        /// Inclusive start UTC date (`YYYY-MM-DD`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string From { get; set; }

        /// <summary>
        /// Inclusive end UTC date (`YYYY-MM-DD`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("to")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string To { get; set; }

        /// <summary>
        /// Day boundary timezone used to bucket `days[]` (`UTC`).<br/>
        /// Default Value: UTC
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// IANA timezone used by this team's enterprise contract billing calendar (or `UTC` when no contract overrides it). Informational hint when reconciling UTC daily figures against contract invoices.<br/>
        /// Default Value: UTC
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invoice_timezone")]
        public string? InvoiceTimezone { get; set; }

        /// <summary>
        /// Currency of all monetary fields (`USD`).<br/>
        /// Default Value: USD
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        public string? Currency { get; set; }

        /// <summary>
        /// Unit of all monetary fields (`dollars`, exact decimal strings).<br/>
        /// Default Value: dollars
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount_unit")]
        public string? AmountUnit { get; set; }

        /// <summary>
        /// Definition of discount, credit, invoice, and restatement semantics.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pricing_basis")]
        public global::FishAudio.BillingUsagePricingBasis? PricingBasis { get; set; }

        /// <summary>
        /// UTC timestamp when this response snapshot was produced.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("as_of")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime AsOf { get; set; }

        /// <summary>
        /// Totals across all days returned in `days[]`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.BillingUsageSummary Summary { get; set; }

        /// <summary>
        /// Daily UTC cost and model breakdown ordered ascending by `date`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("days")]
        public global::System.Collections.Generic.IList<global::FishAudio.BillingUsageDay>? Days { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetBillingUsageResponse" /> class.
        /// </summary>
        /// <param name="teamId">
        /// Team ID whose account-wide usage is returned.
        /// </param>
        /// <param name="from">
        /// Inclusive start UTC date (`YYYY-MM-DD`).
        /// </param>
        /// <param name="to">
        /// Inclusive end UTC date (`YYYY-MM-DD`).
        /// </param>
        /// <param name="asOf">
        /// UTC timestamp when this response snapshot was produced.
        /// </param>
        /// <param name="summary">
        /// Totals across all days returned in `days[]`.
        /// </param>
        /// <param name="schemaVersion">
        /// Response schema version.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="timezone">
        /// Day boundary timezone used to bucket `days[]` (`UTC`).<br/>
        /// Default Value: UTC
        /// </param>
        /// <param name="invoiceTimezone">
        /// IANA timezone used by this team's enterprise contract billing calendar (or `UTC` when no contract overrides it). Informational hint when reconciling UTC daily figures against contract invoices.<br/>
        /// Default Value: UTC
        /// </param>
        /// <param name="currency">
        /// Currency of all monetary fields (`USD`).<br/>
        /// Default Value: USD
        /// </param>
        /// <param name="amountUnit">
        /// Unit of all monetary fields (`dollars`, exact decimal strings).<br/>
        /// Default Value: dollars
        /// </param>
        /// <param name="pricingBasis">
        /// Definition of discount, credit, invoice, and restatement semantics.
        /// </param>
        /// <param name="days">
        /// Daily UTC cost and model breakdown ordered ascending by `date`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetBillingUsageResponse(
            string teamId,
            string from,
            string to,
            global::System.DateTime asOf,
            global::FishAudio.BillingUsageSummary summary,
            string? schemaVersion,
            string? timezone,
            string? invoiceTimezone,
            string? currency,
            string? amountUnit,
            global::FishAudio.BillingUsagePricingBasis? pricingBasis,
            global::System.Collections.Generic.IList<global::FishAudio.BillingUsageDay>? days)
        {
            this.SchemaVersion = schemaVersion;
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.From = from ?? throw new global::System.ArgumentNullException(nameof(from));
            this.To = to ?? throw new global::System.ArgumentNullException(nameof(to));
            this.Timezone = timezone;
            this.InvoiceTimezone = invoiceTimezone;
            this.Currency = currency;
            this.AmountUnit = amountUnit;
            this.PricingBasis = pricingBasis;
            this.AsOf = asOf;
            this.Summary = summary ?? throw new global::System.ArgumentNullException(nameof(summary));
            this.Days = days;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetBillingUsageResponse" /> class.
        /// </summary>
        public GetBillingUsageResponse()
        {
        }

    }
}