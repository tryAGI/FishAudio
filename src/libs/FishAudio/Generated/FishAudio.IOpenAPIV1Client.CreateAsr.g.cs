#nullable enable

namespace FishAudio
{
    public partial interface IOpenAPIV1Client
    {
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: recommended. Recordings up to 60 minutes, with<br/>
        ///   speaker markers, speaker turns and emotion and vocal-event cues. Adds<br/>
        ///   `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: deprecated, retiring on December 31, 2026. General<br/>
        ///   transcription of short recordings, up to 50 MiB per request.<br/>
        /// If the header is missing or its value is not an exact match (for example<br/>
        /// `Transcribe-1-Pro` or `transcribe-2`), the request is served and billed as<br/>
        /// `transcribe-1`, without an error; `text_format`, `verbatim` and<br/>
        /// `keyterms` are then ignored. With `transcribe-1`, send only `audio`,<br/>
        /// `language` and `ignore_timestamps`: the other fields are for the Pro<br/>
        /// models.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(

            global::FishAudio.CreateAsrRequest request,
            global::FishAudio.CreateAsrModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: recommended. Recordings up to 60 minutes, with<br/>
        ///   speaker markers, speaker turns and emotion and vocal-event cues. Adds<br/>
        ///   `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: deprecated, retiring on December 31, 2026. General<br/>
        ///   transcription of short recordings, up to 50 MiB per request.<br/>
        /// If the header is missing or its value is not an exact match (for example<br/>
        /// `Transcribe-1-Pro` or `transcribe-2`), the request is served and billed as<br/>
        /// `transcribe-1`, without an error; `text_format`, `verbatim` and<br/>
        /// `keyterms` are then ignored. With `transcribe-1`, send only `audio`,<br/>
        /// `language` and `ignore_timestamps`: the other fields are for the Pro<br/>
        /// models.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-1
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.ASRResponseEntity>> CreateAsrAsResponseAsync(

            global::FishAudio.CreateAsrRequest request,
            global::FishAudio.CreateAsrModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: recommended. Recordings up to 60 minutes, with<br/>
        ///   speaker markers, speaker turns and emotion and vocal-event cues. Adds<br/>
        ///   `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: deprecated, retiring on December 31, 2026. General<br/>
        ///   transcription of short recordings, up to 50 MiB per request.<br/>
        /// If the header is missing or its value is not an exact match (for example<br/>
        /// `Transcribe-1-Pro` or `transcribe-2`), the request is served and billed as<br/>
        /// `transcribe-1`, without an error; `text_format`, `verbatim` and<br/>
        /// `keyterms` are then ignored. With `transcribe-1`, send only `audio`,<br/>
        /// `language` and `ignore_timestamps`: the other fields are for the Pro<br/>
        /// models.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-1
        /// </param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(
            byte[] audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: recommended. Recordings up to 60 minutes, with<br/>
        ///   speaker markers, speaker turns and emotion and vocal-event cues. Adds<br/>
        ///   `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: deprecated, retiring on December 31, 2026. General<br/>
        ///   transcription of short recordings, up to 50 MiB per request.<br/>
        /// If the header is missing or its value is not an exact match (for example<br/>
        /// `Transcribe-1-Pro` or `transcribe-2`), the request is served and billed as<br/>
        /// `transcribe-1`, without an error; `text_format`, `verbatim` and<br/>
        /// `keyterms` are then ignored. With `transcribe-1`, send only `audio`,<br/>
        /// `language` and `ignore_timestamps`: the other fields are for the Pro<br/>
        /// models.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-1
        /// </param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(
            global::System.IO.Stream audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: recommended. Recordings up to 60 minutes, with<br/>
        ///   speaker markers, speaker turns and emotion and vocal-event cues. Adds<br/>
        ///   `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: deprecated, retiring on December 31, 2026. General<br/>
        ///   transcription of short recordings, up to 50 MiB per request.<br/>
        /// If the header is missing or its value is not an exact match (for example<br/>
        /// `Transcribe-1-Pro` or `transcribe-2`), the request is served and billed as<br/>
        /// `transcribe-1`, without an error; `text_format`, `verbatim` and<br/>
        /// `keyterms` are then ignored. With `transcribe-1`, send only `audio`,<br/>
        /// `language` and `ignore_timestamps`: the other fields are for the Pro<br/>
        /// models.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-1
        /// </param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.ASRResponseEntity>> CreateAsrAsResponseAsync(
            global::System.IO.Stream audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: recommended. Recordings up to 60 minutes, with<br/>
        ///   speaker markers, speaker turns and emotion and vocal-event cues. Adds<br/>
        ///   `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: deprecated, retiring on December 31, 2026. General<br/>
        ///   transcription of short recordings, up to 50 MiB per request.<br/>
        /// If the header is missing or its value is not an exact match (for example<br/>
        /// `Transcribe-1-Pro` or `transcribe-2`), the request is served and billed as<br/>
        /// `transcribe-1`, without an error; `text_format`, `verbatim` and<br/>
        /// `keyterms` are then ignored. With `transcribe-1`, send only `audio`,<br/>
        /// `language` and `ignore_timestamps`: the other fields are for the Pro<br/>
        /// models.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-1
        /// </param>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: recommended. Recordings up to 60 minutes, with<br/>
        ///   speaker markers, speaker turns and emotion and vocal-event cues. Adds<br/>
        ///   `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: deprecated, retiring on December 31, 2026. General<br/>
        ///   transcription of short recordings, up to 50 MiB per request.<br/>
        /// If the header is missing or its value is not an exact match (for example<br/>
        /// `Transcribe-1-Pro` or `transcribe-2`), the request is served and billed as<br/>
        /// `transcribe-1`, without an error; `text_format`, `verbatim` and<br/>
        /// `keyterms` are then ignored. With `transcribe-1`, send only `audio`,<br/>
        /// `language` and `ignore_timestamps`: the other fields are for the Pro<br/>
        /// models.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-1
        /// </param>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}