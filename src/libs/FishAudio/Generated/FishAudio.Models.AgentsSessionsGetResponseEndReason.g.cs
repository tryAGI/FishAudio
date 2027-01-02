
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsGetResponseEndReason
    {
        /// <summary>
        ///
        /// </summary>
        AgentHangup,
        /// <summary>
        ///
        /// </summary>
        AgentJoinTimeout,
        /// <summary>
        ///
        /// </summary>
        ApiHangup,
        /// <summary>
        ///
        /// </summary>
        CallRejected,
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        ConversationTimeout,
        /// <summary>
        ///
        /// </summary>
        DialFailed,
        /// <summary>
        ///
        /// </summary>
        Escalated,
        /// <summary>
        ///
        /// </summary>
        HeartbeatTimeout,
        /// <summary>
        ///
        /// </summary>
        InternalError,
        /// <summary>
        ///
        /// </summary>
        LlmEndpointFailure,
        /// <summary>
        ///
        /// </summary>
        OutOfCredit,
        /// <summary>
        ///
        /// </summary>
        RoomJoinTimeout,
        /// <summary>
        ///
        /// </summary>
        SttFailure,
        /// <summary>
        ///
        /// </summary>
        TtsFailure,
        /// <summary>
        ///
        /// </summary>
        UserHangup,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsGetResponseEndReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetResponseEndReason value)
        {
            return value switch
            {
                AgentsSessionsGetResponseEndReason.AgentHangup => "agent_hangup",
                AgentsSessionsGetResponseEndReason.AgentJoinTimeout => "agent_join_timeout",
                AgentsSessionsGetResponseEndReason.ApiHangup => "api_hangup",
                AgentsSessionsGetResponseEndReason.CallRejected => "call_rejected",
                AgentsSessionsGetResponseEndReason.Cancelled => "cancelled",
                AgentsSessionsGetResponseEndReason.ConversationTimeout => "conversation_timeout",
                AgentsSessionsGetResponseEndReason.DialFailed => "dial_failed",
                AgentsSessionsGetResponseEndReason.Escalated => "escalated",
                AgentsSessionsGetResponseEndReason.HeartbeatTimeout => "heartbeat_timeout",
                AgentsSessionsGetResponseEndReason.InternalError => "internal_error",
                AgentsSessionsGetResponseEndReason.LlmEndpointFailure => "llm_endpoint_failure",
                AgentsSessionsGetResponseEndReason.OutOfCredit => "out_of_credit",
                AgentsSessionsGetResponseEndReason.RoomJoinTimeout => "room_join_timeout",
                AgentsSessionsGetResponseEndReason.SttFailure => "stt_failure",
                AgentsSessionsGetResponseEndReason.TtsFailure => "tts_failure",
                AgentsSessionsGetResponseEndReason.UserHangup => "user_hangup",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetResponseEndReason? ToEnum(string value)
        {
            return value switch
            {
                "agent_hangup" => AgentsSessionsGetResponseEndReason.AgentHangup,
                "agent_join_timeout" => AgentsSessionsGetResponseEndReason.AgentJoinTimeout,
                "api_hangup" => AgentsSessionsGetResponseEndReason.ApiHangup,
                "call_rejected" => AgentsSessionsGetResponseEndReason.CallRejected,
                "cancelled" => AgentsSessionsGetResponseEndReason.Cancelled,
                "conversation_timeout" => AgentsSessionsGetResponseEndReason.ConversationTimeout,
                "dial_failed" => AgentsSessionsGetResponseEndReason.DialFailed,
                "escalated" => AgentsSessionsGetResponseEndReason.Escalated,
                "heartbeat_timeout" => AgentsSessionsGetResponseEndReason.HeartbeatTimeout,
                "internal_error" => AgentsSessionsGetResponseEndReason.InternalError,
                "llm_endpoint_failure" => AgentsSessionsGetResponseEndReason.LlmEndpointFailure,
                "out_of_credit" => AgentsSessionsGetResponseEndReason.OutOfCredit,
                "room_join_timeout" => AgentsSessionsGetResponseEndReason.RoomJoinTimeout,
                "stt_failure" => AgentsSessionsGetResponseEndReason.SttFailure,
                "tts_failure" => AgentsSessionsGetResponseEndReason.TtsFailure,
                "user_hangup" => AgentsSessionsGetResponseEndReason.UserHangup,
                _ => null,
            };
        }
    }
}