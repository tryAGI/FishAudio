
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The calls sorted under other outcomes than the campaign holds now,<br/>
    /// and what sorting them again costs.
    /// </summary>
    public sealed partial class CreateAgentCampaignsOutcomesRejudgeResponse
    {
        /// <summary>
        /// Calls that keep the outcome they were sorted into under outcomes the campaign has changed since. 0 when there is none, and 0 again once the outcomes are put back as they were when the calls were sorted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Calls { get; set; }

        /// <summary>
        /// USD for one call sorted again.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RateUsd { get; set; }

        /// <summary>
        /// `calls` times `rate_usd`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AmountUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentCampaignsOutcomesRejudgeResponse" /> class.
        /// </summary>
        /// <param name="calls">
        /// Calls that keep the outcome they were sorted into under outcomes the campaign has changed since. 0 when there is none, and 0 again once the outcomes are put back as they were when the calls were sorted.
        /// </param>
        /// <param name="rateUsd">
        /// USD for one call sorted again.
        /// </param>
        /// <param name="amountUsd">
        /// `calls` times `rate_usd`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentCampaignsOutcomesRejudgeResponse(
            int calls,
            string rateUsd,
            string amountUsd)
        {
            this.Calls = calls;
            this.RateUsd = rateUsd ?? throw new global::System.ArgumentNullException(nameof(rateUsd));
            this.AmountUsd = amountUsd ?? throw new global::System.ArgumentNullException(nameof(amountUsd));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentCampaignsOutcomesRejudgeResponse" /> class.
        /// </summary>
        public CreateAgentCampaignsOutcomesRejudgeResponse()
        {
        }

    }
}