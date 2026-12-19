
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentLLMFallbackModelPayloadModel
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
        GoogleGemma426bA4bIt,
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
    public static class AgentLLMFallbackModelPayloadModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentLLMFallbackModelPayloadModel value)
        {
            return value switch
            {
                AgentLLMFallbackModelPayloadModel.AnthropicClaudeFable51 => "anthropic/claude-fable-5.1",
                AgentLLMFallbackModelPayloadModel.AnthropicClaudeFable52 => "anthropic/claude-fable-5.2",
                AgentLLMFallbackModelPayloadModel.AnthropicClaudeHaiku45 => "anthropic/claude-haiku-4.5",
                AgentLLMFallbackModelPayloadModel.AnthropicClaudeHaiku55 => "anthropic/claude-haiku-5.5",
                AgentLLMFallbackModelPayloadModel.AnthropicClaudeOpus55 => "anthropic/claude-opus-5.5",
                AgentLLMFallbackModelPayloadModel.AnthropicClaudeSonnet46 => "anthropic/claude-sonnet-4.6",
                AgentLLMFallbackModelPayloadModel.AnthropicClaudeSonnet55 => "anthropic/claude-sonnet-5.5",
                AgentLLMFallbackModelPayloadModel.GoogleGemini25Flash => "google/gemini-2.5-flash",
                AgentLLMFallbackModelPayloadModel.GoogleGemini35FlashLite => "google/gemini-3.5-flash-lite",
                AgentLLMFallbackModelPayloadModel.GoogleGemini35FlashLitePriority => "google/gemini-3.5-flash-lite-priority",
                AgentLLMFallbackModelPayloadModel.GoogleGemini36Flash => "google/gemini-3.6-flash",
                AgentLLMFallbackModelPayloadModel.GoogleGemini36FlashPriority => "google/gemini-3.6-flash-priority",
                AgentLLMFallbackModelPayloadModel.GoogleGemini38Flash => "google/gemini-3.8-flash",
                AgentLLMFallbackModelPayloadModel.GoogleGemini38FlashPriority => "google/gemini-3.8-flash-priority",
                AgentLLMFallbackModelPayloadModel.GoogleGemini4Hydrogen => "google/gemini-4-hydrogen",
                AgentLLMFallbackModelPayloadModel.GoogleGemini4HydrogenPriority => "google/gemini-4-hydrogen-priority",
                AgentLLMFallbackModelPayloadModel.GoogleGemini4Neon => "google/gemini-4-neon",
                AgentLLMFallbackModelPayloadModel.GoogleGemini4NeonPriority => "google/gemini-4-neon-priority",
                AgentLLMFallbackModelPayloadModel.GoogleGemma426bA4bIt => "google/gemma-4-26b-a4b-it",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt41 => "openai/gpt-4.1",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt41Fast => "openai/gpt-4.1-fast",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt4o => "openai/gpt-4o",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt4oFast => "openai/gpt-4o-fast",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt5 => "openai/gpt-5",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt56Luna => "openai/gpt-5.6-luna",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt56LunaFast => "openai/gpt-5.6-luna-fast",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt6Astra => "openai/gpt-6-astra",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt6AstraFast => "openai/gpt-6-astra-fast",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt6Luna => "openai/gpt-6-luna",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt6LunaFast => "openai/gpt-6-luna-fast",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt61Sol => "openai/gpt-6.1-sol",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt61SolFast => "openai/gpt-6.1-sol-fast",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt61Terra => "openai/gpt-6.1-terra",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt61TerraFast => "openai/gpt-6.1-terra-fast",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt62Sol => "openai/gpt-6.2-sol",
                AgentLLMFallbackModelPayloadModel.OpenaiGpt62SolFast => "openai/gpt-6.2-sol-fast",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentLLMFallbackModelPayloadModel? ToEnum(string value)
        {
            return value switch
            {
                "anthropic/claude-fable-5.1" => AgentLLMFallbackModelPayloadModel.AnthropicClaudeFable51,
                "anthropic/claude-fable-5.2" => AgentLLMFallbackModelPayloadModel.AnthropicClaudeFable52,
                "anthropic/claude-haiku-4.5" => AgentLLMFallbackModelPayloadModel.AnthropicClaudeHaiku45,
                "anthropic/claude-haiku-5.5" => AgentLLMFallbackModelPayloadModel.AnthropicClaudeHaiku55,
                "anthropic/claude-opus-5.5" => AgentLLMFallbackModelPayloadModel.AnthropicClaudeOpus55,
                "anthropic/claude-sonnet-4.6" => AgentLLMFallbackModelPayloadModel.AnthropicClaudeSonnet46,
                "anthropic/claude-sonnet-5.5" => AgentLLMFallbackModelPayloadModel.AnthropicClaudeSonnet55,
                "google/gemini-2.5-flash" => AgentLLMFallbackModelPayloadModel.GoogleGemini25Flash,
                "google/gemini-3.5-flash-lite" => AgentLLMFallbackModelPayloadModel.GoogleGemini35FlashLite,
                "google/gemini-3.5-flash-lite-priority" => AgentLLMFallbackModelPayloadModel.GoogleGemini35FlashLitePriority,
                "google/gemini-3.6-flash" => AgentLLMFallbackModelPayloadModel.GoogleGemini36Flash,
                "google/gemini-3.6-flash-priority" => AgentLLMFallbackModelPayloadModel.GoogleGemini36FlashPriority,
                "google/gemini-3.8-flash" => AgentLLMFallbackModelPayloadModel.GoogleGemini38Flash,
                "google/gemini-3.8-flash-priority" => AgentLLMFallbackModelPayloadModel.GoogleGemini38FlashPriority,
                "google/gemini-4-hydrogen" => AgentLLMFallbackModelPayloadModel.GoogleGemini4Hydrogen,
                "google/gemini-4-hydrogen-priority" => AgentLLMFallbackModelPayloadModel.GoogleGemini4HydrogenPriority,
                "google/gemini-4-neon" => AgentLLMFallbackModelPayloadModel.GoogleGemini4Neon,
                "google/gemini-4-neon-priority" => AgentLLMFallbackModelPayloadModel.GoogleGemini4NeonPriority,
                "google/gemma-4-26b-a4b-it" => AgentLLMFallbackModelPayloadModel.GoogleGemma426bA4bIt,
                "openai/gpt-4.1" => AgentLLMFallbackModelPayloadModel.OpenaiGpt41,
                "openai/gpt-4.1-fast" => AgentLLMFallbackModelPayloadModel.OpenaiGpt41Fast,
                "openai/gpt-4o" => AgentLLMFallbackModelPayloadModel.OpenaiGpt4o,
                "openai/gpt-4o-fast" => AgentLLMFallbackModelPayloadModel.OpenaiGpt4oFast,
                "openai/gpt-5" => AgentLLMFallbackModelPayloadModel.OpenaiGpt5,
                "openai/gpt-5.6-luna" => AgentLLMFallbackModelPayloadModel.OpenaiGpt56Luna,
                "openai/gpt-5.6-luna-fast" => AgentLLMFallbackModelPayloadModel.OpenaiGpt56LunaFast,
                "openai/gpt-6-astra" => AgentLLMFallbackModelPayloadModel.OpenaiGpt6Astra,
                "openai/gpt-6-astra-fast" => AgentLLMFallbackModelPayloadModel.OpenaiGpt6AstraFast,
                "openai/gpt-6-luna" => AgentLLMFallbackModelPayloadModel.OpenaiGpt6Luna,
                "openai/gpt-6-luna-fast" => AgentLLMFallbackModelPayloadModel.OpenaiGpt6LunaFast,
                "openai/gpt-6.1-sol" => AgentLLMFallbackModelPayloadModel.OpenaiGpt61Sol,
                "openai/gpt-6.1-sol-fast" => AgentLLMFallbackModelPayloadModel.OpenaiGpt61SolFast,
                "openai/gpt-6.1-terra" => AgentLLMFallbackModelPayloadModel.OpenaiGpt61Terra,
                "openai/gpt-6.1-terra-fast" => AgentLLMFallbackModelPayloadModel.OpenaiGpt61TerraFast,
                "openai/gpt-6.2-sol" => AgentLLMFallbackModelPayloadModel.OpenaiGpt62Sol,
                "openai/gpt-6.2-sol-fast" => AgentLLMFallbackModelPayloadModel.OpenaiGpt62SolFast,
                _ => null,
            };
        }
    }
}