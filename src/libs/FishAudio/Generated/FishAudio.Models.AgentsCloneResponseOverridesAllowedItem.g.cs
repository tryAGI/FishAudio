
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsCloneResponseOverridesAllowedItem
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
    public static class AgentsCloneResponseOverridesAllowedItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsCloneResponseOverridesAllowedItem value)
        {
            return value switch
            {
                AgentsCloneResponseOverridesAllowedItem.AsrModel => "asr.model",
                AgentsCloneResponseOverridesAllowedItem.FirstMessage => "first_message",
                AgentsCloneResponseOverridesAllowedItem.Language => "language",
                AgentsCloneResponseOverridesAllowedItem.LlmFallback => "llm.fallback",
                AgentsCloneResponseOverridesAllowedItem.SystemPrompt => "system_prompt",
                AgentsCloneResponseOverridesAllowedItem.VoiceId => "voice_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsCloneResponseOverridesAllowedItem? ToEnum(string value)
        {
            return value switch
            {
                "asr.model" => AgentsCloneResponseOverridesAllowedItem.AsrModel,
                "first_message" => AgentsCloneResponseOverridesAllowedItem.FirstMessage,
                "language" => AgentsCloneResponseOverridesAllowedItem.Language,
                "llm.fallback" => AgentsCloneResponseOverridesAllowedItem.LlmFallback,
                "system_prompt" => AgentsCloneResponseOverridesAllowedItem.SystemPrompt,
                "voice_id" => AgentsCloneResponseOverridesAllowedItem.VoiceId,
                _ => null,
            };
        }
    }
}