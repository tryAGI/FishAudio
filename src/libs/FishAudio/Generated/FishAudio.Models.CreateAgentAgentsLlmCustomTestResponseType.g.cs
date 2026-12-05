
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentAgentsLlmCustomTestResponseType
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
    public static class CreateAgentAgentsLlmCustomTestResponseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentAgentsLlmCustomTestResponseType value)
        {
            return value switch
            {
                CreateAgentAgentsLlmCustomTestResponseType.ConnectionError => "connection_error",
                CreateAgentAgentsLlmCustomTestResponseType.HttpError => "http_error",
                CreateAgentAgentsLlmCustomTestResponseType.InvalidResponse => "invalid_response",
                CreateAgentAgentsLlmCustomTestResponseType.Timeout => "timeout",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentAgentsLlmCustomTestResponseType? ToEnum(string value)
        {
            return value switch
            {
                "connection_error" => CreateAgentAgentsLlmCustomTestResponseType.ConnectionError,
                "http_error" => CreateAgentAgentsLlmCustomTestResponseType.HttpError,
                "invalid_response" => CreateAgentAgentsLlmCustomTestResponseType.InvalidResponse,
                "timeout" => CreateAgentAgentsLlmCustomTestResponseType.Timeout,
                _ => null,
            };
        }
    }
}