#nullable enable

namespace FishAudio
{
    public partial interface IAuthClient
    {
        /// <summary>
        /// Mint a short-lived single-use ephemeral token (`ek-fish-...`).<br/>
        /// Call this endpoint from your trusted backend using a **scoped** API key<br/>
        /// with `tokens:mint` and the inference/session scopes you want to delegate<br/>
        /// (classic API keys cannot mint ephemeral tokens). Hand the returned<br/>
        /// `ek-fish-...` token to an untrusted client (browser, mobile, desktop) to<br/>
        /// open a direct connection to Fish Audio inference endpoints such as<br/>
        /// `wss://api.fish.audio/v1/asr/realtime`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAuthTokensResponse> CreateAuthTokensAsync(

            global::FishAudio.CreateEphemeralTokenRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mint a short-lived single-use ephemeral token (`ek-fish-...`).<br/>
        /// Call this endpoint from your trusted backend using a **scoped** API key<br/>
        /// with `tokens:mint` and the inference/session scopes you want to delegate<br/>
        /// (classic API keys cannot mint ephemeral tokens). Hand the returned<br/>
        /// `ek-fish-...` token to an untrusted client (browser, mobile, desktop) to<br/>
        /// open a direct connection to Fish Audio inference endpoints such as<br/>
        /// `wss://api.fish.audio/v1/asr/realtime`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAuthTokensResponse>> CreateAuthTokensAsResponseAsync(

            global::FishAudio.CreateEphemeralTokenRequest request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mint a short-lived single-use ephemeral token (`ek-fish-...`).<br/>
        /// Call this endpoint from your trusted backend using a **scoped** API key<br/>
        /// with `tokens:mint` and the inference/session scopes you want to delegate<br/>
        /// (classic API keys cannot mint ephemeral tokens). Hand the returned<br/>
        /// `ek-fish-...` token to an untrusted client (browser, mobile, desktop) to<br/>
        /// open a direct connection to Fish Audio inference endpoints such as<br/>
        /// `wss://api.fish.audio/v1/asr/realtime`.
        /// </summary>
        /// <param name="scopes">
        /// Requested ephemeral inference/session scopes. Must be a non-empty subset of both the parent API key's scopes and allowed ephemeral scopes (`tts:write`, `stt:write`, `voice_design:write`, `realtime:write`, `agents:session`).
        /// </param>
        /// <param name="singleUse">
        /// Whether the token is consumed atomically on its first connection. Phase 1 requires `true`.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="ttlSeconds">
        /// Time-to-live before the token must be redeemed, in seconds (30-900, default 900).<br/>
        /// Default Value: 900
        /// </param>
        /// <param name="maxSessionDurationSeconds">
        /// Maximum duration of a WebSocket session established with this token, in seconds (60-14400, default 3600).<br/>
        /// Default Value: 3600
        /// </param>
        /// <param name="allowedOrigins">
        /// Optional list of allowed browser `Origin` values (e.g. `https://app.example.com`). When set, redemption requires a matching `Origin`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="endUserId">
        /// Optional customer-supplied end-user identifier for audit and attribution.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAuthTokensResponse> CreateAuthTokensAsync(
            global::System.Collections.Generic.IList<string> scopes,
            bool? singleUse = default,
            int? ttlSeconds = default,
            int? maxSessionDurationSeconds = default,
            global::System.Collections.Generic.IList<string>? allowedOrigins = default,
            string? endUserId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}