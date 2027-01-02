#nullable enable

namespace FishAudio
{
    public partial interface IDoNotCallClient
    {
        /// <summary>
        /// Add Do-Not-Call Numbers<br/>
        /// Put up to 10,000 numbers on the list. Outbound calls from the workspace<br/>
        /// to a listed number are refused with the reason `do_not_call`. Numbers<br/>
        /// already on the list are left as they are, a number sent twice counts<br/>
        /// once, and values that are not numbers in E.164 come back in `invalid`<br/>
        /// while the rest are added.
        /// </summary>
        /// <param name="workspaceId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentDoNotCallResponse> CreateAgentDoNotCallAsync(

            global::FishAudio.DoNotCallNumbersPayload request,
            string? workspaceId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Do-Not-Call Numbers<br/>
        /// Put up to 10,000 numbers on the list. Outbound calls from the workspace<br/>
        /// to a listed number are refused with the reason `do_not_call`. Numbers<br/>
        /// already on the list are left as they are, a number sent twice counts<br/>
        /// once, and values that are not numbers in E.164 come back in `invalid`<br/>
        /// while the rest are added.
        /// </summary>
        /// <param name="workspaceId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.CreateAgentDoNotCallResponse>> CreateAgentDoNotCallAsResponseAsync(

            global::FishAudio.DoNotCallNumbersPayload request,
            string? workspaceId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add Do-Not-Call Numbers<br/>
        /// Put up to 10,000 numbers on the list. Outbound calls from the workspace<br/>
        /// to a listed number are refused with the reason `do_not_call`. Numbers<br/>
        /// already on the list are left as they are, a number sent twice counts<br/>
        /// once, and values that are not numbers in E.164 come back in `invalid`<br/>
        /// while the rest are added.
        /// </summary>
        /// <param name="workspaceId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="phoneNumbers">
        /// Numbers in E.164, e.g. +14155550123. Spaces, dashes, dots and parentheses are ignored.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.CreateAgentDoNotCallResponse> CreateAgentDoNotCallAsync(
            global::System.Collections.Generic.IList<string> phoneNumbers,
            string? workspaceId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}