
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// A message the server sends: one MessagePack map in a binary frame. `type` names the message; its other fields are described on the protocol page (https://docs.fish.audio/api-reference/endpoint/websocket/asr-realtime). Ignore fields and message types you do not know: version 1 only ever adds them.
    /// </summary>
    public sealed partial class ASRRealtimeServerMessage
    {
        /// <summary>
        /// The message type: one of `session_started`, `speech_start`, `user_turn_taken`, `draft`, `eager_end_of_turn`, `turn_resumed`, `user_backchannel`, `committed`, `vad`, `eot_prob`, `configured`, `progress`, `error`, `session_done`. New types may be added; ignore a type you do not know.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Increases by one per server message within the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seq")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Seq { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRRealtimeServerMessage" /> class.
        /// </summary>
        /// <param name="type">
        /// The message type: one of `session_started`, `speech_start`, `user_turn_taken`, `draft`, `eager_end_of_turn`, `turn_resumed`, `user_backchannel`, `committed`, `vad`, `eot_prob`, `configured`, `progress`, `error`, `session_done`. New types may be added; ignore a type you do not know.
        /// </param>
        /// <param name="seq">
        /// Increases by one per server message within the session.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ASRRealtimeServerMessage(
            string type,
            int seq)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Seq = seq;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ASRRealtimeServerMessage" /> class.
        /// </summary>
        public ASRRealtimeServerMessage()
        {
        }

    }
}