
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// How the voicemail message is made. It only matters when `action` is `leave_message`. With `generated` the agent's model writes a short message when the voicemail is recognized, and follows what the system prompt says to leave on a voicemail if it says anything. With `fixed` the agent says `message` word for word. A `fixed` mode with an empty `message` leaves a generated message. Omitted means `generated`, and a read leaves the field out at `generated`.<br/>
    /// Default Value: generated
    /// </summary>
    public enum AgentVoicemailDetectionConfigMessageMode
    {
        /// <summary>
        ///
        /// </summary>
        Fixed,
        /// <summary>
        ///
        /// </summary>
        Generated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentVoicemailDetectionConfigMessageModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentVoicemailDetectionConfigMessageMode value)
        {
            return value switch
            {
                AgentVoicemailDetectionConfigMessageMode.Fixed => "fixed",
                AgentVoicemailDetectionConfigMessageMode.Generated => "generated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentVoicemailDetectionConfigMessageMode? ToEnum(string value)
        {
            return value switch
            {
                "fixed" => AgentVoicemailDetectionConfigMessageMode.Fixed,
                "generated" => AgentVoicemailDetectionConfigMessageMode.Generated,
                _ => null,
            };
        }
    }
}