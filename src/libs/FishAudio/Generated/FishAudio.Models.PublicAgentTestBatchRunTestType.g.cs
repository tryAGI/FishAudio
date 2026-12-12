
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentTestBatchRunTestType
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
    public static class PublicAgentTestBatchRunTestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentTestBatchRunTestType value)
        {
            return value switch
            {
                PublicAgentTestBatchRunTestType.NextReply => "next_reply",
                PublicAgentTestBatchRunTestType.Simulation => "simulation",
                PublicAgentTestBatchRunTestType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentTestBatchRunTestType? ToEnum(string value)
        {
            return value switch
            {
                "next_reply" => PublicAgentTestBatchRunTestType.NextReply,
                "simulation" => PublicAgentTestBatchRunTestType.Simulation,
                "tool" => PublicAgentTestBatchRunTestType.Tool,
                _ => null,
            };
        }
    }
}