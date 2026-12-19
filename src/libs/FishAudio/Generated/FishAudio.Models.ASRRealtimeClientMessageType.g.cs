
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `config` first, within 10 seconds of connecting; then `audio` (raw 16-bit little-endian PCM in `data`, as MessagePack `bin`), plus `finalize`, `configure`, `context_add`, `keepalive` and `agent_speaking` at any time; `audio_done` when there is no more audio.
    /// </summary>
    public enum ASRRealtimeClientMessageType
    {
        /// <summary>
        ///
        /// </summary>
        AgentSpeaking,
        /// <summary>
        ///
        /// </summary>
        Audio,
        /// <summary>
        ///
        /// </summary>
        AudioDone,
        /// <summary>
        ///
        /// </summary>
        Config,
        /// <summary>
        ///
        /// </summary>
        Configure,
        /// <summary>
        ///
        /// </summary>
        ContextAdd,
        /// <summary>
        ///
        /// </summary>
        Finalize,
        /// <summary>
        ///
        /// </summary>
        Keepalive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ASRRealtimeClientMessageTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ASRRealtimeClientMessageType value)
        {
            return value switch
            {
                ASRRealtimeClientMessageType.AgentSpeaking => "agent_speaking",
                ASRRealtimeClientMessageType.Audio => "audio",
                ASRRealtimeClientMessageType.AudioDone => "audio_done",
                ASRRealtimeClientMessageType.Config => "config",
                ASRRealtimeClientMessageType.Configure => "configure",
                ASRRealtimeClientMessageType.ContextAdd => "context_add",
                ASRRealtimeClientMessageType.Finalize => "finalize",
                ASRRealtimeClientMessageType.Keepalive => "keepalive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ASRRealtimeClientMessageType? ToEnum(string value)
        {
            return value switch
            {
                "agent_speaking" => ASRRealtimeClientMessageType.AgentSpeaking,
                "audio" => ASRRealtimeClientMessageType.Audio,
                "audio_done" => ASRRealtimeClientMessageType.AudioDone,
                "config" => ASRRealtimeClientMessageType.Config,
                "configure" => ASRRealtimeClientMessageType.Configure,
                "context_add" => ASRRealtimeClientMessageType.ContextAdd,
                "finalize" => ASRRealtimeClientMessageType.Finalize,
                "keepalive" => ASRRealtimeClientMessageType.Keepalive,
                _ => null,
            };
        }
    }
}