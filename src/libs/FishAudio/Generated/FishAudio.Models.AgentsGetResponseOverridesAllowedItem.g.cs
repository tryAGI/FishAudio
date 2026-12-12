
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsGetResponseOverridesAllowedItem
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
    public static class AgentsGetResponseOverridesAllowedItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsGetResponseOverridesAllowedItem value)
        {
            return value switch
            {
                AgentsGetResponseOverridesAllowedItem.AsrModel => "asr.model",
                AgentsGetResponseOverridesAllowedItem.FirstMessage => "first_message",
                AgentsGetResponseOverridesAllowedItem.Language => "language",
                AgentsGetResponseOverridesAllowedItem.LlmFallback => "llm.fallback",
                AgentsGetResponseOverridesAllowedItem.SystemPrompt => "system_prompt",
                AgentsGetResponseOverridesAllowedItem.VoiceId => "voice_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsGetResponseOverridesAllowedItem? ToEnum(string value)
        {
            return value switch
            {
                "asr.model" => AgentsGetResponseOverridesAllowedItem.AsrModel,
                "first_message" => AgentsGetResponseOverridesAllowedItem.FirstMessage,
                "language" => AgentsGetResponseOverridesAllowedItem.Language,
                "llm.fallback" => AgentsGetResponseOverridesAllowedItem.LlmFallback,
                "system_prompt" => AgentsGetResponseOverridesAllowedItem.SystemPrompt,
                "voice_id" => AgentsGetResponseOverridesAllowedItem.VoiceId,
                _ => null,
            };
        }
    }
}