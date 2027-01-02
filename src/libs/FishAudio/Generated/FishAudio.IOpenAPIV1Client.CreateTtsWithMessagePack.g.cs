#nullable enable

namespace FishAudio
{
    public partial interface IOpenAPIV1Client
    {
        /// <summary>
        /// Text to Speech
        /// </summary>
        /// <param name="model">
        /// Default Value: s3-pro
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/tts \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --header 'model: s3-pro' \<br/>
        ///   --data '{<br/>
        ///     "text": "Hello! Welcome to Fish Audio.",<br/>
        ///     "reference_id": "model-id",<br/>
        ///     "temperature": 0.7,<br/>
        ///     "top_p": 0.7,<br/>
        ///     "prosody": {<br/>
        ///       "speed": 1,<br/>
        ///       "volume": 0,<br/>
        ///       "normalize_loudness": true<br/>
        ///     },<br/>
        ///     "chunk_length": 300,<br/>
        ///     "normalize": true,<br/>
        ///     "format": "mp3",<br/>
        ///     "sample_rate": 44100,<br/>
        ///     "mp3_bitrate": 128,<br/>
        ///     "latency": "normal",<br/>
        ///     "max_new_tokens": 1024,<br/>
        ///     "repetition_penalty": 1.2,<br/>
        ///     "min_chunk_length": 50,<br/>
        ///     "condition_on_previous_chunks": true,<br/>
        ///     "early_stop_threshold": 1<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<byte[]> CreateTtsWithMessagePackAsync(

            global::FishAudio.TTSRequest request,
            global::FishAudio.CreateTtsModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech
        /// </summary>
        /// <param name="model">
        /// Default Value: s3-pro
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/tts \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --header 'model: s3-pro' \<br/>
        ///   --data '{<br/>
        ///     "text": "Hello! Welcome to Fish Audio.",<br/>
        ///     "reference_id": "model-id",<br/>
        ///     "temperature": 0.7,<br/>
        ///     "top_p": 0.7,<br/>
        ///     "prosody": {<br/>
        ///       "speed": 1,<br/>
        ///       "volume": 0,<br/>
        ///       "normalize_loudness": true<br/>
        ///     },<br/>
        ///     "chunk_length": 300,<br/>
        ///     "normalize": true,<br/>
        ///     "format": "mp3",<br/>
        ///     "sample_rate": 44100,<br/>
        ///     "mp3_bitrate": 128,<br/>
        ///     "latency": "normal",<br/>
        ///     "max_new_tokens": 1024,<br/>
        ///     "repetition_penalty": 1.2,<br/>
        ///     "min_chunk_length": 50,<br/>
        ///     "condition_on_previous_chunks": true,<br/>
        ///     "early_stop_threshold": 1<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> CreateTtsWithMessagePackAsStreamAsync(

            global::FishAudio.TTSRequest request,
            global::FishAudio.CreateTtsModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech
        /// </summary>
        /// <param name="model">
        /// Default Value: s3-pro
        /// </param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/tts \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --header 'model: s3-pro' \<br/>
        ///   --data '{<br/>
        ///     "text": "Hello! Welcome to Fish Audio.",<br/>
        ///     "reference_id": "model-id",<br/>
        ///     "temperature": 0.7,<br/>
        ///     "top_p": 0.7,<br/>
        ///     "prosody": {<br/>
        ///       "speed": 1,<br/>
        ///       "volume": 0,<br/>
        ///       "normalize_loudness": true<br/>
        ///     },<br/>
        ///     "chunk_length": 300,<br/>
        ///     "normalize": true,<br/>
        ///     "format": "mp3",<br/>
        ///     "sample_rate": 44100,<br/>
        ///     "mp3_bitrate": 128,<br/>
        ///     "latency": "normal",<br/>
        ///     "max_new_tokens": 1024,<br/>
        ///     "repetition_penalty": 1.2,<br/>
        ///     "min_chunk_length": 50,<br/>
        ///     "condition_on_previous_chunks": true,<br/>
        ///     "early_stop_threshold": 1<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::System.IO.Stream>> CreateTtsWithMessagePackAsStreamAsResponseAsync(

