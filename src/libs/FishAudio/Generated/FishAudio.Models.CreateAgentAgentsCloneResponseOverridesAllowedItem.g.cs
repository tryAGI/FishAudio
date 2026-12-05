
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentAgentsCloneResponseOverridesAllowedItem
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
    public static class CreateAgentAgentsCloneResponseOverridesAllowedItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentAgentsCloneResponseOverridesAllowedItem value)
        {
            return value switch
            {
                CreateAgentAgentsCloneResponseOverridesAllowedItem.AsrModel => "asr.model",
                CreateAgentAgentsCloneResponseOverridesAllowedItem.FirstMessage => "first_message",
                CreateAgentAgentsCloneResponseOverridesAllowedItem.Language => "language",
                CreateAgentAgentsCloneResponseOverridesAllowedItem.LlmFallback => "llm.fallback",
                CreateAgentAgentsCloneResponseOverridesAllowedItem.SystemPrompt => "system_prompt",
                CreateAgentAgentsCloneResponseOverridesAllowedItem.VoiceId => "voice_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentAgentsCloneResponseOverridesAllowedItem? ToEnum(string value)
        {
            return value switch
            {
                "asr.model" => CreateAgentAgentsCloneResponseOverridesAllowedItem.AsrModel,
                "first_message" => CreateAgentAgentsCloneResponseOverridesAllowedItem.FirstMessage,
                "language" => CreateAgentAgentsCloneResponseOverridesAllowedItem.Language,
                "llm.fallback" => CreateAgentAgentsCloneResponseOverridesAllowedItem.LlmFallback,
                "system_prompt" => CreateAgentAgentsCloneResponseOverridesAllowedItem.SystemPrompt,
                "voice_id" => CreateAgentAgentsCloneResponseOverridesAllowedItem.VoiceId,
                _ => null,
            };
        }
    }
}