
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentLLMFallbackModelRedactedModel
    {
        /// <summary>
        ///
        /// </summary>
        AnthropicClaudeFable51,
        /// <summary>
        ///
        /// </summary>
        AnthropicClaudeFable52,
        /// <summary>
        ///
        /// </summary>
        AnthropicClaudeHaiku45,
        /// <summary>
        ///
        /// </summary>
        AnthropicClaudeHaiku55,
        /// <summary>
        ///
        /// </summary>
        AnthropicClaudeOpus55,
        /// <summary>
        ///
        /// </summary>
        AnthropicClaudeSonnet46,
        /// <summary>
        ///
        /// </summary>
        AnthropicClaudeSonnet55,
        /// <summary>
        ///
        /// </summary>
        FishaudioRealtime1Mini,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini25Flash,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini35FlashLite,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini35FlashLitePriority,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini36Flash,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini36FlashPriority,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini38Flash,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini38FlashPriority,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini4Hydrogen,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini4HydrogenPriority,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini4Neon,
        /// <summary>
        ///
        /// </summary>
        GoogleGemini4NeonPriority,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt41,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt41Fast,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt4o,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt4oFast,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt5,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt56Luna,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt56LunaFast,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt6Astra,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt6AstraFast,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt6Luna,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt6LunaFast,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt61Sol,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt61SolFast,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt61Terra,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt61TerraFast,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt62Sol,
        /// <summary>
        ///
        /// </summary>
        OpenaiGpt62SolFast,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentLLMFallbackModelRedactedModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentLLMFallbackModelRedactedModel value)
        {
            return value switch
            {
                AgentLLMFallbackModelRedactedModel.AnthropicClaudeFable51 => "anthropic/claude-fable-5.1",
                AgentLLMFallbackModelRedactedModel.AnthropicClaudeFable52 => "anthropic/claude-fable-5.2",
                AgentLLMFallbackModelRedactedModel.AnthropicClaudeHaiku45 => "anthropic/claude-haiku-4.5",
                AgentLLMFallbackModelRedactedModel.AnthropicClaudeHaiku55 => "anthropic/claude-haiku-5.5",
                AgentLLMFallbackModelRedactedModel.AnthropicClaudeOpus55 => "anthropic/claude-opus-5.5",
                AgentLLMFallbackModelRedactedModel.AnthropicClaudeSonnet46 => "anthropic/claude-sonnet-4.6",
                AgentLLMFallbackModelRedactedModel.AnthropicClaudeSonnet55 => "anthropic/claude-sonnet-5.5",
                AgentLLMFallbackModelRedactedModel.FishaudioRealtime1Mini => "fishaudio/realtime-1-mini",
                AgentLLMFallbackModelRedactedModel.GoogleGemini25Flash => "google/gemini-2.5-flash",
                AgentLLMFallbackModelRedactedModel.GoogleGemini35FlashLite => "google/gemini-3.5-flash-lite",
                AgentLLMFallbackModelRedactedModel.GoogleGemini35FlashLitePriority => "google/gemini-3.5-flash-lite-priority",
                AgentLLMFallbackModelRedactedModel.GoogleGemini36Flash => "google/gemini-3.6-flash",
                AgentLLMFallbackModelRedactedModel.GoogleGemini36FlashPriority => "google/gemini-3.6-flash-priority",
                AgentLLMFallbackModelRedactedModel.GoogleGemini38Flash => "google/gemini-3.8-flash",
                AgentLLMFallbackModelRedactedModel.GoogleGemini38FlashPriority => "google/gemini-3.8-flash-priority",
                AgentLLMFallbackModelRedactedModel.GoogleGemini4Hydrogen => "google/gemini-4-hydrogen",
                AgentLLMFallbackModelRedactedModel.GoogleGemini4HydrogenPriority => "google/gemini-4-hydrogen-priority",
                AgentLLMFallbackModelRedactedModel.GoogleGemini4Neon => "google/gemini-4-neon",
                AgentLLMFallbackModelRedactedModel.GoogleGemini4NeonPriority => "google/gemini-4-neon-priority",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt41 => "openai/gpt-4.1",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt41Fast => "openai/gpt-4.1-fast",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt4o => "openai/gpt-4o",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt4oFast => "openai/gpt-4o-fast",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt5 => "openai/gpt-5",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt56Luna => "openai/gpt-5.6-luna",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt56LunaFast => "openai/gpt-5.6-luna-fast",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt6Astra => "openai/gpt-6-astra",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt6AstraFast => "openai/gpt-6-astra-fast",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt6Luna => "openai/gpt-6-luna",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt6LunaFast => "openai/gpt-6-luna-fast",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt61Sol => "openai/gpt-6.1-sol",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt61SolFast => "openai/gpt-6.1-sol-fast",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt61Terra => "openai/gpt-6.1-terra",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt61TerraFast => "openai/gpt-6.1-terra-fast",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt62Sol => "openai/gpt-6.2-sol",
                AgentLLMFallbackModelRedactedModel.OpenaiGpt62SolFast => "openai/gpt-6.2-sol-fast",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentLLMFallbackModelRedactedModel? ToEnum(string value)
        {
            return value switch
            {
                "anthropic/claude-fable-5.1" => AgentLLMFallbackModelRedactedModel.AnthropicClaudeFable51,
                "anthropic/claude-fable-5.2" => AgentLLMFallbackModelRedactedModel.AnthropicClaudeFable52,
                "anthropic/claude-haiku-4.5" => AgentLLMFallbackModelRedactedModel.AnthropicClaudeHaiku45,
                "anthropic/claude-haiku-5.5" => AgentLLMFallbackModelRedactedModel.AnthropicClaudeHaiku55,
                "anthropic/claude-opus-5.5" => AgentLLMFallbackModelRedactedModel.AnthropicClaudeOpus55,
                "anthropic/claude-sonnet-4.6" => AgentLLMFallbackModelRedactedModel.AnthropicClaudeSonnet46,
                "anthropic/claude-sonnet-5.5" => AgentLLMFallbackModelRedactedModel.AnthropicClaudeSonnet55,
                "fishaudio/realtime-1-mini" => AgentLLMFallbackModelRedactedModel.FishaudioRealtime1Mini,
                "google/gemini-2.5-flash" => AgentLLMFallbackModelRedactedModel.GoogleGemini25Flash,
                "google/gemini-3.5-flash-lite" => AgentLLMFallbackModelRedactedModel.GoogleGemini35FlashLite,
                "google/gemini-3.5-flash-lite-priority" => AgentLLMFallbackModelRedactedModel.GoogleGemini35FlashLitePriority,
                "google/gemini-3.6-flash" => AgentLLMFallbackModelRedactedModel.GoogleGemini36Flash,
                "google/gemini-3.6-flash-priority" => AgentLLMFallbackModelRedactedModel.GoogleGemini36FlashPriority,
                "google/gemini-3.8-flash" => AgentLLMFallbackModelRedactedModel.GoogleGemini38Flash,
                "google/gemini-3.8-flash-priority" => AgentLLMFallbackModelRedactedModel.GoogleGemini38FlashPriority,
                "google/gemini-4-hydrogen" => AgentLLMFallbackModelRedactedModel.GoogleGemini4Hydrogen,
                "google/gemini-4-hydrogen-priority" => AgentLLMFallbackModelRedactedModel.GoogleGemini4HydrogenPriority,
                "google/gemini-4-neon" => AgentLLMFallbackModelRedactedModel.GoogleGemini4Neon,
                "google/gemini-4-neon-priority" => AgentLLMFallbackModelRedactedModel.GoogleGemini4NeonPriority,
                "openai/gpt-4.1" => AgentLLMFallbackModelRedactedModel.OpenaiGpt41,
                "openai/gpt-4.1-fast" => AgentLLMFallbackModelRedactedModel.OpenaiGpt41Fast,
                "openai/gpt-4o" => AgentLLMFallbackModelRedactedModel.OpenaiGpt4o,
                "openai/gpt-4o-fast" => AgentLLMFallbackModelRedactedModel.OpenaiGpt4oFast,
                "openai/gpt-5" => AgentLLMFallbackModelRedactedModel.OpenaiGpt5,
                "openai/gpt-5.6-luna" => AgentLLMFallbackModelRedactedModel.OpenaiGpt56Luna,
                "openai/gpt-5.6-luna-fast" => AgentLLMFallbackModelRedactedModel.OpenaiGpt56LunaFast,
                "openai/gpt-6-astra" => AgentLLMFallbackModelRedactedModel.OpenaiGpt6Astra,
                "openai/gpt-6-astra-fast" => AgentLLMFallbackModelRedactedModel.OpenaiGpt6AstraFast,
                "openai/gpt-6-luna" => AgentLLMFallbackModelRedactedModel.OpenaiGpt6Luna,
                "openai/gpt-6-luna-fast" => AgentLLMFallbackModelRedactedModel.OpenaiGpt6LunaFast,
                "openai/gpt-6.1-sol" => AgentLLMFallbackModelRedactedModel.OpenaiGpt61Sol,
                "openai/gpt-6.1-sol-fast" => AgentLLMFallbackModelRedactedModel.OpenaiGpt61SolFast,
                "openai/gpt-6.1-terra" => AgentLLMFallbackModelRedactedModel.OpenaiGpt61Terra,
                "openai/gpt-6.1-terra-fast" => AgentLLMFallbackModelRedactedModel.OpenaiGpt61TerraFast,
                "openai/gpt-6.2-sol" => AgentLLMFallbackModelRedactedModel.OpenaiGpt62Sol,
                "openai/gpt-6.2-sol-fast" => AgentLLMFallbackModelRedactedModel.OpenaiGpt62SolFast,
                _ => null,
            };
        }
    }
}