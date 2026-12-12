
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// What runs the agent's voice calls. pipeline, the default, chains the agent's speech recognition (asr), language model (llm) and speech model (voice.engine). realtime (preview) puts Fish Audio's realtime voice model, realtime-1-mini, on the call. One model listens, takes turns, writes the replies and speaks them in the agent's voice (voice.voice_id), with the agent's prompt and tools. Under realtime the agent keeps its llm, asr, voice.engine, voice.tts_model and turn-taking settings. They do not act on a realtime call and run the agent's text conversations, its tests and the calls the realtime model does not take. It runs English sessions, so a session in another language, and a call it cannot take, runs as pipeline with the agent's text-to-speech model. Knowledge base documents are not used on realtime calls. realtime is only available to teams it has been enabled for, other teams get a 403 when they set it.<br/>
    /// Default Value: pipeline
    /// </summary>
    public enum AgentsConfigUpdateResponseMode
    {
        /// <summary>
        ///
        /// </summary>
        Pipeline,
        /// <summary>
        ///
        /// </summary>
        Realtime,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsConfigUpdateResponseModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsConfigUpdateResponseMode value)
        {
            return value switch
            {
                AgentsConfigUpdateResponseMode.Pipeline => "pipeline",
                AgentsConfigUpdateResponseMode.Realtime => "realtime",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsConfigUpdateResponseMode? ToEnum(string value)
        {
            return value switch
            {
                "pipeline" => AgentsConfigUpdateResponseMode.Pipeline,
                "realtime" => AgentsConfigUpdateResponseMode.Realtime,
                _ => null,
            };
        }
    }
}