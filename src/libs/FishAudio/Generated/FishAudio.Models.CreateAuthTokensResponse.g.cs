
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAuthTokensResponse
    {
        /// <summary>
        /// Single-use ephemeral token plaintext (`ek-fish-...`). Returned once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Token { get; set; }

        /// <summary>
        /// Stable non-secret identifier (`etk_...`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TokenId { get; set; }

        /// <summary>
        /// UTC timestamp after which this token can no longer be redeemed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Remaining lifetime in seconds at issuance.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_in")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ExpiresIn { get; set; }

        /// <summary>
        /// Granted scopes for this ephemeral token.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Scopes { get; set; }

        /// <summary>
        /// Whether this token is single-use.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("single_use")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool SingleUse { get; set; }

        /// <summary>
        /// Maximum session duration in seconds once connected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_session_duration_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxSessionDurationSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAuthTokensResponse" /> class.
        /// </summary>
        /// <param name="token">
        /// Single-use ephemeral token plaintext (`ek-fish-...`). Returned once.
        /// </param>
        /// <param name="tokenId">
        /// Stable non-secret identifier (`etk_...`).
        /// </param>
        /// <param name="expiresAt">
        /// UTC timestamp after which this token can no longer be redeemed.
        /// </param>
        /// <param name="expiresIn">
        /// Remaining lifetime in seconds at issuance.
        /// </param>
        /// <param name="scopes">
        /// Granted scopes for this ephemeral token.
        /// </param>
        /// <param name="singleUse">
        /// Whether this token is single-use.
        /// </param>
        /// <param name="maxSessionDurationSeconds">
        /// Maximum session duration in seconds once connected.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAuthTokensResponse(
            string token,
            string tokenId,
            global::System.DateTime expiresAt,
            int expiresIn,
            global::System.Collections.Generic.IList<string> scopes,
            bool singleUse,
            int maxSessionDurationSeconds)
        {
            this.Token = token ?? throw new global::System.ArgumentNullException(nameof(token));
            this.TokenId = tokenId ?? throw new global::System.ArgumentNullException(nameof(tokenId));
            this.ExpiresAt = expiresAt;
            this.ExpiresIn = expiresIn;
            this.Scopes = scopes ?? throw new global::System.ArgumentNullException(nameof(scopes));
            this.SingleUse = singleUse;
            this.MaxSessionDurationSeconds = maxSessionDurationSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAuthTokensResponse" /> class.
        /// </summary>
        public CreateAuthTokensResponse()
        {
        }

    }
}