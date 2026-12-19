
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentTestSnapshotTestType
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
    public static class PublicAgentTestSnapshotTestTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentTestSnapshotTestType value)
        {
            return value switch
            {
                PublicAgentTestSnapshotTestType.NextReply => "next_reply",
                PublicAgentTestSnapshotTestType.Simulation => "simulation",
                PublicAgentTestSnapshotTestType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentTestSnapshotTestType? ToEnum(string value)
        {
            return value switch
            {
                "next_reply" => PublicAgentTestSnapshotTestType.NextReply,
                "simulation" => PublicAgentTestSnapshotTestType.Simulation,
                "tool" => PublicAgentTestSnapshotTestType.Tool,
                _ => null,
            };
        }
    }
}