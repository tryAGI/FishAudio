#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Clone Agent<br/>
        /// Copy an agent into a new draft agent in the same workspace. The body is<br/>
        /// optional: `name` (1 to 120 characters, like Create Agent) names the copy;<br/>
        /// other fields are rejected with 422. Without a name the copy is named<br/>
        /// `&lt;name&gt; copy`, with the source name cut to 115 characters so the name stays<br/>
        /// within 120 and still ends in ` copy`; if that would be identical to the<br/>
        /// source's own name, the copy is named `&lt;name&gt; copy 2` (cut the same way).<br/>
        /// The copy keeps the source's<br/>
        /// description. It takes the source's draft configuration (including<br/>
        /// secrets, tools, integration connections and the data retention setting)<br/>
        /// and any workspace knowledge sources. It starts unpublished: publish it<br/>
        /// before creating sessions with it. Public access, allowed origins and<br/>
        /// session overrides start at their defaults.<br/>
        /// Not copied: the version history, agent-private knowledge sources, phone<br/>
        /// numbers and tests. An archived source agent is a 404. Rename the copy with<br/>
        /// `PATCH /v1/agent/agents/{agent_id}`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/clone \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{"name": "Aria (Spanish)"}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentAgentsCloneResponse> CreateAgentAgentsByAgentIdCloneAsync(
            string agentId,

            global::FishAudio.CreateAgentAgentsCloneRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone Agent<br/>
        /// Copy an agent into a new draft agent in the same workspace. The body is<br/>
        /// optional: `name` (1 to 120 characters, like Create Agent) names the copy;<br/>
        /// other fields are rejected with 422. Without a name the copy is named<br/>
        /// `&lt;name&gt; copy`, with the source name cut to 115 characters so the name stays<br/>
        /// within 120 and still ends in ` copy`; if that would be identical to the<br/>
        /// source's own name, the copy is named `&lt;name&gt; copy 2` (cut the same way).<br/>
        /// The copy keeps the source's<br/>
        /// description. It takes the source's draft configuration (including<br/>
        /// secrets, tools, integration connections and the data retention setting)<br/>
        /// and any workspace knowledge sources. It starts unpublished: publish it<br/>
        /// before creating sessions with it. Public access, allowed origins and<br/>
        /// session overrides start at their defaults.<br/>
        /// Not copied: the version history, agent-private knowledge sources, phone<br/>
        /// numbers and tests. An archived source agent is a 404. Rename the copy with<br/>
        /// `PATCH /v1/agent/agents/{agent_id}`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/clone \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{"name": "Aria (Spanish)"}'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentAgentsCloneResponse>> CreateAgentAgentsByAgentIdCloneAsResponseAsync(
            string agentId,

            global::FishAudio.CreateAgentAgentsCloneRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone Agent<br/>
        /// Copy an agent into a new draft agent in the same workspace. The body is<br/>
        /// optional: `name` (1 to 120 characters, like Create Agent) names the copy;<br/>
        /// other fields are rejected with 422. Without a name the copy is named<br/>
        /// `&lt;name&gt; copy`, with the source name cut to 115 characters so the name stays<br/>
        /// within 120 and still ends in ` copy`; if that would be identical to the<br/>
        /// source's own name, the copy is named `&lt;name&gt; copy 2` (cut the same way).<br/>
        /// The copy keeps the source's<br/>
        /// description. It takes the source's draft configuration (including<br/>
        /// secrets, tools, integration connections and the data retention setting)<br/>
        /// and any workspace knowledge sources. It starts unpublished: publish it<br/>
        /// before creating sessions with it. Public access, allowed origins and<br/>
        /// session overrides start at their defaults.<br/>
        /// Not copied: the version history, agent-private knowledge sources, phone<br/>
        /// numbers and tests. An archived source agent is a 404. Rename the copy with<br/>
        /// `PATCH /v1/agent/agents/{agent_id}`.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="name">
        /// Name of the copy. Omitted, the copy is named `&lt;source name&gt; copy`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentAgentsCloneResponse> CreateAgentAgentsByAgentIdCloneAsync(
            string agentId,
            string? name = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}