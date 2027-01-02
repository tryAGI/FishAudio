
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsGetResponseItemDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Message,
        /// <summary>
        ///
        /// </summary>
        ToolCall,
        /// <summary>
        ///
        /// </summary>
        ToolResult,
        /// <summary>
        ///
        /// </summary>
        Transfer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsGetResponseItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetResponseItemDiscriminatorType value)
        {
            return value switch
            {
                AgentsSessionsGetResponseItemDiscriminatorType.Message => "message",
                AgentsSessionsGetResponseItemDiscriminatorType.ToolCall => "tool_call",
                AgentsSessionsGetResponseItemDiscriminatorType.ToolResult => "tool_result",
                AgentsSessionsGetResponseItemDiscriminatorType.Transfer => "transfer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetResponseItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "message" => AgentsSessionsGetResponseItemDiscriminatorType.Message,
                "tool_call" => AgentsSessionsGetResponseItemDiscriminatorType.ToolCall,
                "tool_result" => AgentsSessionsGetResponseItemDiscriminatorType.ToolResult,
                "transfer" => AgentsSessionsGetResponseItemDiscriminatorType.Transfer,
                _ => null,
            };
        }
    }
}