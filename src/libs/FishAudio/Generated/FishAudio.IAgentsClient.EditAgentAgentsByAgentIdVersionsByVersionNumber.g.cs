#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Update Version Labels<br/>
        /// Change the title and description of a published version, including the<br/>
        /// live one. Only the labels change: the frozen configuration and its<br/>
        /// `config_hash` stay as they were. An explicit `null` clears a label, an<br/>
        /// omitted field keeps its value, and `{}` changes nothing.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="versionNumber"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/versions/3 \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "version_title": "Tighter greeting",<br/>
        ///     "version_description": null<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.PatchAgentAgentsVersionsResponse> EditAgentAgentsByAgentIdVersionsByVersionNumberAsync(
            string agentId,
            int versionNumber,

            global::FishAudio.PublicAgentVersionUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Version Labels<br/>
        /// Change the title and description of a published version, including the<br/>
        /// live one. Only the labels change: the frozen configuration and its<br/>
        /// `config_hash` stay as they were. An explicit `null` clears a label, an<br/>
        /// omitted field keeps its value, and `{}` changes nothing.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="versionNumber"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request PATCH \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents/&lt;agent-id&gt;/versions/3 \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "version_title": "Tighter greeting",<br/>
        ///     "version_description": null<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.PatchAgentAgentsVersionsResponse>> EditAgentAgentsByAgentIdVersionsByVersionNumberAsResponseAsync(
            string agentId,
            int versionNumber,

            global::FishAudio.PublicAgentVersionUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Version Labels<br/>
        /// Change the title and description of a published version, including the<br/>
        /// live one. Only the labels change: the frozen configuration and its<br/>
        /// `config_hash` stay as they were. An explicit `null` clears a label, an<br/>
        /// omitted field keeps its value, and `{}` changes nothing.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="versionNumber"></param>
        /// <param name="versionTitle">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="versionDescription">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.PatchAgentAgentsVersionsResponse> EditAgentAgentsByAgentIdVersionsByVersionNumberAsync(
            string agentId,
            int versionNumber,
            string? versionTitle = default,
            string? versionDescription = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}