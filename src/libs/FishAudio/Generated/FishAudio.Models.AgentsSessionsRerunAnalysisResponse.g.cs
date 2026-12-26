
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The post-call analysis of the session.
    /// </summary>
    public sealed partial class AgentsSessionsRerunAnalysisResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentsSessionsRerunAnalysisResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus Status { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public string? Summary { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisDataValue>? Data { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria_results")]
        public global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisCriterionResult>? CriteriaResults { get; set; }

        /// <summary>
        /// error: why the analysis failed. Null for every other status.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// True when the transcript still looked cut short after the analysis waited for it, so the summary, data and criteria may rest on an incomplete conversation. Can be true for completed and skipped.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript_incomplete")]
        public bool? TranscriptIncomplete { get; set; }

        /// <summary>
        /// True when the analysis output reached its length limit before writing every configured item. Completed entries are kept, and unreached data fields or criteria return null or unknown.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_limit_reached")]
        public bool? OutputLimitReached { get; set; }

        /// <summary>
        /// When the analysis finished, as an RFC 3339 timestamp in UTC, for example `2026-07-20T06:05:07.250000Z`. Null while it has not finished.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_at")]
        public string? FinishedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsSessionsRerunAnalysisResponse" /> class.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="summary">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="data"></param>
        /// <param name="criteriaResults"></param>
        /// <param name="error">
        /// error: why the analysis failed. Null for every other status.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="transcriptIncomplete">
        /// True when the transcript still looked cut short after the analysis waited for it, so the summary, data and criteria may rest on an incomplete conversation. Can be true for completed and skipped.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="outputLimitReached">
        /// True when the analysis output reached its length limit before writing every configured item. Completed entries are kept, and unreached data fields or criteria return null or unknown.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="finishedAt">
        /// When the analysis finished, as an RFC 3339 timestamp in UTC, for example `2026-07-20T06:05:07.250000Z`. Null while it has not finished.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsSessionsRerunAnalysisResponse(
            global::FishAudio.AgentsSessionsRerunAnalysisResponseStatus status,
            string? summary,
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisDataValue>? data,
            global::System.Collections.Generic.IList<global::FishAudio.AgentSessionAnalysisCriterionResult>? criteriaResults,
            string? error,
            bool? transcriptIncomplete,
            bool? outputLimitReached,
            string? finishedAt)
        {
            this.Status = status;
            this.Summary = summary;
            this.Data = data;
            this.CriteriaResults = criteriaResults;
            this.Error = error;
            this.TranscriptIncomplete = transcriptIncomplete;
            this.OutputLimitReached = outputLimitReached;
            this.FinishedAt = finishedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsSessionsRerunAnalysisResponse" /> class.
        /// </summary>
        public AgentsSessionsRerunAnalysisResponse()
        {
        }

    }
}