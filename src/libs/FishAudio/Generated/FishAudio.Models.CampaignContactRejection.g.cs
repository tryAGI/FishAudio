
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignContactRejection
    {
        /// <summary>
        /// The row's position in `contacts`, from 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Index { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("to_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Reason { get; set; }

        /// <summary>
        /// `duplicate`: the contact already there.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_id")]
        public string? ContactId { get; set; }

        /// <summary>
        /// `missing_dynamic_variables`: the names.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("variables")]
        public global::System.Collections.Generic.IList<string>? Variables { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactRejection" /> class.
        /// </summary>
        /// <param name="index">
        /// The row's position in `contacts`, from 0.
        /// </param>
        /// <param name="toNumber"></param>
        /// <param name="reason"></param>
        /// <param name="contactId">
        /// `duplicate`: the contact already there.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="variables">
        /// `missing_dynamic_variables`: the names.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignContactRejection(
            int index,
            string toNumber,
            string reason,
            string? contactId,
            global::System.Collections.Generic.IList<string>? variables)
        {
            this.Index = index;
            this.ToNumber = toNumber ?? throw new global::System.ArgumentNullException(nameof(toNumber));
            this.Reason = reason ?? throw new global::System.ArgumentNullException(nameof(reason));
            this.ContactId = contactId;
            this.Variables = variables;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignContactRejection" /> class.
        /// </summary>
        public CampaignContactRejection()
        {
        }

    }
}