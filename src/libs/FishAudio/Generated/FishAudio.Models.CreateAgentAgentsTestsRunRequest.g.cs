
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentAgentsTestsRunRequest
    {
        /// <summary>
        /// Set to `true` to run every test attached to the agent. `false` is not accepted. Cannot be combined with `test_ids` or `folder_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("all")]
        public bool? All { get; set; }

        /// <summary>
        /// Run only these tests, which must be attached to the agent. Cannot be combined with `all` or `folder_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_ids")]
        public global::System.Collections.Generic.IList<string>? TestIds { get; set; }

        /// <summary>
        /// Run only the tests of this test folder that are attached to the agent. Cannot be combined with `all` or `test_ids`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("folder_id")]
        public string? FolderId { get; set; }

        /// <summary>
        /// Run every selected test this many times in this batch, in place of each test's own repeat count.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repeat_count")]
        public int? RepeatCount { get; set; }

        /// <summary>
        /// A name for the batch, shown in the run history. 1 to 120 characters after leading and trailing whitespace is removed. Left out or null, the batch has no name. It does not select tests and goes with any of `all`, `test_ids` and `folder_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsTestsRunRequest" /> class.
        /// </summary>
        /// <param name="all">
        /// Set to `true` to run every test attached to the agent. `false` is not accepted. Cannot be combined with `test_ids` or `folder_id`.
        /// </param>
        /// <param name="testIds">
        /// Run only these tests, which must be attached to the agent. Cannot be combined with `all` or `folder_id`.
        /// </param>
        /// <param name="folderId">
        /// Run only the tests of this test folder that are attached to the agent. Cannot be combined with `all` or `test_ids`.
        /// </param>
        /// <param name="repeatCount">
        /// Run every selected test this many times in this batch, in place of each test's own repeat count.
        /// </param>
        /// <param name="name">
        /// A name for the batch, shown in the run history. 1 to 120 characters after leading and trailing whitespace is removed. Left out or null, the batch has no name. It does not select tests and goes with any of `all`, `test_ids` and `folder_id`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentAgentsTestsRunRequest(
            bool? all,
            global::System.Collections.Generic.IList<string>? testIds,
            string? folderId,
            int? repeatCount,
            string? name)
        {
            this.All = all;
            this.TestIds = testIds;
            this.FolderId = folderId;
            this.RepeatCount = repeatCount;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentAgentsTestsRunRequest" /> class.
        /// </summary>
        public CreateAgentAgentsTestsRunRequest()
        {
        }

    }
}