
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentAgentsLlmCustomTestResponseReason
    {
        /// <summary>
        ///
        /// </summary>
        AddressNotAllowed,
        /// <summary>
        ///
        /// </summary>
        ConnectionRefused,
        /// <summary>
        ///
        /// </summary>
        ConnectionReset,
        /// <summary>
        ///
        /// </summary>
        DnsFailed,
        /// <summary>
        ///
        /// </summary>
        EmptyReply,
        /// <summary>
        ///
        /// </summary>
        NotEventStream,
        /// <summary>
        ///
        /// </summary>
        Refused,
        /// <summary>
        ///
        /// </summary>
        StreamIncomplete,
        /// <summary>
        ///
        /// </summary>
        TlsFailed,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAgentAgentsLlmCustomTestResponseReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentAgentsLlmCustomTestResponseReason value)
        {
            return value switch
            {
                CreateAgentAgentsLlmCustomTestResponseReason.AddressNotAllowed => "address_not_allowed",
                CreateAgentAgentsLlmCustomTestResponseReason.ConnectionRefused => "connection_refused",
                CreateAgentAgentsLlmCustomTestResponseReason.ConnectionReset => "connection_reset",
                CreateAgentAgentsLlmCustomTestResponseReason.DnsFailed => "dns_failed",
                CreateAgentAgentsLlmCustomTestResponseReason.EmptyReply => "empty_reply",
                CreateAgentAgentsLlmCustomTestResponseReason.NotEventStream => "not_event_stream",
                CreateAgentAgentsLlmCustomTestResponseReason.Refused => "refused",
                CreateAgentAgentsLlmCustomTestResponseReason.StreamIncomplete => "stream_incomplete",
                CreateAgentAgentsLlmCustomTestResponseReason.TlsFailed => "tls_failed",
                CreateAgentAgentsLlmCustomTestResponseReason.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentAgentsLlmCustomTestResponseReason? ToEnum(string value)
        {
            return value switch
            {
                "address_not_allowed" => CreateAgentAgentsLlmCustomTestResponseReason.AddressNotAllowed,
                "connection_refused" => CreateAgentAgentsLlmCustomTestResponseReason.ConnectionRefused,
                "connection_reset" => CreateAgentAgentsLlmCustomTestResponseReason.ConnectionReset,
                "dns_failed" => CreateAgentAgentsLlmCustomTestResponseReason.DnsFailed,
                "empty_reply" => CreateAgentAgentsLlmCustomTestResponseReason.EmptyReply,
                "not_event_stream" => CreateAgentAgentsLlmCustomTestResponseReason.NotEventStream,
                "refused" => CreateAgentAgentsLlmCustomTestResponseReason.Refused,
                "stream_incomplete" => CreateAgentAgentsLlmCustomTestResponseReason.StreamIncomplete,
                "tls_failed" => CreateAgentAgentsLlmCustomTestResponseReason.TlsFailed,
                "unknown" => CreateAgentAgentsLlmCustomTestResponseReason.Unknown,
                _ => null,
            };
        }
    }
}