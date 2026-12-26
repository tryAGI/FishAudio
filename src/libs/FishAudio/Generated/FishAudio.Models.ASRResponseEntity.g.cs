
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A transcript. A field that is not returned is absent from the JSON, never `null`; do not depend on the order of the keys. With `transcribe-1`, rely on `text`, `duration`, `segments`, `language` and `language_code`: speaker markers, `speaker_turns` and `request_id` are features of the Pro models (`transcribe-1-pro`, `transcribe-2-pro`).
    /// </summary>
    public sealed partial class ASRResponseEntity
    {
        /// <summary>
        /// The full transcript. With the Pro models it carries inline speaker markers such as `&lt;|speaker:0|&gt;` (none with `diarize=false`) and, unless `tag_audio_events=false`, bracketed emotion and vocal-event cues such as `[laughter]`. Text before the first marker belongs to the first turn, and unless you send `diarize=false`, a transcript without markers comes from one speaker (speaker 0). Do not depend on the exact spacing around markers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Length of the audio in seconds, including silence.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Duration { get; set; }

        /// <summary>
        /// Word-level timestamps. Empty (`[]`) when `ignore_timestamps` is `true` (the default), when no speech was found, or when timing is temporarily unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("segments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::FishAudio.ASRSegment> Segments { get; set; }

        /// <summary>
        /// Pro models only. The transcript as timed speaker turns, in order. Returned when `ignore_timestamps` is `false` and `diarize` is not `false`, and absent otherwise; `[]` when no speech was found. When you request timestamps, prefer it over parsing the markers in `text`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speaker_turns")]
        public global::System.Collections.Generic.IList<global::FishAudio.ASRSpeakerTurn>? SpeakerTurns { get; set; }

        /// <summary>
        /// The language as a two-letter ISO 639-1 code, such as `en`. Omitted when unknown. If the language cannot be determined and you sent a `language` hint, this reports your hint. With `transcribe-2-pro` it reports the language of a hint the model recognizes, such as `pt` for `pt-BR`, when the transcript agrees with it. A response reports one language, even for a recording that switches languages.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language_code")]
        public string? LanguageCode { get; set; }

        /// <summary>
        /// The language's English name, such as `English`, for display; use `language_code` in code. With `transcribe-2-pro`, the language of your `language` hint when the model recognizes it and the transcript agrees with it. Omitted when it cannot be determined.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public string? Language { get; set; }

        /// <summary>
        /// Pro models only. A unique ID for this request, also returned in the `x-request-id` response header and in Pro model error bodies. Include it when you contact support.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRResponseEntity" /> class.
        /// </summary>
        /// <param name="text">
        /// The full transcript. With the Pro models it carries inline speaker markers such as `&lt;|speaker:0|&gt;` (none with `diarize=false`) and, unless `tag_audio_events=false`, bracketed emotion and vocal-event cues such as `[laughter]`. Text before the first marker belongs to the first turn, and unless you send `diarize=false`, a transcript without markers comes from one speaker (speaker 0). Do not depend on the exact spacing around markers.
        /// </param>
        /// <param name="duration">
        /// Length of the audio in seconds, including silence.
        /// </param>
        /// <param name="segments">
        /// Word-level timestamps. Empty (`[]`) when `ignore_timestamps` is `true` (the default), when no speech was found, or when timing is temporarily unavailable.
        /// </param>
        /// <param name="speakerTurns">
        /// Pro models only. The transcript as timed speaker turns, in order. Returned when `ignore_timestamps` is `false` and `diarize` is not `false`, and absent otherwise; `[]` when no speech was found. When you request timestamps, prefer it over parsing the markers in `text`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="languageCode">
        /// The language as a two-letter ISO 639-1 code, such as `en`. Omitted when unknown. If the language cannot be determined and you sent a `language` hint, this reports your hint. With `transcribe-2-pro` it reports the language of a hint the model recognizes, such as `pt` for `pt-BR`, when the transcript agrees with it. A response reports one language, even for a recording that switches languages.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="language">
        /// The language's English name, such as `English`, for display; use `language_code` in code. With `transcribe-2-pro`, the language of your `language` hint when the model recognizes it and the transcript agrees with it. Omitted when it cannot be determined.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestId">
        /// Pro models only. A unique ID for this request, also returned in the `x-request-id` response header and in Pro model error bodies. Include it when you contact support.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ASRResponseEntity(
            string text,
            double duration,
            global::System.Collections.Generic.IList<global::FishAudio.ASRSegment> segments,
            global::System.Collections.Generic.IList<global::FishAudio.ASRSpeakerTurn>? speakerTurns,
            string? languageCode,
            string? language,
            string? requestId)
        {
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Duration = duration;
            this.Segments = segments ?? throw new global::System.ArgumentNullException(nameof(segments));
            this.SpeakerTurns = speakerTurns;
            this.LanguageCode = languageCode;
            this.Language = language;
            this.RequestId = requestId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRResponseEntity" /> class.
        /// </summary>
        public ASRResponseEntity()
        {
        }

    }
}