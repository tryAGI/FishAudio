
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetModelResponse4
    {
        /// <summary>
        /// A page must start at a zero-based item offset below this value. A page that starts at or past it comes back with no items. `null` when the list sets no such limit.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_offset")]
        public int? MaxOffset { get; set; }

        /// <summary>
        /// The most items you can reach by paging with this page size. The last allowed page can end past `max_offset`. `null` when the list sets no such limit.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accessible_upper_bound")]
        public int? AccessibleUpperBound { get; set; }

        /// <summary>
        /// `true` when the requested page starts at or past `max_offset`, or when the list found more items past the last page you can reach. A list that does not count every item may report this only on its last reachable page. To reach the rest, narrow the query with a filter or search where the list offers one.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("window_limited")]
        public bool? WindowLimited { get; set; }

        /// <summary>
        /// `true` when `total` is the exact number of items in this result. When `false`, `total` is only a paging hint: use `has_more` to decide whether to request another page, and do not show `total` as a count.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_is_exact")]
        public bool? TotalIsExact { get; set; }

        /// <summary>
        /// Number of items in this result when `total_is_exact` is `true` (a search may keep only its best matches). Otherwise only a paging hint that can be capped, a minimum or a placeholder; do not show it as a count.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Total { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.ModelEntity> Items { get; set; }

        /// <summary>
        /// Whether you can request the next page. `false` on the last page paging can reach, even when more items exist (see `window_limited`). `null` when the list does not report it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        public bool? HasMore { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelResponse4" /> class.
        /// </summary>
        /// <param name="total">
        /// Number of items in this result when `total_is_exact` is `true` (a search may keep only its best matches). Otherwise only a paging hint that can be capped, a minimum or a placeholder; do not show it as a count.
        /// </param>
        /// <param name="items"></param>
        /// <param name="maxOffset">
        /// A page must start at a zero-based item offset below this value. A page that starts at or past it comes back with no items. `null` when the list sets no such limit.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="accessibleUpperBound">
        /// The most items you can reach by paging with this page size. The last allowed page can end past `max_offset`. `null` when the list sets no such limit.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="windowLimited">
        /// `true` when the requested page starts at or past `max_offset`, or when the list found more items past the last page you can reach. A list that does not count every item may report this only on its last reachable page. To reach the rest, narrow the query with a filter or search where the list offers one.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="totalIsExact">
        /// `true` when `total` is the exact number of items in this result. When `false`, `total` is only a paging hint: use `has_more` to decide whether to request another page, and do not show `total` as a count.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="hasMore">
        /// Whether you can request the next page. `false` on the last page paging can reach, even when more items exist (see `window_limited`). `null` when the list does not report it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetModelResponse4(
            int total,
            global::System.Collections.Generic.IList<global::FishAudio.ModelEntity> items,
            int? maxOffset,
            int? accessibleUpperBound,
            bool? windowLimited,
            bool? totalIsExact,
            bool? hasMore)
        {
            this.MaxOffset = maxOffset;
            this.AccessibleUpperBound = accessibleUpperBound;
            this.WindowLimited = windowLimited;
            this.TotalIsExact = totalIsExact;
            this.Total = total;
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
            this.HasMore = hasMore;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetModelResponse4" /> class.
        /// </summary>
        public GetModelResponse4()
        {
        }

    }
}