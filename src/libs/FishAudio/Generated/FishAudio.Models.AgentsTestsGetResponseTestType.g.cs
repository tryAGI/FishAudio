
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsGetResponseTestType
    {
        /// <summary>
        ///
        /// </summary>
        NextReply,
        /// <summary>
        ///
        /// </summary>
        Simulation,
        /// <summary>
        ///
        /// </summary>
        Tool,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsTestsGetResponseTestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsGetResponseTestType value)
        {
            return value switch
            {
                AgentsTestsGetResponseTestType.NextReply => "next_reply",
                AgentsTestsGetResponseTestType.Simulation => "simulation",
                AgentsTestsGetResponseTestType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsGetResponseTestType? ToEnum(string value)
        {
            return value switch
            {
                "next_reply" => AgentsTestsGetResponseTestType.NextReply,
                "simulation" => AgentsTestsGetResponseTestType.Simulation,
                "tool" => AgentsTestsGetResponseTestType.Tool,
                _ => null,
            };
        }
    }
}