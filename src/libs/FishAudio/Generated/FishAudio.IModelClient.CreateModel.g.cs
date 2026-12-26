#nullable enable

namespace FishAudio
{
    public partial interface IModelClient
    {
        /// <summary>
        /// Create Model for Users via API<br/>
        /// Send multipart/form-data with one binary voices part per clip. Let the<br/>
        /// HTTP client set the multipart boundary. A 415 means the request was<br/>
        /// rejected before creation. Correct the encoding before resubmitting.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateModelResponse> CreateModelAsync(

            global::FishAudio.CreateModelRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Model for Users via API<br/>
        /// Send multipart/form-data with one binary voices part per clip. Let the<br/>
        /// HTTP client set the multipart boundary. A 415 means the request was<br/>
        /// rejected before creation. Correct the encoding before resubmitting.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateModelResponse>> CreateModelAsResponseAsync(

            global::FishAudio.CreateModelRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Model for Users via API<br/>
        /// Send multipart/form-data with one binary voices part per clip. Let the<br/>
        /// HTTP client set the multipart boundary. A 415 means the request was<br/>
        /// rejected before creation. Correct the encoding before resubmitting.
        /// </summary>
        /// <param name="visibility">
        /// Model visibility. Public requests are downgraded to private; use the web publish flow to publish publicly. Unlist allows anyone with the link to access, while private is visible only to the creator.<br/>
        /// Default Value: private
        /// </param>
        /// <param name="type">
        /// Model type, tts is for text to speech
        /// </param>
        /// <param name="title">
        /// Model title or name
        /// </param>
        /// <param name="description">
        /// Model description<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="coverImage">
        /// Model cover image, this is required if the model is public<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="coverImagename">
        /// Model cover image, this is required if the model is public<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="trainMode">
        /// Model train mode, for TTS model, fast means model instantly available after creation
        /// </param>
        /// <param name="voices">
        /// Upload voices files that will be used to tune the model
        /// </param>
        /// <param name="texts">
        /// Texts corresponding to the voices, if unspecified, ASR will be performed on the voices<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voiceDesignSignatures">
        /// Signatures from /v1/voice-design candidates, one per voice in the same order. When every uploaded voice verifies, the model is stamped source=voice_design; an invalid signature rejects the request.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="tags">
        /// Model tags
        /// </param>
        /// <param name="enhanceAudioQuality">
        /// Enhance audio quality<br/>
        /// Default Value: true
        /// </param>
        /// <param name="generateSample">
        /// Verified Voice Design uploads reuse the first preview unless false. Other uploads generate a new sample only when true.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateModelResponse> CreateModelAsync(
            string title,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]> voices,
            global::FishAudio.CreateModelRequestVisibility? visibility = default,
            string type = "tts",
            string? description = default,
            byte[]? coverImage = default,
            string? coverImagename = default,
            string trainMode = "fast",
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? texts = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? voiceDesignSignatures = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? tags = default,
            bool? enhanceAudioQuality = default,
            bool? generateSample = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}