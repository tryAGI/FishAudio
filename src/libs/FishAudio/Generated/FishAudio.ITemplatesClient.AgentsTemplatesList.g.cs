#nullable enable

namespace FishAudio
{
    public partial interface ITemplatesClient
    {
        /// <summary>
        /// List Templates<br/>
        /// List the agent templates the platform has published, ordered by their<br/>
        /// position in the console's gallery, then by key. Templates are the same for<br/>
        /// every team. Each carries its name, description and tags in every UI<br/>
        /// language it has, and the conversation languages it has content in. Read<br/>
        /// one with `GET /v1/agent/templates/{key}` for the rest.<br/>
        /// Unlike the other lists, this one is not paginated: the templates are a<br/>
        /// small set the platform maintains, and the response has no cursor. Every<br/>
        /// published template is in `templates`.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url https://api.fish.audio/v1/agent/templates \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsTemplatesListResponse> AgentsTemplatesListAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Templates<br/>
        /// List the agent templates the platform has published, ordered by their<br/>
        /// position in the console's gallery, then by key. Templates are the same for<br/>
        /// every team. Each carries its name, description and tags in every UI<br/>
        /// language it has, and the conversation languages it has content in. Read<br/>
        /// one with `GET /v1/agent/templates/{key}` for the rest.<br/>
        /// Unlike the other lists, this one is not paginated: the templates are a<br/>
        /// small set the platform maintains, and the response has no cursor. Every<br/>
        /// published template is in `templates`.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request GET \<br/>
        ///   --url https://api.fish.audio/v1/agent/templates \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsTemplatesListResponse>> AgentsTemplatesListAsResponseAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}