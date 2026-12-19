
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsListTestType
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
    public static class AgentsTestsListTestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsListTestType value)
        {
            return value switch
            {
                AgentsTestsListTestType.NextReply => "next_reply",
                AgentsTestsListTestType.Simulation => "simulation",
                AgentsTestsListTestType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsListTestType? ToEnum(string value)
        {
            return value switch
            {
                "next_reply" => AgentsTestsListTestType.NextReply,
                "simulation" => AgentsTestsListTestType.Simulation,
                "tool" => AgentsTestsListTestType.Tool,
                _ => null,
            };
        }
    }
}