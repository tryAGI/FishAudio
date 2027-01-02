
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentSessionSummaryEndReason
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
    public static class AgentSessionSummaryEndReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSessionSummaryEndReason value)
        {
            return value switch
            {
                AgentSessionSummaryEndReason.AgentHangup => "agent_hangup",
                AgentSessionSummaryEndReason.AgentJoinTimeout => "agent_join_timeout",
                AgentSessionSummaryEndReason.ApiHangup => "api_hangup",
                AgentSessionSummaryEndReason.CallRejected => "call_rejected",
                AgentSessionSummaryEndReason.Cancelled => "cancelled",
                AgentSessionSummaryEndReason.ConversationTimeout => "conversation_timeout",
                AgentSessionSummaryEndReason.DialFailed => "dial_failed",
                AgentSessionSummaryEndReason.Escalated => "escalated",
                AgentSessionSummaryEndReason.HeartbeatTimeout => "heartbeat_timeout",
                AgentSessionSummaryEndReason.InternalError => "internal_error",
                AgentSessionSummaryEndReason.LlmEndpointFailure => "llm_endpoint_failure",
                AgentSessionSummaryEndReason.OutOfCredit => "out_of_credit",
                AgentSessionSummaryEndReason.RoomJoinTimeout => "room_join_timeout",
                AgentSessionSummaryEndReason.SttFailure => "stt_failure",
                AgentSessionSummaryEndReason.TtsFailure => "tts_failure",
                AgentSessionSummaryEndReason.UserHangup => "user_hangup",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSessionSummaryEndReason? ToEnum(string value)
        {
            return value switch
            {
                "agent_hangup" => AgentSessionSummaryEndReason.AgentHangup,
                "agent_join_timeout" => AgentSessionSummaryEndReason.AgentJoinTimeout,
                "api_hangup" => AgentSessionSummaryEndReason.ApiHangup,
                "call_rejected" => AgentSessionSummaryEndReason.CallRejected,
                "cancelled" => AgentSessionSummaryEndReason.Cancelled,
                "conversation_timeout" => AgentSessionSummaryEndReason.ConversationTimeout,
                "dial_failed" => AgentSessionSummaryEndReason.DialFailed,
                "escalated" => AgentSessionSummaryEndReason.Escalated,
                "heartbeat_timeout" => AgentSessionSummaryEndReason.HeartbeatTimeout,
                "internal_error" => AgentSessionSummaryEndReason.InternalError,
                "llm_endpoint_failure" => AgentSessionSummaryEndReason.LlmEndpointFailure,
                "out_of_credit" => AgentSessionSummaryEndReason.OutOfCredit,
                "room_join_timeout" => AgentSessionSummaryEndReason.RoomJoinTimeout,
                "stt_failure" => AgentSessionSummaryEndReason.SttFailure,
                "tts_failure" => AgentSessionSummaryEndReason.TtsFailure,
                "user_hangup" => AgentSessionSummaryEndReason.UserHangup,
                _ => null,
            };
        }
    }
}