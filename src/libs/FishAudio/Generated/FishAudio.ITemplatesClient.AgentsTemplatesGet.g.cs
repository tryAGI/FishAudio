#nullable enable

namespace FishAudio
{
    public partial interface ITemplatesClient
    {
        /// <summary>
        /// Get Template<br/>
        /// Read one published agent template in full: the fields to fill in, its text<br/>
        /// in every UI language it has, and for each conversation language the agent<br/>
        /// config and the simulation tests an agent made from it has. Nothing is<br/>
        /// chosen for the caller, no language is asked for.<br/>
        /// Each `config` is in the shape of the body of<br/>
        /// `PATCH /v1/agent/agents/{agent_id}/config` and holds only the settings the<br/>
        /// template sets. Settings that request does not take are not in it. A key<br/>
        /// that is not a template, or not published, is a 404.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url https://api.fish.audio/v1/agent/templates/&lt;template-key&gt; \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsTemplatesGetResponse> AgentsTemplatesGetAsync(
            string key,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Template<br/>
        /// Read one published agent template in full: the fields to fill in, its text<br/>
        /// in every UI language it has, and for each conversation language the agent<br/>
        /// config and the simulation tests an agent made from it has. Nothing is<br/>
        /// chosen for the caller, no language is asked for.<br/>
        /// Each `config` is in the shape of the body of<br/>
        /// `PATCH /v1/agent/agents/{agent_id}/config` and holds only the settings the<br/>
        /// template sets. Settings that request does not take are not in it. A key<br/>
        /// that is not a template, or not published, is a 404.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url https://api.fish.audio/v1/agent/templates/&lt;template-key&gt; \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsTemplatesGetResponse>> AgentsTemplatesGetAsResponseAsync(
            string key,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}