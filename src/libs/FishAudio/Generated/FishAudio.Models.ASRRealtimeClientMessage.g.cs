
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A message the client sends: one MessagePack map in a binary frame. `type` names the message; its other fields are described on the protocol page (https://docs.fish.audio/api-reference/endpoint/websocket/asr-realtime).
    /// </summary>
    public sealed partial class ASRRealtimeClientMessage
    {
        /// <summary>
        /// `config` first, within 10 seconds of connecting; then `audio` (raw 16-bit little-endian PCM in `data`, as MessagePack `bin`), plus `finalize`, `configure`, `context_add`, `keepalive` and `agent_speaking` at any time; `audio_done` when there is no more audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.ASRRealtimeClientMessageTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::FishAudio.ASRRealtimeClientMessageType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRRealtimeClientMessage" /> class.
        /// </summary>
        /// <param name="type">
        /// `config` first, within 10 seconds of connecting; then `audio` (raw 16-bit little-endian PCM in `data`, as MessagePack `bin`), plus `finalize`, `configure`, `context_add`, `keepalive` and `agent_speaking` at any time; `audio_done` when there is no more audio.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ASRRealtimeClientMessage(
            global::FishAudio.ASRRealtimeClientMessageType type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRRealtimeClientMessage" /> class.
        /// </summary>
        public ASRRealtimeClientMessage()
        {
        }

    }
}