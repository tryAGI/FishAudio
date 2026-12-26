#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// Create Test<br/>
        /// Create a test: `next_reply` judges the agent's next reply against an<br/>
        /// expectation, `tool` checks the tool the agent calls next, and `simulation`<br/>
        /// lets a simulated user hold a whole conversation that is scored against<br/>
        /// success conditions. Pass `agent_ids` to attach the test right away.<br/>
        /// `channel` sets the channel a `next_reply` or `tool` test plays.<br/>
        /// The body of `GET /v1/agent/tests/{test_id}` posts back as is, so tests can<br/>
        /// be exported and imported. Tool references use your workspace's tool ids<br/>
        /// (list them with `GET /v1/agent/agents/{agent_id}/test-tools`), so an export<br/>
        /// imports cleanly within the same team and needs its tool ids remapped<br/>
        /// elsewhere. System tools go by their tool name, the same in every team.<br/>
        /// `folder_id` puts the test in a test folder of the workspace it is created<br/>
        /// in. An id that is no folder there, as in an export from another team, is<br/>
        /// ignored and the test is created outside any folder.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/tests \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "name": "Reschedules an appointment",<br/>
        ///     "test_type": "simulation",<br/>
        ///     "agent_ids": ["&lt;agent-id&gt;"],<br/>
        ///     "simulation": {<br/>
        ///       "scenario": "You are Jane. Move your Tuesday cleaning to Thursday afternoon.",<br/>
        ///       "max_turns": 10,<br/>
        ///       "success_conditions": [<br/>
        ///         {"name": "rescheduled", "description": "The agent confirms the new Thursday slot."}<br/>
        ///       ],<br/>
        ///       "tool_mocks": {<br/>
        ///         "strategy": "all",<br/>
        ///         "tools": [<br/>
        ///           {<br/>
        ///             "tool": {"id": "&lt;tool-id&gt;", "name": "Book appointment", "type": "webhook"},<br/>
        ///             "result": {"status": "confirmed"}<br/>
        ///           }<br/>
        ///         ]<br/>
        ///       }<br/>
        ///     }<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsTestsCreateResponse> AgentsTestsCreateAsync(

            global::FishAudio.PublicAgentTestCreatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Test<br/>
        /// Create a test: `next_reply` judges the agent's next reply against an<br/>
        /// expectation, `tool` checks the tool the agent calls next, and `simulation`<br/>
        /// lets a simulated user hold a whole conversation that is scored against<br/>
        /// success conditions. Pass `agent_ids` to attach the test right away.<br/>
        /// `channel` sets the channel a `next_reply` or `tool` test plays.<br/>
        /// The body of `GET /v1/agent/tests/{test_id}` posts back as is, so tests can<br/>
        /// be exported and imported. Tool references use your workspace's tool ids<br/>
        /// (list them with `GET /v1/agent/agents/{agent_id}/test-tools`), so an export<br/>
        /// imports cleanly within the same team and needs its tool ids remapped<br/>
        /// elsewhere. System tools go by their tool name, the same in every team.<br/>
        /// `folder_id` puts the test in a test folder of the workspace it is created<br/>
        /// in. An id that is no folder there, as in an export from another team, is<br/>
        /// ignored and the test is created outside any folder.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/tests \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "name": "Reschedules an appointment",<br/>
        ///     "test_type": "simulation",<br/>
        ///     "agent_ids": ["&lt;agent-id&gt;"],<br/>
        ///     "simulation": {<br/>
        ///       "scenario": "You are Jane. Move your Tuesday cleaning to Thursday afternoon.",<br/>
        ///       "max_turns": 10,<br/>
        ///       "success_conditions": [<br/>
        ///         {"name": "rescheduled", "description": "The agent confirms the new Thursday slot."}<br/>
        ///       ],<br/>
        ///       "tool_mocks": {<br/>
        ///         "strategy": "all",<br/>
        ///         "tools": [<br/>
        ///           {<br/>
        ///             "tool": {"id": "&lt;tool-id&gt;", "name": "Book appointment", "type": "webhook"},<br/>
        ///             "result": {"status": "confirmed"}<br/>
        ///           }<br/>
        ///         ]<br/>
        ///       }<br/>
        ///     }<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsTestsCreateResponse>> AgentsTestsCreateAsResponseAsync(

            global::FishAudio.PublicAgentTestCreatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Test<br/>
        /// Create a test: `next_reply` judges the agent's next reply against an<br/>
        /// expectation, `tool` checks the tool the agent calls next, and `simulation`<br/>
        /// lets a simulated user hold a whole conversation that is scored against<br/>
        /// success conditions. Pass `agent_ids` to attach the test right away.<br/>
        /// `channel` sets the channel a `next_reply` or `tool` test plays.<br/>
        /// The body of `GET /v1/agent/tests/{test_id}` posts back as is, so tests can<br/>
        /// be exported and imported. Tool references use your workspace's tool ids<br/>
        /// (list them with `GET /v1/agent/agents/{agent_id}/test-tools`), so an export<br/>
        /// imports cleanly within the same team and needs its tool ids remapped<br/>
        /// elsewhere. System tools go by their tool name, the same in every team.<br/>
        /// `folder_id` puts the test in a test folder of the workspace it is created<br/>
        /// in. An id that is no folder there, as in an export from another team, is<br/>
        /// ignored and the test is created outside any folder.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="testType">
        /// Default Value: next_reply
        /// </param>
        /// <param name="folderId">
        /// The test folder to put the test in (`/v1/agent/test-folders`). null, an empty value and `root` all mean outside any folder. An id that is not a folder of the workspace the test is created in is ignored, and the test is created outside any folder.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="conversation"></param>
        /// <param name="expectation"></param>
        /// <param name="successExamples"></param>
        /// <param name="failureExamples"></param>
        /// <param name="referencedTool">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="toolParameters"></param>
        /// <param name="verifyAbsence">
        /// Default Value: false
        /// </param>
        /// <param name="simulation">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="channel">
        /// The channel a `next_reply` or `tool` test plays, `web_voice` when left out. The agent speaks and has the tools as on that channel: client tools on `web_voice` only, `_transfer_call` on the two phone channels, `_press_keys` and `_skip_turn` on `phone_outbound`. A `tool` test cannot reference a tool its channel lacks. A `simulation` test has its own in `simulation.channel`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="dynamicVariables"></param>
        /// <param name="judge">
        /// The judge of a `next_reply` or `simulation` test. Null follows the workspace's Tests settings (`GET /v1/agent/test-settings`). A `tool` test has no judge, it is null there.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="agentIds">
        /// Agents to attach the test to. They must all be in one workspace, and the test is created there. Without agents the test goes into the API key owner's default workspace.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsTestsCreateResponse> AgentsTestsCreateAsync(
            string name,
            global::FishAudio.PublicAgentTestCreatePayloadTestType? testType = default,
            string? folderId = default,
            global::System.Collections.Generic.IList<global::FishAudio.AgentTestMessagePayload>? conversation = default,
            string? expectation = default,
            global::System.Collections.Generic.IList<string>? successExamples = default,
            global::System.Collections.Generic.IList<string>? failureExamples = default,
            global::FishAudio.AgentTestReferencedTool? referencedTool = default,
            global::System.Collections.Generic.IList<global::FishAudio.AgentTestToolParameter>? toolParameters = default,
            bool? verifyAbsence = default,
            global::FishAudio.AgentTestSimulationConfig? simulation = default,
            global::FishAudio.PublicAgentTestCreatePayloadChannel? channel = default,
            object? dynamicVariables = default,
            global::FishAudio.AgentTestJudge? judge = default,
            global::System.Collections.Generic.IList<string>? agentIds = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}