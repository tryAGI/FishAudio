
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateModelRequest
    {
        /// <summary>
        /// Model visibility. Public requests are downgraded to private; use the web publish flow to publish publicly. Unlist allows anyone with the link to access, while private is visible only to the creator.<br/>
        /// Default Value: private
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CreateModelRequestVisibilityJsonConverter))]
        public global::FishAudio.CreateModelRequestVisibility? Visibility { get; set; }

        /// <summary>
        /// Model type, tts is for text to speech
        /// </summary>
        /// <default>"tts"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "tts";

        /// <summary>
        /// Model title or name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        /// Model description<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Model cover image, this is required if the model is public<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cover_image")]
        public byte[]? CoverImage { get; set; }

        /// <summary>
        /// Model cover image, this is required if the model is public<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cover_imagename")]
        public string? CoverImagename { get; set; }

        /// <summary>
        /// Model train mode, for TTS model, fast means model instantly available after creation
        /// </summary>
        /// <default>"fast"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("train_mode")]
        public string TrainMode { get; set; } = "fast";

        /// <summary>
        /// Upload voices files that will be used to tune the model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voices")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]> Voices { get; set; }

        /// <summary>
        /// Texts corresponding to the voices, if unspecified, ASR will be performed on the voices<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("texts")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>))]
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? Texts { get; set; }

        /// <summary>
        /// Signatures from /v1/voice-design candidates, one per voice in the same order. When every uploaded voice verifies, the model is stamped source=voice_design; an invalid signature rejects the request.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_design_signatures")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>))]
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? VoiceDesignSignatures { get; set; }

        /// <summary>
        /// Model tags
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>))]
        public global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? Tags { get; set; }

        /// <summary>
        /// Enhance audio quality<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enhance_audio_quality")]
        public bool? EnhanceAudioQuality { get; set; }

        /// <summary>
        /// Verified Voice Design uploads reuse the first preview unless false. Other uploads generate a new sample only when true.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generate_sample")]
        public bool? GenerateSample { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateModelRequest" /> class.
        /// </summary>
        /// <param name="title">
        /// Model title or name
        /// </param>
        /// <param name="voices">
        /// Upload voices files that will be used to tune the model
        /// </param>
        /// <param name="visibility">
        /// Model visibility. Public requests are downgraded to private; use the web publish flow to publish publicly. Unlist allows anyone with the link to access, while private is visible only to the creator.<br/>
        /// Default Value: private
        /// </param>
        /// <param name="description">
        /// Model description<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="coverImage">
        /// Model cover image, this is required if the model is public<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="coverImagename">
        /// Model cover image, this is required if the model is public<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="texts">
        /// Texts corresponding to the voices, if unspecified, ASR will be performed on the voices<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voiceDesignSignatures">
        /// Signatures from /v1/voice-design candidates, one per voice in the same order. When every uploaded voice verifies, the model is stamped source=voice_design; an invalid signature rejects the request.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="tags">
        /// Model tags
        /// </param>
        /// <param name="enhanceAudioQuality">
        /// Enhance audio quality<br/>
        /// Default Value: true
        /// </param>
        /// <param name="generateSample">
        /// Verified Voice Design uploads reuse the first preview unless false. Other uploads generate a new sample only when true.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="type">
        /// Model type, tts is for text to speech
        /// </param>
        /// <param name="trainMode">
        /// Model train mode, for TTS model, fast means model instantly available after creation
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateModelRequest(
            string title,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<byte[]>, byte[]> voices,
            global::FishAudio.CreateModelRequestVisibility? visibility,
            string? description,
            byte[]? coverImage,
            string? coverImagename,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? texts,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? voiceDesignSignatures,
            global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>? tags,
            bool? enhanceAudioQuality,
            bool? generateSample,
            string type = "tts",
            string trainMode = "fast")
        {
            this.Visibility = visibility;
            this.Type = type;
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Description = description;
            this.CoverImage = coverImage;
            this.CoverImagename = coverImagename;
            this.TrainMode = trainMode;
            this.Voices = voices;
            this.Texts = texts;
            this.VoiceDesignSignatures = voiceDesignSignatures;
            this.Tags = tags;
            this.EnhanceAudioQuality = enhanceAudioQuality;
            this.GenerateSample = generateSample;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateModelRequest" /> class.
        /// </summary>
        public CreateModelRequest()
        {
        }

    }
}