
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentVoicemailDetectionPatchAction
    {
        /// <summary>
        ///
        /// </summary>
        HangUp,
        /// <summary>
        ///
        /// </summary>
        LeaveMessage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentVoicemailDetectionPatchActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentVoicemailDetectionPatchAction value)
        {
            return value switch
            {
                AgentVoicemailDetectionPatchAction.HangUp => "hang_up",
                AgentVoicemailDetectionPatchAction.LeaveMessage => "leave_message",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentVoicemailDetectionPatchAction? ToEnum(string value)
        {
            return value switch
            {
                "hang_up" => AgentVoicemailDetectionPatchAction.HangUp,
                "leave_message" => AgentVoicemailDetectionPatchAction.LeaveMessage,
                _ => null,
            };
        }
    }
}