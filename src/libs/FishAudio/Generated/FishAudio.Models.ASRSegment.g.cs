
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One timed unit of the transcript, usually a word (a character or a few in languages written without spaces). It has no punctuation, speaker markers or cues, and can be normalized (`35` for `3.5`), so it does not always match `text` character for character. `start` can equal `end`. Segments carry no speaker.
    /// </summary>
    public sealed partial class ASRSegment
    {
        /// <summary>
        /// The text of the unit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Start time, in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Start { get; set; }

        /// <summary>
        /// End time, in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double End { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRSegment" /> class.
        /// </summary>
        /// <param name="text">
        /// The text of the unit.
        /// </param>
        /// <param name="start">
        /// Start time, in seconds.
        /// </param>
        /// <param name="end">
        /// End time, in seconds.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ASRSegment(
            string text,
            double start,
            double end)
        {
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRSegment" /> class.
        /// </summary>
        public ASRSegment()
        {
        }

    }
}