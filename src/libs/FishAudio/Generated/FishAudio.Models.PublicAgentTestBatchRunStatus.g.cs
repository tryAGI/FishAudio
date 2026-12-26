
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentTestBatchRunStatus
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Passed,
        /// <summary>
        ///
        /// </summary>
        Queued,
        /// <summary>
        ///
        /// </summary>
        Running,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicAgentTestBatchRunStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentTestBatchRunStatus value)
        {
            return value switch
            {
                PublicAgentTestBatchRunStatus.Cancelled => "cancelled",
                PublicAgentTestBatchRunStatus.Error => "error",
                PublicAgentTestBatchRunStatus.Failed => "failed",
                PublicAgentTestBatchRunStatus.Passed => "passed",
                PublicAgentTestBatchRunStatus.Queued => "queued",
                PublicAgentTestBatchRunStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentTestBatchRunStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => PublicAgentTestBatchRunStatus.Cancelled,
                "error" => PublicAgentTestBatchRunStatus.Error,
                "failed" => PublicAgentTestBatchRunStatus.Failed,
                "passed" => PublicAgentTestBatchRunStatus.Passed,
                "queued" => PublicAgentTestBatchRunStatus.Queued,
                "running" => PublicAgentTestBatchRunStatus.Running,
                _ => null,
            };
        }
    }
}