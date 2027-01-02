#nullable enable

namespace FishAudio
{
    public partial interface IAgentBackgroundSoundsClient
    {
        /// <summary>
        /// Preview Background Sound<br/>
        /// Get a short-lived URL to play or download an uploaded clip. The URL<br/>
        /// points to the audio as it plays in calls: transcoded to mono Ogg/Opus<br/>
        /// and loudness-normalized, not your original upload. It works until<br/>
        /// `expires_at`, unless the clip is deleted first; after `expires_at`,<br/>
        /// call this again for a fresh one. Treat the URL as a secret and keep it<br/>
        /// out of logs.
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse> AgentsBackgroundSoundsGetPreviewAsync(
            string assetId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Preview Background Sound<br/>
        /// Get a short-lived URL to play or download an uploaded clip. The URL<br/>
        /// points to the audio as it plays in calls: transcoded to mono Ogg/Opus<br/>
        /// and loudness-normalized, not your original upload. It works until<br/>
        /// `expires_at`, unless the clip is deleted first; after `expires_at`,<br/>
        /// call this again for a fresh one. Treat the URL as a secret and keep it<br/>
        /// out of logs.
        /// </summary>
        /// <param name="assetId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsBackgroundSoundsGetPreviewResponse>> AgentsBackgroundSoundsGetPreviewAsResponseAsync(
            string assetId,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}