#nullable enable

namespace FishAudio
{
    public partial interface IAgentDisclosureClipsClient
    {
        /// <summary>
        /// Create Disclosure Clip<br/>
        /// Upload a recording of your disclosure as an mp3/wav/ogg/m4a clip, up to<br/>
        /// 10 MB and 90 seconds. Send `multipart/form-data` with the file in<br/>
        /// `file`. The returned id is what `prompt.disclosure.audio_asset_id`<br/>
        /// names.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentDisclosureClipsResponse> CreateAgentDisclosureClipsAsync(

            global::FishAudio.CreateAgentDisclosureClipsRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Disclosure Clip<br/>
        /// Upload a recording of your disclosure as an mp3/wav/ogg/m4a clip, up to<br/>
        /// 10 MB and 90 seconds. Send `multipart/form-data` with the file in<br/>
        /// `file`. The returned id is what `prompt.disclosure.audio_asset_id`<br/>
        /// names.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentDisclosureClipsResponse>> CreateAgentDisclosureClipsAsResponseAsync(

            global::FishAudio.CreateAgentDisclosureClipsRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Disclosure Clip<br/>
        /// Upload a recording of your disclosure as an mp3/wav/ogg/m4a clip, up to<br/>
        /// 10 MB and 90 seconds. Send `multipart/form-data` with the file in<br/>
        /// `file`. The returned id is what `prompt.disclosure.audio_asset_id`<br/>
        /// names.
        /// </summary>
        /// <param name="file"></param>
        /// <param name="filename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentDisclosureClipsResponse> CreateAgentDisclosureClipsAsync(
            byte[] file,
            string filename,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Disclosure Clip<br/>
        /// Upload a recording of your disclosure as an mp3/wav/ogg/m4a clip, up to<br/>
        /// 10 MB and 90 seconds. Send `multipart/form-data` with the file in<br/>
        /// `file`. The returned id is what `prompt.disclosure.audio_asset_id`<br/>
        /// names.
        /// </summary>
        /// <param name="file">
        /// The stream to send as the multipart 'file' file part.
        /// </param>
        /// <param name="filename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentDisclosureClipsResponse> CreateAgentDisclosureClipsAsync(
            global::System.IO.Stream file,
            string filename,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Disclosure Clip<br/>
        /// Upload a recording of your disclosure as an mp3/wav/ogg/m4a clip, up to<br/>
        /// 10 MB and 90 seconds. Send `multipart/form-data` with the file in<br/>
        /// `file`. The returned id is what `prompt.disclosure.audio_asset_id`<br/>
        /// names.
        /// </summary>
        /// <param name="file">
        /// The stream to send as the multipart 'file' file part.
        /// </param>
        /// <param name="filename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentDisclosureClipsResponse>> CreateAgentDisclosureClipsAsResponseAsync(
            global::System.IO.Stream file,
            string filename,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create Disclosure Clip<br/>
        /// Upload a recording of your disclosure as an mp3/wav/ogg/m4a clip, up to<br/>
        /// 10 MB and 90 seconds. Send `multipart/form-data` with the file in<br/>
        /// `file`. The returned id is what `prompt.disclosure.audio_asset_id`<br/>
        /// names.
        /// </summary>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentDisclosureClipsResponse> CreateAgentDisclosureClipsAsync(
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Disclosure Clip<br/>
        /// Upload a recording of your disclosure as an mp3/wav/ogg/m4a clip, up to<br/>
        /// 10 MB and 90 seconds. Send `multipart/form-data` with the file in<br/>
        /// `file`. The returned id is what `prompt.disclosure.audio_asset_id`<br/>
        /// names.
        /// </summary>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentDisclosureClipsResponse> CreateAgentDisclosureClipsAsync(
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}