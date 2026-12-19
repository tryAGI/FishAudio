#nullable enable

namespace FishAudio
{
    public partial interface IAgentDisclosureClipsClient
    {
        /// <summary>
        /// List Disclosure Clips<br/>
        /// List your team's uploaded disclosure clips, newest first. Select one<br/>
        /// with `prompt.disclosure.audio_asset_id` (mode `audio`) on an agent's<br/>
        /// config.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAgentDisclosureClipsResponse> GetAgentDisclosureClipsAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Disclosure Clips<br/>
        /// List your team's uploaded disclosure clips, newest first. Select one<br/>
        /// with `prompt.disclosure.audio_asset_id` (mode `audio`) on an agent's<br/>
        /// config.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAgentDisclosureClipsResponse>> GetAgentDisclosureClipsAsResponseAsync(
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}