
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// running until every run has finished.
    /// </summary>
    public enum AgentsTestsBatchesGetResponseStatus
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
    public static class AgentsTestsBatchesGetResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsBatchesGetResponseStatus value)
        {
            return value switch
            {
                AgentsTestsBatchesGetResponseStatus.Completed => "completed",
                AgentsTestsBatchesGetResponseStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsBatchesGetResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AgentsTestsBatchesGetResponseStatus.Completed,
                "running" => AgentsTestsBatchesGetResponseStatus.Running,
                _ => null,
            };
        }
    }
}