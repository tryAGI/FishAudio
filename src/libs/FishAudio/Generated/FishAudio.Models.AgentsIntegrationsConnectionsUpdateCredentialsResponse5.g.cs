
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The 422 of a connect or replace call whose credentials were refused.
    /// </summary>
    public sealed partial class AgentsIntegrationsConnectionsUpdateCredentialsResponse5
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// What went wrong. About one field: `credential_required` (left empty), `invalid_characters`, `invalid_fields` (not in the form the provider uses), `address_not_found` (the provider has no account at that address). From the check with the provider: `not_connected` (it refused the credentials), `permission_denied` (they may not do what the tools need), `provider_unreachable` (no answer), `provider_error` and `rate_limited` (try again later). On a replace, `account_mismatch`: they belong to another account. More may be added; show `message` for one you do not know.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// The key of the form field to correct, as the provider's `credential` lists it. Left out when the failure is not about a single field.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        public string? Field { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsIntegrationsConnectionsUpdateCredentialsResponse5" /> class.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="message"></param>
        /// <param name="reason">
        /// What went wrong. About one field: `credential_required` (left empty), `invalid_characters`, `invalid_fields` (not in the form the provider uses), `address_not_found` (the provider has no account at that address). From the check with the provider: `not_connected` (it refused the credentials), `permission_denied` (they may not do what the tools need), `provider_unreachable` (no answer), `provider_error` and `rate_limited` (try again later). On a replace, `account_mismatch`: they belong to another account. More may be added; show `message` for one you do not know.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="field">
        /// The key of the form field to correct, as the provider's `credential` lists it. Left out when the failure is not about a single field.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsIntegrationsConnectionsUpdateCredentialsResponse5(
            int status,
            string message,
            string? reason,
            string? field)
        {
            this.Status = status;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Reason = reason;
            this.Field = field;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsIntegrationsConnectionsUpdateCredentialsResponse5" /> class.
        /// </summary>
        public AgentsIntegrationsConnectionsUpdateCredentialsResponse5()
        {
        }

    }
}