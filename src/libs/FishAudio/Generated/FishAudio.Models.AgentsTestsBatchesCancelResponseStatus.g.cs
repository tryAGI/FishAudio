
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// running until every run has finished.
    /// </summary>
    public enum AgentsTestsBatchesCancelResponseStatus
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
    public static class AgentsTestsBatchesCancelResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsBatchesCancelResponseStatus value)
        {
            return value switch
            {
                AgentsTestsBatchesCancelResponseStatus.Completed => "completed",
                AgentsTestsBatchesCancelResponseStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsBatchesCancelResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AgentsTestsBatchesCancelResponseStatus.Completed,
                "running" => AgentsTestsBatchesCancelResponseStatus.Running,
                _ => null,
            };
        }
    }
}