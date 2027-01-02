
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsRunsListTestType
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
    public static class AgentsTestsRunsListTestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsRunsListTestType value)
        {
            return value switch
            {
                AgentsTestsRunsListTestType.NextReply => "next_reply",
                AgentsTestsRunsListTestType.Simulation => "simulation",
                AgentsTestsRunsListTestType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsRunsListTestType? ToEnum(string value)
        {
            return value switch
            {
                "next_reply" => AgentsTestsRunsListTestType.NextReply,
                "simulation" => AgentsTestsRunsListTestType.Simulation,
                "tool" => AgentsTestsRunsListTestType.Tool,
                _ => null,
            };
        }
    }
}