
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CampaignCounts
    {
        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public int? Total { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pending")]
        public int? Pending { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("in_progress")]
        public int? InProgress { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reached")]
        public int? Reached { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_reached")]
        public int? NotReached { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("do_not_call")]
        public int? DoNotCall { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalid")]
        public int? Invalid { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("removed")]
        public int? Removed { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("canceled")]
        public int? Canceled { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls_placed")]
        public int? CallsPlaced { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignCounts" /> class.
        /// </summary>
        /// <param name="total">
        /// Default Value: 0
        /// </param>
        /// <param name="pending">
        /// Default Value: 0
        /// </param>
        /// <param name="inProgress">
        /// Default Value: 0
        /// </param>
        /// <param name="reached">
        /// Default Value: 0
        /// </param>
        /// <param name="notReached">
        /// Default Value: 0
        /// </param>
        /// <param name="doNotCall">
        /// Default Value: 0
        /// </param>
        /// <param name="invalid">
        /// Default Value: 0
        /// </param>
        /// <param name="removed">
        /// Default Value: 0
        /// </param>
        /// <param name="canceled">
        /// Default Value: 0
        /// </param>
        /// <param name="callsPlaced">
        /// Default Value: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CampaignCounts(
            int? total,
            int? pending,
            int? inProgress,
            int? reached,
            int? notReached,
            int? doNotCall,
            int? invalid,
            int? removed,
            int? canceled,
            int? callsPlaced)
        {
            this.Total = total;
            this.Pending = pending;
            this.InProgress = inProgress;
            this.Reached = reached;
            this.NotReached = notReached;
            this.DoNotCall = doNotCall;
            this.Invalid = invalid;
            this.Removed = removed;
            this.Canceled = canceled;
            this.CallsPlaced = callsPlaced;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CampaignCounts" /> class.
        /// </summary>
        public CampaignCounts()
        {
        }

    }
}