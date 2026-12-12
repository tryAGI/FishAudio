#nullable enable

namespace FishAudio
{
    public partial interface IAgentDisclosureClipsClient
    {
        /// <summary>
        /// Delete Disclosure Clip<br/>
        /// Deletes the clip. An agent still naming it in<br/>
        /// `prompt.disclosure.audio_asset_id` says the disclosure's `text` in its<br/>
        /// own voice from its next session on, rather than failing the call.
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAgentDisclosureClipsByAssetIdAsync(
            string assetId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Disclosure Clip<br/>
        /// Deletes the clip. An agent still naming it in<br/>
        /// `prompt.disclosure.audio_asset_id` says the disclosure's `text` in its<br/>
        /// own voice from its next session on, rather than failing the call.
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse> DeleteAgentDisclosureClipsByAssetIdAsResponseAsync(
            string assetId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}