#nullable enable

namespace FishAudio
{
    public partial interface IAuditLogsClient
    {
        /// <summary>
        /// List audit events<br/>
        /// A team's security audit events (sign-ins, API keys, voice models, team<br/>
        /// members, self-host deployments) in the order they entered the log, for<br/>
        /// a SIEM to poll. Requires an API key created with the `audit_log:read`<br/>
        /// scope by an owner or admin of a team with audit logs enabled.<br/>
        /// Store `next_cursor` and pass it as `cursor` on the next call; it is set<br/>
        /// even when a page is empty. Call again at once while `has_more` is true.<br/>
        /// Events appear about 5 minutes after they happen, and the same event can<br/>
        /// be returned more than once: deduplicate on `id`.
        /// </summary>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="since">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="category">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="action">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcome">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="teamId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="product">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetAuditLogsResponse> GetAuditLogsAsync(
            string? cursor = default,
            string? since = default,
            int? limit = default,
            string? category = default,
            string? action = default,
            global::FishAudio.GetAuditLogsOutcome? outcome = default,
            string? teamId = default,
            string? product = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List audit events<br/>
        /// A team's security audit events (sign-ins, API keys, voice models, team<br/>
        /// members, self-host deployments) in the order they entered the log, for<br/>
        /// a SIEM to poll. Requires an API key created with the `audit_log:read`<br/>
        /// scope by an owner or admin of a team with audit logs enabled.<br/>
        /// Store `next_cursor` and pass it as `cursor` on the next call; it is set<br/>
        /// even when a page is empty. Call again at once while `has_more` is true.<br/>
        /// Events appear about 5 minutes after they happen, and the same event can<br/>
        /// be returned more than once: deduplicate on `id`.
        /// </summary>
        /// <param name="cursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="since">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="category">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="action">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="outcome">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="teamId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="product">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetAuditLogsResponse>> GetAuditLogsAsResponseAsync(
            string? cursor = default,
            string? since = default,
            int? limit = default,
            string? category = default,
            string? action = default,
            global::FishAudio.GetAuditLogsOutcome? outcome = default,
            string? teamId = default,
            string? product = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}