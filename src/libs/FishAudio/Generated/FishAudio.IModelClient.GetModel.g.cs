#nullable enable

namespace FishAudio
{
    public partial interface IModelClient
    {
        /// <summary>
        /// List Models
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 10
        /// </param>
        /// <param name="pageNumber">
        /// Default Value: 1
        /// </param>
        /// <param name="title">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="tag">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="self">
        /// Default Value: false
        /// </param>
        /// <param name="authorId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="language">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="titleLanguage">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="visibility">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="licensed">
        /// Default Value: false
        /// </param>
        /// <param name="source">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sortBy">
        /// Default Value: score
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.GetModelResponse4> GetModelAsync(
            int? pageSize = default,
            int? pageNumber = default,
            string? title = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? tag = default,
            bool? self = default,
            string? authorId = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? language = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? titleLanguage = default,
            global::FishAudio.GetModelVisibility? visibility = default,
            bool? licensed = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>? source = default,
            global::FishAudio.GetModelSortBy? sortBy = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Models
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 10
        /// </param>
        /// <param name="pageNumber">
        /// Default Value: 1
        /// </param>
        /// <param name="title">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="tag">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="self">
        /// Default Value: false
        /// </param>
        /// <param name="authorId">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="language">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="titleLanguage">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="visibility">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="licensed">
        /// Default Value: false
        /// </param>
        /// <param name="source">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sortBy">
        /// Default Value: score
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.GetModelResponse4>> GetModelAsResponseAsync(
            int? pageSize = default,
            int? pageNumber = default,
            string? title = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? tag = default,
            bool? self = default,
            string? authorId = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? language = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? titleLanguage = default,
            global::FishAudio.GetModelVisibility? visibility = default,
            bool? licensed = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>? source = default,
            global::FishAudio.GetModelSortBy? sortBy = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}