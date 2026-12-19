
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAsrRequest
    {
        /// <summary>
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. The Pro models accept WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video); `transcribe-1` accepts WAV, MP3, AAC, FLAC and Ogg. AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] Audio { get; set; }

        /// <summary>
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. The Pro models accept WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video); `transcribe-1` accepts WAV, MP3, AAC, FLAC and Ogg. AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audioname")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Audioname { get; set; }

        /// <summary>
        /// Optional language hint, such as `en`, `ja` or `es`. An empty multipart value counts as unset. With `transcribe-1-pro`, send a lowercase ISO 639-1 code: the language is detected automatically either way, and the hint does not force the transcript into it. `transcribe-2-pro` passes the hint to the model as guidance and takes ISO 639-1 and ISO 639-3 codes, English language names and locales such as `pt-BR`, in any letter case. A hint that model does not recognize, such as `auto`, is ignored without an error. Send the language that is actually spoken: a wrong hint can change the transcript.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public string? Language { get; set; }

        /// <summary>
        /// `true` (the default): no timestamps. `false`: return word-level `segments` and, with the Pro models, `speaker_turns`; timestamps add processing time. In multipart forms, any value other than `true` (case-insensitive), including `1` or an empty value, is read as `false`. In MessagePack, send a boolean.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ignore_timestamps")]
        public bool? IgnoreTimestamps { get; set; }

        /// <summary>
        /// Pro models only. `true` (the default): bracketed emotion and vocal-event cues such as `[laughter]` stay in `text` and in `speaker_turns`. `false`: the cues are removed. Timestamps, `duration` and billing do not change.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_audio_events")]
        public bool? TagAudioEvents { get; set; }

        /// <summary>
        /// Pro models only. `auto` (the default) or `true`: return `speaker_turns` when timestamps are requested, and speaker markers in `text`. `false`: omit `speaker_turns` and the speaker markers in `text`; the rest of the transcript does not change. In multipart forms, send `auto`, `true` or `false`, in any letter case; in MessagePack, a boolean or one of those lowercase strings.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("diarize")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, global::FishAudio.CreateAsrRequestDiarize?>))]
        public global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? Diarize { get; set; }

        /// <summary>
        /// Pro models only. The expected number of speakers. Cannot be combined with `min_speakers` or `max_speakers`, or sent with `diarize=false`. Speaker-count hints are best effort: they guide speaker identification on longer recordings and may have no effect on short ones. In multipart forms, digits only; in MessagePack, an integer, not a float or a string.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("num_speakers")]
        public int? NumSpeakers { get; set; }

        /// <summary>
        /// Pro models only. The lowest number of speakers to expect; must not exceed `max_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_speakers")]
        public int? MinSpeakers { get; set; }

        /// <summary>
        /// Pro models only. The highest number of speakers to expect; must not be less than `min_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_speakers")]
        public int? MaxSpeakers { get; set; }

        /// <summary>
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.<br/>
        /// Default Value: written
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateAsrRequestTextFormatJsonConverter))]
        public global::FishAudio.CreateAsrRequestTextFormat? TextFormat { get; set; }

        /// <summary>
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. `true` (the default): filler words, stutters, repetitions and false starts stay in the transcript. `false`: filler sounds, stutters, accidental repetitions and short false starts are left out; nothing is reworded, and meaningful words and short replies such as `Mm-hmm` stay. In multipart forms, `true` or `false` in any letter case; in MessagePack, a boolean.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verbatim")]
        public bool? Verbatim { get; set; }

        /// <summary>
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. Up to 128 words or short phrases that may be spoken, such as names, products and technical terms, for the transcript to spell as you list them. List only terms likely to occur. In multipart forms, repeat the field once per term; in MessagePack, send an array of strings (`nil` or an empty array means none). Each term, once leading and trailing whitespace is removed and each run of whitespace inside it is read as one space, is at most 50 characters and 8 words; it cannot be empty, contain an ASCII comma, any of `\ &lt; &gt; [ ] { }`, or control and invisible formatting characters (the zero-width non-joiner and joiner aside), or start with `style:`, `format:`, `verbatim:`, `tags:`, `language hint:` or `glossary:` in any letter case. A term listed twice is used once; two that differ only in letter case or character width are refused. All the terms together must fit in the model's limit of 1024 tokens. A term that breaks a rule returns 400 `invalid_parameter`, naming its position (such as `keyterms[3]`). Key terms do not change the price.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keyterms")]
        public global::System.Collections.Generic.IList<string>? Keyterms { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAsrRequest" /> class.
        /// </summary>
        /// <param name="audio">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. The Pro models accept WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video); `transcribe-1` accepts WAV, MP3, AAC, FLAC and Ogg. AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="audioname">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. The Pro models accept WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video); `transcribe-1` accepts WAV, MP3, AAC, FLAC and Ogg. AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="language">
        /// Optional language hint, such as `en`, `ja` or `es`. An empty multipart value counts as unset. With `transcribe-1-pro`, send a lowercase ISO 639-1 code: the language is detected automatically either way, and the hint does not force the transcript into it. `transcribe-2-pro` passes the hint to the model as guidance and takes ISO 639-1 and ISO 639-3 codes, English language names and locales such as `pt-BR`, in any letter case. A hint that model does not recognize, such as `auto`, is ignored without an error. Send the language that is actually spoken: a wrong hint can change the transcript.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ignoreTimestamps">
        /// `true` (the default): no timestamps. `false`: return word-level `segments` and, with the Pro models, `speaker_turns`; timestamps add processing time. In multipart forms, any value other than `true` (case-insensitive), including `1` or an empty value, is read as `false`. In MessagePack, send a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="tagAudioEvents">
        /// Pro models only. `true` (the default): bracketed emotion and vocal-event cues such as `[laughter]` stay in `text` and in `speaker_turns`. `false`: the cues are removed. Timestamps, `duration` and billing do not change.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="diarize">
        /// Pro models only. `auto` (the default) or `true`: return `speaker_turns` when timestamps are requested, and speaker markers in `text`. `false`: omit `speaker_turns` and the speaker markers in `text`; the rest of the transcript does not change. In multipart forms, send `auto`, `true` or `false`, in any letter case; in MessagePack, a boolean or one of those lowercase strings.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="numSpeakers">
        /// Pro models only. The expected number of speakers. Cannot be combined with `min_speakers` or `max_speakers`, or sent with `diarize=false`. Speaker-count hints are best effort: they guide speaker identification on longer recordings and may have no effect on short ones. In multipart forms, digits only; in MessagePack, an integer, not a float or a string.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="minSpeakers">
        /// Pro models only. The lowest number of speakers to expect; must not exceed `max_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxSpeakers">
        /// Pro models only. The highest number of speakers to expect; must not be less than `min_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="textFormat">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.<br/>
        /// Default Value: written
        /// </param>
        /// <param name="verbatim">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. `true` (the default): filler words, stutters, repetitions and false starts stay in the transcript. `false`: filler sounds, stutters, accidental repetitions and short false starts are left out; nothing is reworded, and meaningful words and short replies such as `Mm-hmm` stay. In multipart forms, `true` or `false` in any letter case; in MessagePack, a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="keyterms">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. Up to 128 words or short phrases that may be spoken, such as names, products and technical terms, for the transcript to spell as you list them. List only terms likely to occur. In multipart forms, repeat the field once per term; in MessagePack, send an array of strings (`nil` or an empty array means none). Each term, once leading and trailing whitespace is removed and each run of whitespace inside it is read as one space, is at most 50 characters and 8 words; it cannot be empty, contain an ASCII comma, any of `\ &lt; &gt; [ ] { }`, or control and invisible formatting characters (the zero-width non-joiner and joiner aside), or start with `style:`, `format:`, `verbatim:`, `tags:`, `language hint:` or `glossary:` in any letter case. A term listed twice is used once; two that differ only in letter case or character width are refused. All the terms together must fit in the model's limit of 1024 tokens. A term that breaks a rule returns 400 `invalid_parameter`, naming its position (such as `keyterms[3]`). Key terms do not change the price.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAsrRequest(
            byte[] audio,
            string audioname,
            string? language,
            bool? ignoreTimestamps,
            bool? tagAudioEvents,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize,
            int? numSpeakers,
            int? minSpeakers,
            int? maxSpeakers,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat,
            bool? verbatim,
            global::System.Collections.Generic.IList<string>? keyterms)
        {
            this.Audio = audio ?? throw new global::System.ArgumentNullException(nameof(audio));
            this.Audioname = audioname ?? throw new global::System.ArgumentNullException(nameof(audioname));
            this.Language = language;
            this.IgnoreTimestamps = ignoreTimestamps;
            this.TagAudioEvents = tagAudioEvents;
            this.Diarize = diarize;
            this.NumSpeakers = numSpeakers;
            this.MinSpeakers = minSpeakers;
            this.MaxSpeakers = maxSpeakers;
            this.TextFormat = textFormat;
            this.Verbatim = verbatim;
            this.Keyterms = keyterms;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAsrRequest" /> class.
        /// </summary>
        public CreateAsrRequest()
        {
        }

    }
}