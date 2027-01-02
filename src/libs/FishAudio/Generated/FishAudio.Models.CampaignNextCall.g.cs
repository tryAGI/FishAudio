
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignNextCall
    {
        /// <summary>
        /// The earliest instant of the call, moved into the calling hours.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string At { get; set; }

        /// <summary>
        /// The contact asked to be called back.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callback")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Callback { get; set; }

        /// <summary>
        /// Why the next call waits: `calling_hours`, `redial`, `callback` or `scheduled`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::FishAudio.CampaignNextCallReason? Reason { get; set; }

        /// <summary>
        /// The IANA time zone(s) that govern the next call's calling hours.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNextCall" /> class.
        /// </summary>
        /// <param name="at">
        /// The earliest instant of the call, moved into the calling hours.
        /// </param>
        /// <param name="callback">
        /// The contact asked to be called back.
        /// </param>
        /// <param name="reason">
        /// Why the next call waits: `calling_hours`, `redial`, `callback` or `scheduled`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="timezone">
        /// The IANA time zone(s) that govern the next call's calling hours.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignNextCall(
            string at,
            bool callback,
            global::FishAudio.CampaignNextCallReason? reason,
            string? timezone)
        {
            this.At = at ?? throw new global::System.ArgumentNullException(nameof(at));
            this.Callback = callback;
            this.Reason = reason;
            this.Timezone = timezone;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignNextCall" /> class.
        /// </summary>
        public CampaignNextCall()
        {
        }

    }
}