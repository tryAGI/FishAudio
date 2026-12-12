
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// running until every run has finished.
    /// </summary>
    public enum AgentsTestsBatchesUpdateResponseStatus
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
    public static class AgentsTestsBatchesUpdateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsBatchesUpdateResponseStatus value)
        {
            return value switch
            {
                AgentsTestsBatchesUpdateResponseStatus.Completed => "completed",
                AgentsTestsBatchesUpdateResponseStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsBatchesUpdateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AgentsTestsBatchesUpdateResponseStatus.Completed,
                "running" => AgentsTestsBatchesUpdateResponseStatus.Running,
                _ => null,
            };
        }
    }
}