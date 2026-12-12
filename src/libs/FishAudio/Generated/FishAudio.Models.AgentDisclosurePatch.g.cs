
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentDisclosurePatch
    {
        /// <summary>
        /// `off` (default): no notice. `text`: the agent says `text`. `audio`: the clip named by `audio_asset_id` is played.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        public global::FishAudio.AgentDisclosurePatchMode? Mode { get; set; }

        /// <summary>
        /// With `mode` `text`, the words the agent says. With `mode` `audio`, what the clip says: it is what the transcript shows, and what the agent says in its own voice when the clip cannot be played. Takes `{{variables}}` like `first_message`. Required when `mode` is `text` or `audio`. Up to 2,000 characters.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        public string? Text { get; set; }

        /// <summary>
        /// `text` mode: the Voice Library voice or clone the notice is said in. `null` (default): the agent's voice.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        public string? VoiceId { get; set; }

        /// <summary>
        /// `text` mode: speaking rate of the notice, 0.5 to 2.0. It takes the place of `voice.speed` for the notice, it does not multiply it. `null` (default): `voice.speed`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speed")]
        public double? Speed { get; set; }

        /// <summary>
        /// `audio` mode: the id of a clip uploaded through `POST /v1/agent/disclosure-clips`. Required when `mode` is `audio`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_asset_id")]
        public string? AudioAssetId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentDisclosurePatch" /> class.
        /// </summary>
        /// <param name="mode">
        /// `off` (default): no notice. `text`: the agent says `text`. `audio`: the clip named by `audio_asset_id` is played.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="text">
        /// With `mode` `text`, the words the agent says. With `mode` `audio`, what the clip says: it is what the transcript shows, and what the agent says in its own voice when the clip cannot be played. Takes `{{variables}}` like `first_message`. Required when `mode` is `text` or `audio`. Up to 2,000 characters.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="voiceId">
        /// `text` mode: the Voice Library voice or clone the notice is said in. `null` (default): the agent's voice.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="speed">
        /// `text` mode: speaking rate of the notice, 0.5 to 2.0. It takes the place of `voice.speed` for the notice, it does not multiply it. `null` (default): `voice.speed`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="audioAssetId">
        /// `audio` mode: the id of a clip uploaded through `POST /v1/agent/disclosure-clips`. Required when `mode` is `audio`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentDisclosurePatch(
            global::FishAudio.AgentDisclosurePatchMode? mode,
            string? text,
            string? voiceId,
            double? speed,
            string? audioAssetId)
        {
            this.Mode = mode;
            this.Text = text;
            this.VoiceId = voiceId;
            this.Speed = speed;
            this.AudioAssetId = audioAssetId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentDisclosurePatch" /> class.
        /// </summary>
        public AgentDisclosurePatch()
        {
        }

    }
}