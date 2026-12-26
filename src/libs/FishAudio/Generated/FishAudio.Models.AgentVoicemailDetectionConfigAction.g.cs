
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// What the agent does when the call reaches voicemail. `hang_up` (default) ends the call without leaving a message. `leave_message` waits for the greeting to finish, leaves a message and then ends the call. `message_mode` sets how the message is made.<br/>
    /// Default Value: hang_up
    /// </summary>
    public enum AgentVoicemailDetectionConfigAction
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
    public static class AgentVoicemailDetectionConfigActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentVoicemailDetectionConfigAction value)
        {
            return value switch
            {
                AgentVoicemailDetectionConfigAction.HangUp => "hang_up",
                AgentVoicemailDetectionConfigAction.LeaveMessage => "leave_message",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentVoicemailDetectionConfigAction? ToEnum(string value)
        {
            return value switch
            {
                "hang_up" => AgentVoicemailDetectionConfigAction.HangUp,
                "leave_message" => AgentVoicemailDetectionConfigAction.LeaveMessage,
                _ => null,
            };
        }
    }
}