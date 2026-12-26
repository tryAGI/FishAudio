
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// live3 only. What happens to a session live3 cannot speak. fish_tts (default): the session runs on Fish TTS in the agent's voice, and the session lists why in engine_fallbacks. none: no Fish TTS. What can be known before the call is refused with 422: publishing, making an older version live, or creating a session (web or outbound call, the console test call too), when the language is not one live3 speaks (en, ja, zh, ko, es, fr, de, pt), when one of the speech model's own voices meets a language other than English, or when the agent's voice is not a Voice Library voice or clone the team can use. A session's overrides are checked the same way, once laid over the config. Draft saves are not checked. An inbound call's conversation-init webhook voice override that live3 cannot run is left out, and the call runs on the agent's own voice and language. A session live3 still cannot run (an inbound call, or a voice the engine refuses when the call starts) ends with conversation_status error and end_reason internal_error, and the session's engine_refusal says why. Ignored on fish_tts.<br/>
    /// Default Value: fish_tts
    /// </summary>
    public enum PublicAgentVoiceConfigLive3Fallback
    {
        /// <summary>
        /// the session runs on Fish TTS in the agent's voice, and the session lists why in engine_fallbacks. none: no Fish TTS. What can be known before the call is refused with 422: publishing, making an older version live, or creating a session (web or outbound call, the console test call too), when the language is not one live3 speaks (en, ja, zh, ko, es, fr, de, pt), when one of the speech model's own voices meets a language other than English, or when the agent's voice is not a Voice Library voice or clone the team can use. A session's overrides are checked the same way, once laid over the config. Draft saves are not checked. An inbound call's conversation-init webhook voice override that live3 cannot run is left out, and the call runs on the agent's own voice and language. A session live3 still cannot run (an inbound call, or a voice the engine refuses when the call starts) ends with conversation_status error and end_reason internal_error, and the session's engine_refusal says why. Ignored on fish_tts.
        /// </summary>
        FishTts,
        /// <summary>
        /// the session runs on Fish TTS in the agent's voice, and the session lists why in engine_fallbacks. none: no Fish TTS. What can be known before the call is refused with 422: publishing, making an older version live, or creating a session (web or outbound call, the console test call too), when the language is not one live3 speaks (en, ja, zh, ko, es, fr, de, pt), when one of the speech model's own voices meets a language other than English, or when the agent's voice is not a Voice Library voice or clone the team can use. A session's overrides are checked the same way, once laid over the config. Draft saves are not checked. An inbound call's conversation-init webhook voice override that live3 cannot run is left out, and the call runs on the agent's own voice and language. A session live3 still cannot run (an inbound call, or a voice the engine refuses when the call starts) ends with conversation_status error and end_reason internal_error, and the session's engine_refusal says why. Ignored on fish_tts.
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicAgentVoiceConfigLive3FallbackExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentVoiceConfigLive3Fallback value)
        {
            return value switch
            {
                PublicAgentVoiceConfigLive3Fallback.FishTts => "fish_tts",
                PublicAgentVoiceConfigLive3Fallback.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentVoiceConfigLive3Fallback? ToEnum(string value)
        {
            return value switch
            {
                "fish_tts" => PublicAgentVoiceConfigLive3Fallback.FishTts,
                "none" => PublicAgentVoiceConfigLive3Fallback.None,
                _ => null,
            };
        }
    }
}