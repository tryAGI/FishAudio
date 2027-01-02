#nullable enable

namespace FishAudio
{
    public partial interface IOpenAPIClient
    {
        /// <summary>
        /// Introspect the calling API key.<br/>
        /// Accepts any valid Fish API key (classic or scoped) without requiring any<br/>
        /// extra scope. Returns key metadata, granted scopes, and current-period<br/>
        /// spend-limit state when a spend limit is configured.
        /// </summary>
        /// <param name="includeAgentContext">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetKeySelfResponse> GetKeySelfAsync(
            bool? includeAgentContext = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Introspect the calling API key.<br/>
        /// Accepts any valid Fish API key (classic or scoped) without requiring any<br/>
        /// extra scope. Returns key metadata, granted scopes, and current-period<br/>
        /// spend-limit state when a spend limit is configured.
        /// </summary>
        /// <param name="includeAgentContext">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetKeySelfResponse>> GetKeySelfAsResponseAsync(
            bool? includeAgentContext = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}