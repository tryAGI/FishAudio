
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// How `warm_briefing_instructions` is used. Applies to warm transfers whose warm_connect is `confirm` or `briefing`, and is ignored for cold transfers and `direct`. `prompt` (the default): the instructions guide the agent, which words the briefing itself and adds what it knows about the call. `fixed`: the instructions, with `{{variable}}` placeholders filled in, are exactly what the agent says to the person who answers, with nothing added. With `briefing`, the caller is connected once it is said. With `confirm`, the agent then waits for the person's answer and can still tell them more about the call if they ask. When `warm_briefing_instructions` is empty, or only whitespace once placeholders are filled in, `fixed` works like `prompt`. With `warm_press_keys` on and `warm_human_detection` off, the agent first gets through the phone menu and says the instructions once a person answers.<br/>
    /// Default Value: prompt
    /// </summary>
    public enum AgentTransferDestinationPatchWarmBriefingType
    {
        /// <summary>
        /// the instructions guide the agent, which words the briefing itself and adds what it knows about the call. `fixed`: the instructions, with `{{variable}}` placeholders filled in, are exactly what the agent says to the person who answers, with nothing added. With `briefing`, the caller is connected once it is said. With `confirm`, the agent then waits for the person's answer and can still tell them more about the call if they ask. When `warm_briefing_instructions` is empty, or only whitespace once placeholders are filled in, `fixed` works like `prompt`. With `warm_press_keys` on and `warm_human_detection` off, the agent first gets through the phone menu and says the instructions once a person answers.
        /// </summary>
        Fixed,
        /// <summary>
        /// the instructions guide the agent, which words the briefing itself and adds what it knows about the call. `fixed`: the instructions, with `{{variable}}` placeholders filled in, are exactly what the agent says to the person who answers, with nothing added. With `briefing`, the caller is connected once it is said. With `confirm`, the agent then waits for the person's answer and can still tell them more about the call if they ask. When `warm_briefing_instructions` is empty, or only whitespace once placeholders are filled in, `fixed` works like `prompt`. With `warm_press_keys` on and `warm_human_detection` off, the agent first gets through the phone menu and says the instructions once a person answers.
        /// </summary>
        Prompt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentTransferDestinationPatchWarmBriefingTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentTransferDestinationPatchWarmBriefingType value)
        {
            return value switch
            {
                AgentTransferDestinationPatchWarmBriefingType.Fixed => "fixed",
                AgentTransferDestinationPatchWarmBriefingType.Prompt => "prompt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentTransferDestinationPatchWarmBriefingType? ToEnum(string value)
        {
            return value switch
            {
                "fixed" => AgentTransferDestinationPatchWarmBriefingType.Fixed,
                "prompt" => AgentTransferDestinationPatchWarmBriefingType.Prompt,
                _ => null,
            };
        }
    }
}