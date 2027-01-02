
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Some weekdays, from `start` up to `end` on the local clock.
    /// </summary>
    public sealed partial class CallingWindow
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("days")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.CallingWindowDay> Days { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Start { get; set; }

        /// <summary>
        /// Later than `start` on the same day. 24:00 is midnight.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string End { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CallingWindow" /> class.
        /// </summary>
        /// <param name="days"></param>
        /// <param name="start"></param>
        /// <param name="end">
        /// Later than `start` on the same day. 24:00 is midnight.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CallingWindow(
            global::System.Collections.Generic.IList<global::FishAudio.CallingWindowDay> days,
            string start,
            string end)
        {
            this.Days = days ?? throw new global::System.ArgumentNullException(nameof(days));
            this.Start = start ?? throw new global::System.ArgumentNullException(nameof(start));
            this.End = end ?? throw new global::System.ArgumentNullException(nameof(end));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CallingWindow" /> class.
        /// </summary>
        public CallingWindow()
        {
        }

    }
}