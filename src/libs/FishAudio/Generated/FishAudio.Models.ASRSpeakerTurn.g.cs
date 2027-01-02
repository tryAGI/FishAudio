
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// One speaker turn: who said which part of `text`, and when. Turns are listed in the order they occur; consecutive turns can have the same speaker, and turns are not guaranteed to be contiguous or non-overlapping.
    /// </summary>
    public sealed partial class ASRSpeakerTurn
    {
        /// <summary>
        /// The speaker label, `speaker:N`, where `N` matches the `&lt;|speaker:N|&gt;` marker in `text`. Labels identify speakers within one response only: they are not names, and the same label in two responses is not the same person.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaker")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Speaker { get; set; }

        /// <summary>
        /// The turn's speech, without speaker markers. Keeps emotion and vocal-event cues unless `tag_audio_events` is `false`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Start of the turn, in seconds, from the word timestamps. When word timing is unavailable (`segments` is empty) turn times are approximate and can cover the whole recording.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Start { get; set; }

        /// <summary>
        /// End of the turn, in seconds.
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
        /// Initializes a new instance of the <see cref="ASRSpeakerTurn" /> class.
        /// </summary>
        /// <param name="speaker">
        /// The speaker label, `speaker:N`, where `N` matches the `&lt;|speaker:N|&gt;` marker in `text`. Labels identify speakers within one response only: they are not names, and the same label in two responses is not the same person.
        /// </param>
        /// <param name="text">
        /// The turn's speech, without speaker markers. Keeps emotion and vocal-event cues unless `tag_audio_events` is `false`.
        /// </param>
        /// <param name="start">
        /// Start of the turn, in seconds, from the word timestamps. When word timing is unavailable (`segments` is empty) turn times are approximate and can cover the whole recording.
        /// </param>
        /// <param name="end">
        /// End of the turn, in seconds.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ASRSpeakerTurn(
            string speaker,
            string text,
            double start,
            double end)
        {
            this.Speaker = speaker ?? throw new global::System.ArgumentNullException(nameof(speaker));
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRSpeakerTurn" /> class.
        /// </summary>
        public ASRSpeakerTurn()
        {
        }

    }
}