
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsCreateResponseOverridesAllowedItem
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
    public static class AgentsCreateResponseOverridesAllowedItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsCreateResponseOverridesAllowedItem value)
        {
            return value switch
            {
                AgentsCreateResponseOverridesAllowedItem.AsrModel => "asr.model",
                AgentsCreateResponseOverridesAllowedItem.FirstMessage => "first_message",
                AgentsCreateResponseOverridesAllowedItem.Language => "language",
                AgentsCreateResponseOverridesAllowedItem.LlmFallback => "llm.fallback",
                AgentsCreateResponseOverridesAllowedItem.SystemPrompt => "system_prompt",
                AgentsCreateResponseOverridesAllowedItem.VoiceId => "voice_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsCreateResponseOverridesAllowedItem? ToEnum(string value)
        {
            return value switch
            {
                "asr.model" => AgentsCreateResponseOverridesAllowedItem.AsrModel,
                "first_message" => AgentsCreateResponseOverridesAllowedItem.FirstMessage,
                "language" => AgentsCreateResponseOverridesAllowedItem.Language,
                "llm.fallback" => AgentsCreateResponseOverridesAllowedItem.LlmFallback,
                "system_prompt" => AgentsCreateResponseOverridesAllowedItem.SystemPrompt,
                "voice_id" => AgentsCreateResponseOverridesAllowedItem.VoiceId,
                _ => null,
            };
        }
    }
}