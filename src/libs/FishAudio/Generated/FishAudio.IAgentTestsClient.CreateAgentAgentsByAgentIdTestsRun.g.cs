#nullable enable

namespace FishAudio
{
    public partial interface IAgentTestsClient
    {
        /// <summary>
        /// Run Tests<br/>
        /// Start a batch that runs the agent's attached tests against its current<br/>
        /// draft, one run per test and repeat. Say which tests with one of `all`,<br/>
        /// `test_ids` and `folder_id`. `all` set to `true` runs every attached test,<br/>
        /// `test_ids` runs the listed tests, and `folder_id` runs the attached tests<br/>
        /// of one test folder. A request that names none of the three still runs<br/>
        /// every attached test. That form is deprecated, send `all` set to `true`<br/>
        /// instead. Which tests run is settled when the batch starts. A simulation<br/>
        /// test repeats<br/>
        /// `simulation.repeat_count` times, and a `repeat_count` in the body repeats<br/>
        /// every selected test that many times instead. A batch starts at most 1000<br/>
        /// runs. Runs are queued and finish in the background, simulations take<br/>
        /// minutes. Poll<br/>
        /// `GET /v1/agent/agents/{agent_id}/test-batches/{batch_id}?include_runs=false`<br/>
        /// until `completed` is true, then gate on the batch's counts. To require<br/>
        /// every run to pass, compare `passed` with `run_count`, or require `failed`,<br/>
        /// `errors` and `cancelled` all to be 0. A gate on `pass_rate`, which leaves<br/>
        /// out runs without a verdict, should also require `cancelled` to be 0. Stop<br/>
        /// a batch with<br/>
        /// `POST /v1/agent/agents/{agent_id}/test-batches/{batch_id}/cancel`.<br/>
        /// A `name` in the body names the batch in the run history, and<br/>
        /// `PATCH /v1/agent/agents/{agent_id}/test-batches/{batch_id}` changes it<br/>
        /// later.<br/>
        /// Each run that ends `passed` or `failed` is billed a platform fee per<br/>
        /// agent reply plus the LLM tokens it used. A `next_reply` or `tool` run is<br/>
        /// one reply, with the tokens of the agent and, on `next_reply`, of the<br/>
        /// judge. A simulation run bills every agent reply, with the tokens of the<br/>
        /// agent, the simulated user and the judge. `error` and `cancelled` runs are<br/>
        /// not billed. A batch returns 402 when the team has no available Agent<br/>
        /// credit and does not have an active, unsuspended contract or an Agent<br/>
        /// overdraft exemption. A `folder_id` that is not a folder, or that holds no<br/>
        /// test attached to the agent, is a 400.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/tests/run \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{"all": true}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentAgentsTestsRunResponse> CreateAgentAgentsByAgentIdTestsRunAsync(
            string agentId,