            global::FishAudio.TTSRequest request,
            global::FishAudio.CreateTtsModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech
        /// </summary>
        /// <param name="model">
        /// Default Value: s3-pro
        /// </param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> CreateTtsWithMessagePackWriteToAsync(

            global::FishAudio.TTSRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::FishAudio.CreateTtsModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech
        /// </summary>
        /// <param name="model">
        /// Default Value: s3-pro
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/tts \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --header 'model: s3-pro' \<br/>
        ///   --data '{<br/>
        ///     "text": "Hello! Welcome to Fish Audio.",<br/>
        ///     "reference_id": "model-id",<br/>
        ///     "temperature": 0.7,<br/>
        ///     "top_p": 0.7,<br/>
        ///     "prosody": {<br/>
        ///       "speed": 1,<br/>
        ///       "volume": 0,<br/>
        ///       "normalize_loudness": true<br/>
        ///     },<br/>
        ///     "chunk_length": 300,<br/>
        ///     "normalize": true,<br/>
        ///     "format": "mp3",<br/>
        ///     "sample_rate": 44100,<br/>
        ///     "mp3_bitrate": 128,<br/>
        ///     "latency": "normal",<br/>
        ///     "max_new_tokens": 1024,<br/>
        ///     "repetition_penalty": 1.2,<br/>
        ///     "min_chunk_length": 50,<br/>
        ///     "condition_on_previous_chunks": true,<br/>
        ///     "early_stop_threshold": 1<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<byte[]>> CreateTtsWithMessagePackAsResponseAsync(

