
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsRunsListStatus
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
    public static class AgentsTestsRunsListStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsRunsListStatus value)
        {
            return value switch
            {
                AgentsTestsRunsListStatus.Cancelled => "cancelled",
                AgentsTestsRunsListStatus.Error => "error",
                AgentsTestsRunsListStatus.Failed => "failed",
                AgentsTestsRunsListStatus.Passed => "passed",
                AgentsTestsRunsListStatus.Queued => "queued",
                AgentsTestsRunsListStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsRunsListStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => AgentsTestsRunsListStatus.Cancelled,
                "error" => AgentsTestsRunsListStatus.Error,
                "failed" => AgentsTestsRunsListStatus.Failed,
                "passed" => AgentsTestsRunsListStatus.Passed,
                "queued" => AgentsTestsRunsListStatus.Queued,
                "running" => AgentsTestsRunsListStatus.Running,
                _ => null,
            };
        }
    }
}