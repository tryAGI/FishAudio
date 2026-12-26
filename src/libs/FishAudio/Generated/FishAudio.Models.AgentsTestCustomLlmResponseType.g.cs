
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestCustomLlmResponseType
    {
        /// <summary>
        ///
        /// </summary>
        ConnectionError,
        /// <summary>
        ///
        /// </summary>
        HttpError,
        /// <summary>
        ///
        /// </summary>
        InvalidResponse,
        /// <summary>
        ///
        /// </summary>
        Timeout,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsTestCustomLlmResponseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestCustomLlmResponseType value)
        {
            return value switch
            {
                AgentsTestCustomLlmResponseType.ConnectionError => "connection_error",
                AgentsTestCustomLlmResponseType.HttpError => "http_error",
                AgentsTestCustomLlmResponseType.InvalidResponse => "invalid_response",
                AgentsTestCustomLlmResponseType.Timeout => "timeout",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestCustomLlmResponseType? ToEnum(string value)
        {
            return value switch
            {
                "connection_error" => AgentsTestCustomLlmResponseType.ConnectionError,
                "http_error" => AgentsTestCustomLlmResponseType.HttpError,
                "invalid_response" => AgentsTestCustomLlmResponseType.InvalidResponse,
                "timeout" => AgentsTestCustomLlmResponseType.Timeout,
                _ => null,
            };
        }
    }
}