
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// running until every run has finished.
    /// </summary>
    public enum PatchAgentAgentsTestBatchesResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Running,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchAgentAgentsTestBatchesResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchAgentAgentsTestBatchesResponseStatus value)
        {
            return value switch
            {
                PatchAgentAgentsTestBatchesResponseStatus.Completed => "completed",
                PatchAgentAgentsTestBatchesResponseStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchAgentAgentsTestBatchesResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => PatchAgentAgentsTestBatchesResponseStatus.Completed,
                "running" => PatchAgentAgentsTestBatchesResponseStatus.Running,
                _ => null,
            };
        }
    }
}