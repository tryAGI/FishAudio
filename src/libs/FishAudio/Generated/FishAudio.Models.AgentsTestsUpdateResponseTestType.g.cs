
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsUpdateResponseTestType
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
    public static class AgentsTestsUpdateResponseTestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsUpdateResponseTestType value)
        {
            return value switch
            {
                AgentsTestsUpdateResponseTestType.NextReply => "next_reply",
                AgentsTestsUpdateResponseTestType.Simulation => "simulation",
                AgentsTestsUpdateResponseTestType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsUpdateResponseTestType? ToEnum(string value)
        {
            return value switch
            {
                "next_reply" => AgentsTestsUpdateResponseTestType.NextReply,
                "simulation" => AgentsTestsUpdateResponseTestType.Simulation,
                "tool" => AgentsTestsUpdateResponseTestType.Tool,
                _ => null,
            };
        }
    }
}