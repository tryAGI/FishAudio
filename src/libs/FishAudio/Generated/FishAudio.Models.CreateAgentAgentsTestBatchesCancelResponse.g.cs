
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentAgentsTestBatchesCancelResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("batch_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BatchId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        /// The name of the batch, null when it has none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// running until every run has finished.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateAgentAgentsTestBatchesCancelResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Completed { get; set; }

        /// <summary>
        /// Every run of the batch, one per test and repeat. It is `queued` + `running` + `passed` + `failed` + `errors` + `cancelled`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int RunCount { get; set; }

        /// <summary>
        /// Runs that have not started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("queued")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Queued { get; set; }

        /// <summary>
        /// Runs in progress.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("running")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Running { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("passed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Passed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Failed { get; set; }

        /// <summary>
        /// Runs in status `error`, which finished without a verdict.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("errors")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Errors { get; set; }

        /// <summary>
        /// Runs in status `cancelled`. They are not counted in `errors`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancelled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Cancelled { get; set; }

        /// <summary>
        /// passed / (passed + failed), null until a run passed or failed. Runs without a verdict (`error`, `cancelled`) never judged the agent and are left out.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pass_rate")]
        public double? PassRate { get; set; }

        /// <summary>
        /// When the batch was first cancelled, null if it never was.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancelled_at")]
        public global::System.DateTime? CancelledAt { get; set; }

        /// <summary>
        /// Where the batch was started: the console or the API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trigger_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateAgentAgentsTestBatchesCancelResponseTriggerSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseTriggerSource TriggerSource { get; set; }

        /// <summary>
        /// When the first run was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the last run finished, null until the batch completed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_at")]
        public global::System.DateTime? FinishedAt { get; set; }

        /// <summary>
        /// The runs of the batch. The list is empty where the runs are left out, with `include_runs=false` and in the answers to a cancel and to an update.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRun> Runs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsTestBatchesCancelResponse" /> class.
        /// </summary>
        /// <param name="batchId"></param>
        /// <param name="agentId"></param>
        /// <param name="status">
        /// running until every run has finished.
        /// </param>
        /// <param name="completed"></param>
        /// <param name="runCount">
        /// Every run of the batch, one per test and repeat. It is `queued` + `running` + `passed` + `failed` + `errors` + `cancelled`.
        /// </param>
        /// <param name="queued">
        /// Runs that have not started.
        /// </param>
        /// <param name="running">
        /// Runs in progress.
        /// </param>
        /// <param name="passed"></param>
        /// <param name="failed"></param>
        /// <param name="errors">
        /// Runs in status `error`, which finished without a verdict.
        /// </param>
        /// <param name="cancelled">
        /// Runs in status `cancelled`. They are not counted in `errors`.
        /// </param>
        /// <param name="triggerSource">
        /// Where the batch was started: the console or the API.
        /// </param>
        /// <param name="createdAt">
        /// When the first run was created.
        /// </param>
        /// <param name="runs">
        /// The runs of the batch. The list is empty where the runs are left out, with `include_runs=false` and in the answers to a cancel and to an update.
        /// </param>
        /// <param name="name">
        /// The name of the batch, null when it has none.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="passRate">
        /// passed / (passed + failed), null until a run passed or failed. Runs without a verdict (`error`, `cancelled`) never judged the agent and are left out.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="cancelledAt">
        /// When the batch was first cancelled, null if it never was.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="finishedAt">
        /// When the last run finished, null until the batch completed.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentAgentsTestBatchesCancelResponse(
            string batchId,
            string agentId,
            global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseStatus status,
            bool completed,
            int runCount,
            int queued,
            int running,
            int passed,
            int failed,
            int errors,
            int cancelled,
            global::FishAudio.CreateAgentAgentsTestBatchesCancelResponseTriggerSource triggerSource,
            global::System.DateTime createdAt,
            global::System.Collections.Generic.IList<global::FishAudio.PublicAgentTestRun> runs,
            string? name,
            double? passRate,
            global::System.DateTime? cancelledAt,
            global::System.DateTime? finishedAt)
        {
            this.BatchId = batchId ?? throw new global::System.ArgumentNullException(nameof(batchId));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.Name = name;
            this.Status = status;
            this.Completed = completed;
            this.RunCount = runCount;
            this.Queued = queued;
            this.Running = running;
            this.Passed = passed;
            this.Failed = failed;
            this.Errors = errors;
            this.Cancelled = cancelled;
            this.PassRate = passRate;
            this.CancelledAt = cancelledAt;
            this.TriggerSource = triggerSource;
            this.CreatedAt = createdAt;
            this.FinishedAt = finishedAt;
            this.Runs = runs ?? throw new global::System.ArgumentNullException(nameof(runs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsTestBatchesCancelResponse" /> class.
        /// </summary>
        public CreateAgentAgentsTestBatchesCancelResponse()
        {
        }

    }
}