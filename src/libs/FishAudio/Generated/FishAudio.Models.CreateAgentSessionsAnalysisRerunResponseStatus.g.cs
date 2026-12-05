
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentSessionsAnalysisRerunResponseStatus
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
    public static class CreateAgentSessionsAnalysisRerunResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentSessionsAnalysisRerunResponseStatus value)
        {
            return value switch
            {
                CreateAgentSessionsAnalysisRerunResponseStatus.Completed => "completed",
                CreateAgentSessionsAnalysisRerunResponseStatus.Error => "error",
                CreateAgentSessionsAnalysisRerunResponseStatus.Queued => "queued",
                CreateAgentSessionsAnalysisRerunResponseStatus.Running => "running",
                CreateAgentSessionsAnalysisRerunResponseStatus.Skipped => "skipped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentSessionsAnalysisRerunResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CreateAgentSessionsAnalysisRerunResponseStatus.Completed,
                "error" => CreateAgentSessionsAnalysisRerunResponseStatus.Error,
                "queued" => CreateAgentSessionsAnalysisRerunResponseStatus.Queued,
                "running" => CreateAgentSessionsAnalysisRerunResponseStatus.Running,
                "skipped" => CreateAgentSessionsAnalysisRerunResponseStatus.Skipped,
                _ => null,
            };
        }
    }
}