
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One page of a team's audit events in ascending ``published_at`` order.
    /// </summary>
    public sealed partial class GetAuditLogsResponse
    {
        /// <summary>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("schema_version")]
        public string? SchemaVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("events")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.AuditLogV1Event> Events { get; set; }

        /// <summary>
        /// More events are ready now: call again with `next_cursor`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// Always set. Store it and pass it as `cursor` on the next call, even when this page is empty.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAuditLogsResponse" /> class.
        /// </summary>
        /// <param name="events"></param>
        /// <param name="hasMore">
        /// More events are ready now: call again with `next_cursor`.
        /// </param>
        /// <param name="nextCursor">
        /// Always set. Store it and pass it as `cursor` on the next call, even when this page is empty.
        /// </param>
        /// <param name="schemaVersion">
        /// Default Value: 1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAuditLogsResponse(
            global::System.Collections.Generic.IList<global::FishAudio.AuditLogV1Event> events,
            bool hasMore,
            string nextCursor,
            string? schemaVersion)
        {
            this.SchemaVersion = schemaVersion;
            this.Events = events ?? throw new global::System.ArgumentNullException(nameof(events));
            this.HasMore = hasMore;
            this.NextCursor = nextCursor ?? throw new global::System.ArgumentNullException(nameof(nextCursor));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAuditLogsResponse" /> class.
        /// </summary>
        public GetAuditLogsResponse()
        {
        }

    }
}