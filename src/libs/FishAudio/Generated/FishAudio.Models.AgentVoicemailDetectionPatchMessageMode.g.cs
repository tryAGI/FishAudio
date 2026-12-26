
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentVoicemailDetectionPatchMessageMode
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
    public static class AgentVoicemailDetectionPatchMessageModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentVoicemailDetectionPatchMessageMode value)
        {
            return value switch
            {
                AgentVoicemailDetectionPatchMessageMode.Fixed => "fixed",
                AgentVoicemailDetectionPatchMessageMode.Generated => "generated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentVoicemailDetectionPatchMessageMode? ToEnum(string value)
        {
            return value switch
            {
                "fixed" => AgentVoicemailDetectionPatchMessageMode.Fixed,
                "generated" => AgentVoicemailDetectionPatchMessageMode.Generated,
                _ => null,
            };
        }
    }
}