
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsUpdateResponseOverridesAllowedItem
    {
        /// <summary>
        ///
        /// </summary>
        AsrModel,
        /// <summary>
        ///
        /// </summary>
        FirstMessage,
        /// <summary>
        ///
        /// </summary>
        Language,
        /// <summary>
        ///
        /// </summary>
        LlmFallback,
        /// <summary>
        ///
        /// </summary>
        SystemPrompt,
        /// <summary>
        ///
        /// </summary>
        VoiceId,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsUpdateResponseOverridesAllowedItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsUpdateResponseOverridesAllowedItem value)
        {
            return value switch
            {
                AgentsUpdateResponseOverridesAllowedItem.AsrModel => "asr.model",
                AgentsUpdateResponseOverridesAllowedItem.FirstMessage => "first_message",
                AgentsUpdateResponseOverridesAllowedItem.Language => "language",
                AgentsUpdateResponseOverridesAllowedItem.LlmFallback => "llm.fallback",
                AgentsUpdateResponseOverridesAllowedItem.SystemPrompt => "system_prompt",
                AgentsUpdateResponseOverridesAllowedItem.VoiceId => "voice_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsUpdateResponseOverridesAllowedItem? ToEnum(string value)
        {
            return value switch
            {
                "asr.model" => AgentsUpdateResponseOverridesAllowedItem.AsrModel,
                "first_message" => AgentsUpdateResponseOverridesAllowedItem.FirstMessage,
                "language" => AgentsUpdateResponseOverridesAllowedItem.Language,
                "llm.fallback" => AgentsUpdateResponseOverridesAllowedItem.LlmFallback,
                "system_prompt" => AgentsUpdateResponseOverridesAllowedItem.SystemPrompt,
                "voice_id" => AgentsUpdateResponseOverridesAllowedItem.VoiceId,
                _ => null,
            };
        }
    }
}