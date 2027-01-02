
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Warm transfers only (all three `warm_connect` options), ignored for cold transfers. A line the agent says, in its own voice, to the caller and the person at the destination right after they are connected, played once and not interruptible, after which the agent leaves. Independent of `warm_connected_tone`: when both are on, the tone plays first and this line follows. `off` (default): no line. `generated`: the agent writes one short line in the caller's language telling both sides who they are connected with and why, starting when the transfer starts; `warm_connected_announcement_instructions` can replace what the line says. `fixed`: the agent says `warm_connected_announcement_message` word for word. The line plays only once its voice is ready, and nothing replaces it: when they connect it is checked once, and with `warm_connected_tone` on it is checked again when the tone ends, so a line that becomes ready during the tone still follows it. Not ready by then (not yet written, or its voice failed): only the tone plays if `warm_connected_tone` is on, otherwise nothing plays. A value outside these three is rejected. Kept when the transfer is switched to cold, and has no effect there.<br/>
    /// Default Value: off
    /// </summary>
    public enum AgentTransferDestinationPatchWarmConnectedAnnouncementMode
    {
        /// <summary>
        /// when both are on, the tone plays first and this line follows. `off` (default): no line. `generated`: the agent writes one short line in the caller's language telling both sides who they are connected with and why, starting when the transfer starts; `warm_connected_announcement_instructions` can replace what the line says. `fixed`: the agent says `warm_connected_announcement_message` word for word. The line plays only once its voice is ready, and nothing replaces it: when they connect it is checked once, and with `warm_connected_tone` on it is checked again when the tone ends, so a line that becomes ready during the tone still follows it. Not ready by then (not yet written, or its voice failed): only the tone plays if `warm_connected_tone` is on, otherwise nothing plays. A value outside these three is rejected. Kept when the transfer is switched to cold, and has no effect there.
        /// </summary>
        Fixed,
        /// <summary>
        /// when both are on, the tone plays first and this line follows. `off` (default): no line. `generated`: the agent writes one short line in the caller's language telling both sides who they are connected with and why, starting when the transfer starts; `warm_connected_announcement_instructions` can replace what the line says. `fixed`: the agent says `warm_connected_announcement_message` word for word. The line plays only once its voice is ready, and nothing replaces it: when they connect it is checked once, and with `warm_connected_tone` on it is checked again when the tone ends, so a line that becomes ready during the tone still follows it. Not ready by then (not yet written, or its voice failed): only the tone plays if `warm_connected_tone` is on, otherwise nothing plays. A value outside these three is rejected. Kept when the transfer is switched to cold, and has no effect there.
        /// </summary>
        Generated,
        /// <summary>
        /// when both are on, the tone plays first and this line follows. `off` (default): no line. `generated`: the agent writes one short line in the caller's language telling both sides who they are connected with and why, starting when the transfer starts; `warm_connected_announcement_instructions` can replace what the line says. `fixed`: the agent says `warm_connected_announcement_message` word for word. The line plays only once its voice is ready, and nothing replaces it: when they connect it is checked once, and with `warm_connected_tone` on it is checked again when the tone ends, so a line that becomes ready during the tone still follows it. Not ready by then (not yet written, or its voice failed): only the tone plays if `warm_connected_tone` is on, otherwise nothing plays. A value outside these three is rejected. Kept when the transfer is switched to cold, and has no effect there.
        /// </summary>
        Off,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentTransferDestinationPatchWarmConnectedAnnouncementModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentTransferDestinationPatchWarmConnectedAnnouncementMode value)
        {
            return value switch
            {
                AgentTransferDestinationPatchWarmConnectedAnnouncementMode.Fixed => "fixed",
                AgentTransferDestinationPatchWarmConnectedAnnouncementMode.Generated => "generated",
                AgentTransferDestinationPatchWarmConnectedAnnouncementMode.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentTransferDestinationPatchWarmConnectedAnnouncementMode? ToEnum(string value)
        {
            return value switch
            {
                "fixed" => AgentTransferDestinationPatchWarmConnectedAnnouncementMode.Fixed,
                "generated" => AgentTransferDestinationPatchWarmConnectedAnnouncementMode.Generated,
                "off" => AgentTransferDestinationPatchWarmConnectedAnnouncementMode.Off,
                _ => null,
            };
        }
    }
}