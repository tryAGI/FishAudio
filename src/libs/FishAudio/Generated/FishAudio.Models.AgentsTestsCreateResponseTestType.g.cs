
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsCreateResponseTestType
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
    public static class AgentsTestsCreateResponseTestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsCreateResponseTestType value)
        {
            return value switch
            {
                AgentsTestsCreateResponseTestType.NextReply => "next_reply",
                AgentsTestsCreateResponseTestType.Simulation => "simulation",
                AgentsTestsCreateResponseTestType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsCreateResponseTestType? ToEnum(string value)
        {
            return value switch
            {
                "next_reply" => AgentsTestsCreateResponseTestType.NextReply,
                "simulation" => AgentsTestsCreateResponseTestType.Simulation,
                "tool" => AgentsTestsCreateResponseTestType.Tool,
                _ => null,
            };
        }
    }
}