            global::FishAudio.TTSRequest request,
            global::FishAudio.CreateTtsModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Text to Speech
        /// </summary>
        /// <param name="model">
        /// Default Value: s3-pro
        /// </param>
        /// <param name="text">
        /// Text to convert to speech.
        /// </param>
        /// <param name="temperature">
        /// Controls expressiveness. Higher is more varied, lower is more consistent.<br/>
        /// Default Value: 0.7F
        /// </param>
        /// <param name="topP">
        /// Controls diversity via nucleus sampling.<br/>
        /// Default Value: 0.7F
        /// </param>
        /// <param name="references">
        /// Inline voice references for zero-shot cloning. Requires MessagePack (not JSON). For single speaker, provide an array of ReferenceAudio objects. For multiple speakers, provide an array of arrays where each inner array contains references for one speaker. **Multi-speaker is available with `s3-pro`, `s3-pro-free`, the S2 family (`s2-pro`, `s2.1-pro`), and `drama-3`, not `s1`.** The speaker index corresponds to the index in reference_id array. Example for multi-speaker: [[{audio, text}], [{audio, text}, {audio, text}]] for 2 speakers where speaker 1 has 2 reference samples.
        /// </param>
        /// <param name="referenceId">
        /// Voice model ID(s) from Fish Audio library or your custom models. For single-speaker synthesis, provide a string. For multi-speaker synthesis (dialogue), provide an array of model IDs. **Multi-speaker is available with `s3-pro`, `s3-pro-free`, the S2 family (`s2-pro`, `s2.1-pro`), and `drama-3`, not `s1`.** When using multiple speakers, use speaker tags in your text like `&lt;|speaker:0|&gt;` and `&lt;|speaker:1|&gt;` to indicate speaker changes. Example: `&lt;|speaker:0|&gt;Hello!&lt;|speaker:1|&gt;Hi there!&lt;|speaker:0|&gt;How are you?` with `reference_id: ["speaker-a-id", "speaker-b-id"]`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="prosody">
        /// Speed and volume adjustments for the output.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="chunkLength">
        /// Text segment size for processing.<br/>
        /// Default Value: 300
        /// </param>
        /// <param name="normalize">
        /// Rewrites numbers, dates, units and symbols as spoken words before synthesis, improving stability. Uses `language` when it is set and otherwise detects the language of each text chunk.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="language">
        /// BCP-47 language tag of the text, for example `en`, `es-MX` or `zh-CN`. Case-insensitive, and `_` is read as `-`. Used only by text normalization (how numbers, dates, units and symbols are spelled out before synthesis) and by word-timestamp alignment. It is not passed to the speech model and does not change the voice, accent or audio quality; a wrong tag only changes how those tokens are spelled out. Omit it, or send `auto` or an empty string, to detect the language per chunk. A tag without dedicated normalization rules skips normalization instead of failing. Without a region, Spanish follows Spain conventions; send `es-MX` for Mexican readings. When `normalize` is false it only affects word timestamps. For text that mixes languages, leave it unset.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="format">
        /// Output audio format.<br/>
        /// Default Value: mp3
        /// </param>
        /// <param name="sampleRate">
        /// Audio sample rate in Hz. When null, uses the format's default (44100 Hz for most formats, 48000 Hz for opus).<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="mp3Bitrate">
        /// MP3 bitrate in kbps. Only applies when format is mp3.<br/>
        /// Default Value: 128
        /// </param>
        /// <param name="opusBitrate">
        /// Opus bitrate in bps. -1000 for automatic. Only applies when format is opus.<br/>
        /// Default Value: -1000
        /// </param>
        /// <param name="latency">
        /// Latency-quality trade-off. normal: best quality, balanced: reduced latency, low: lowest latency.<br/>
        /// Default Value: balanced
        /// </param>
        /// <param name="maxNewTokens">
        /// Maximum audio tokens to generate per text chunk.<br/>
        /// Default Value: 1024
        /// </param>
        /// <param name="repetitionPenalty">
        /// Penalty for repeating audio patterns. Values above 1.0 reduce repetition.<br/>
        /// Default Value: 1.2F
        /// </param>
        /// <param name="minChunkLength">
        /// Minimum characters before splitting into a new chunk.<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="conditionOnPreviousChunks">
        /// Use previous audio as context for voice consistency.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="earlyStopThreshold">
        /// Early stopping threshold for batch processing.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="features">
        /// Optional request-scoped TTS feature flags forwarded verbatim to the inference backend. Use ["quality-guard"] to enable the quality guard for this synthesis request. Feature availability is determined by the inference backend.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="pronunciationDictionary">
        /// Optional list of up to 3 pronunciation dictionaries to apply during synthesis. Provide either references to platform-managed dictionaries OR inline literal dictionaries (the two forms are mutually exclusive in a single request). The server resolves and merges the dictionaries, then forwards the full merged dictionary to the inference engine, which performs the substitution. Each entry sets `type` to `phoneme` (default: the value is spoken as a phonetic form) or `alias` (plain text replacement). Usage is billed on the text actually synthesized, with alias replacements counted: an alias that expands a key is billed for the longer text, one that shortens it is billed for the shorter text; phoneme rules never change billing. Matching is plain substring matching, leftmost-longest, and case-insensitive unless an entry sets `case_sensitive`. Missing or unresolvable references are silently dropped — the request still succeeds. Use `application/json` or `application/msgpack` content-type; nested arrays are not representable in `multipart/form-data`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> CreateTtsWithMessagePackAsync(
            string text,
            global::FishAudio.CreateTtsModel? model = default,
            double? temperature = default,
            double? topP = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>, global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::FishAudio.ReferenceAudio>>>? references = default,
            global::FishAudio.AnyOf<string, global::System.Collections.Generic.IList<string>>? referenceId = default,
            global::FishAudio.ProsodyControl? prosody = default,
            int? chunkLength = default,
            bool? normalize = default,
            string? language = default,
            global::FishAudio.TTSRequestFormat? format = default,
            int? sampleRate = default,
            int? mp3Bitrate = default,
            int? opusBitrate = default,
            global::FishAudio.TTSRequestLatency? latency = default,
            int? maxNewTokens = default,
            double? repetitionPenalty = default,
            int? minChunkLength = default,
            bool? conditionOnPreviousChunks = default,
            double? earlyStopThreshold = default,
            global::System.Collections.Generic.IList<string>? features = default,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryRef>, global::System.Collections.Generic.IList<global::FishAudio.PronunciationDictionaryInline>>? pronunciationDictionary = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}