
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsRerunAnalysisResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Queued,
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        Skipped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsRerunAnalysisResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsRerunAnalysisResponseStatus value)
        {
            return value switch
            {
                AgentsSessionsRerunAnalysisResponseStatus.Completed => "completed",
                AgentsSessionsRerunAnalysisResponseStatus.Error => "error",
                AgentsSessionsRerunAnalysisResponseStatus.Queued => "queued",
                AgentsSessionsRerunAnalysisResponseStatus.Running => "running",
                AgentsSessionsRerunAnalysisResponseStatus.Skipped => "skipped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsRerunAnalysisResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AgentsSessionsRerunAnalysisResponseStatus.Completed,
                "error" => AgentsSessionsRerunAnalysisResponseStatus.Error,
                "queued" => AgentsSessionsRerunAnalysisResponseStatus.Queued,
                "running" => AgentsSessionsRerunAnalysisResponseStatus.Running,
                "skipped" => AgentsSessionsRerunAnalysisResponseStatus.Skipped,
                _ => null,
            };
        }
    }
}