            global::FishAudio.CreateAgentAgentsTestsRunRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Run Tests<br/>
        /// Start a batch that runs the agent's attached tests against its current<br/>
        /// draft, one run per test and repeat. Say which tests with one of `all`,<br/>
        /// `test_ids` and `folder_id`. `all` set to `true` runs every attached test,<br/>
        /// `test_ids` runs the listed tests, and `folder_id` runs the attached tests<br/>
        /// of one test folder. A request that names none of the three still runs<br/>
        /// every attached test. That form is deprecated, send `all` set to `true`<br/>
        /// instead. Which tests run is settled when the batch starts. A simulation<br/>
        /// test repeats<br/>
        /// `simulation.repeat_count` times, and a `repeat_count` in the body repeats<br/>
        /// every selected test that many times instead. A batch starts at most 1000<br/>
        /// runs. Runs are queued and finish in the background, simulations take<br/>
        /// minutes. Poll<br/>
        /// `GET /v1/agent/agents/{agent_id}/test-batches/{batch_id}?include_runs=false`<br/>
        /// until `completed` is true, then gate on the batch's counts. To require<br/>
        /// every run to pass, compare `passed` with `run_count`, or require `failed`,<br/>
        /// `errors` and `cancelled` all to be 0. A gate on `pass_rate`, which leaves<br/>
        /// out runs without a verdict, should also require `cancelled` to be 0. Stop<br/>
        /// a batch with<br/>
        /// `POST /v1/agent/agents/{agent_id}/test-batches/{batch_id}/cancel`.<br/>
        /// A `name` in the body names the batch in the run history, and<br/>
        /// `PATCH /v1/agent/agents/{agent_id}/test-batches/{batch_id}` changes it<br/>
        /// later.<br/>
        /// Each run that ends `passed` or `failed` is billed a platform fee per<br/>
        /// agent reply plus the LLM tokens it used. A `next_reply` or `tool` run is<br/>
        /// one reply, with the tokens of the agent and, on `next_reply`, of the<br/>
        /// judge. A simulation run bills every agent reply, with the tokens of the<br/>
        /// agent, the simulated user and the judge. `error` and `cancelled` runs are<br/>
        /// not billed. A batch returns 402 when the team has no available Agent<br/>
        /// credit and does not have an active, unsuspended contract or an Agent<br/>
        /// overdraft exemption. A `folder_id` that is not a folder, or that holds no<br/>
        /// test attached to the agent, is a 400.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/tests/run \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{"all": true}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentAgentsTestsRunResponse>> CreateAgentAgentsByAgentIdTestsRunAsResponseAsync(
            string agentId,

            global::FishAudio.CreateAgentAgentsTestsRunRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Run Tests<br/>
        /// Start a batch that runs the agent's attached tests against its current<br/>
        /// draft, one run per test and repeat. Say which tests with one of `all`,<br/>
        /// `test_ids` and `folder_id`. `all` set to `true` runs every attached test,<br/>
        /// `test_ids` runs the listed tests, and `folder_id` runs the attached tests<br/>
        /// of one test folder. A request that names none of the three still runs<br/>
        /// every attached test. That form is deprecated, send `all` set to `true`<br/>
        /// instead. Which tests run is settled when the batch starts. A simulation<br/>
        /// test repeats<br/>
        /// `simulation.repeat_count` times, and a `repeat_count` in the body repeats<br/>
        /// every selected test that many times instead. A batch starts at most 1000<br/>
        /// runs. Runs are queued and finish in the background, simulations take<br/>
        /// minutes. Poll<br/>
        /// `GET /v1/agent/agents/{agent_id}/test-batches/{batch_id}?include_runs=false`<br/>
        /// until `completed` is true, then gate on the batch's counts. To require<br/>
        /// every run to pass, compare `passed` with `run_count`, or require `failed`,<br/>
        /// `errors` and `cancelled` all to be 0. A gate on `pass_rate`, which leaves<br/>
        /// out runs without a verdict, should also require `cancelled` to be 0. Stop<br/>
        /// a batch with<br/>
        /// `POST /v1/agent/agents/{agent_id}/test-batches/{batch_id}/cancel`.<br/>
        /// A `name` in the body names the batch in the run history, and<br/>
        /// `PATCH /v1/agent/agents/{agent_id}/test-batches/{batch_id}` changes it<br/>
        /// later.<br/>
        /// Each run that ends `passed` or `failed` is billed a platform fee per<br/>
        /// agent reply plus the LLM tokens it used. A `next_reply` or `tool` run is<br/>
        /// one reply, with the tokens of the agent and, on `next_reply`, of the<br/>
        /// judge. A simulation run bills every agent reply, with the tokens of the<br/>
        /// agent, the simulated user and the judge. `error` and `cancelled` runs are<br/>
        /// not billed. A batch returns 402 when the team has no available Agent<br/>
        /// credit and does not have an active, unsuspended contract or an Agent<br/>
        /// overdraft exemption. A `folder_id` that is not a folder, or that holds no<br/>
        /// test attached to the agent, is a 400.
        /// </summary>
        /// <param name="agentId"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentAgentsTestsRunResponse> CreateAgentAgentsByAgentIdTestsRunAsync(
            string agentId,
            bool? all = default,
            global::System.Collections.Generic.IList<string>? testIds = default,
            string? folderId = default,
            int? repeatCount = default,
            string? name = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}