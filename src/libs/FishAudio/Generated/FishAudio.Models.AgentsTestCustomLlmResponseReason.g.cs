
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestCustomLlmResponseReason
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
    public static class AgentsTestCustomLlmResponseReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestCustomLlmResponseReason value)
        {
            return value switch
            {
                AgentsTestCustomLlmResponseReason.AddressNotAllowed => "address_not_allowed",
                AgentsTestCustomLlmResponseReason.ConnectionRefused => "connection_refused",
                AgentsTestCustomLlmResponseReason.ConnectionReset => "connection_reset",
                AgentsTestCustomLlmResponseReason.DnsFailed => "dns_failed",
                AgentsTestCustomLlmResponseReason.EmptyReply => "empty_reply",
                AgentsTestCustomLlmResponseReason.NotEventStream => "not_event_stream",
                AgentsTestCustomLlmResponseReason.Refused => "refused",
                AgentsTestCustomLlmResponseReason.StreamIncomplete => "stream_incomplete",
                AgentsTestCustomLlmResponseReason.TlsFailed => "tls_failed",
                AgentsTestCustomLlmResponseReason.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestCustomLlmResponseReason? ToEnum(string value)
        {
            return value switch
            {
                "address_not_allowed" => AgentsTestCustomLlmResponseReason.AddressNotAllowed,
                "connection_refused" => AgentsTestCustomLlmResponseReason.ConnectionRefused,
                "connection_reset" => AgentsTestCustomLlmResponseReason.ConnectionReset,
                "dns_failed" => AgentsTestCustomLlmResponseReason.DnsFailed,
                "empty_reply" => AgentsTestCustomLlmResponseReason.EmptyReply,
                "not_event_stream" => AgentsTestCustomLlmResponseReason.NotEventStream,
                "refused" => AgentsTestCustomLlmResponseReason.Refused,
                "stream_incomplete" => AgentsTestCustomLlmResponseReason.StreamIncomplete,
                "tls_failed" => AgentsTestCustomLlmResponseReason.TlsFailed,
                "unknown" => AgentsTestCustomLlmResponseReason.Unknown,
                _ => null,
            };
        }
    }
}