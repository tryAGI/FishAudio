
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// running until every run has finished.
    /// </summary>
    public enum AgentsTestsBatchesCreateResponseStatus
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
    public static class AgentsTestsBatchesCreateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsBatchesCreateResponseStatus value)
        {
            return value switch
            {
                AgentsTestsBatchesCreateResponseStatus.Completed => "completed",
                AgentsTestsBatchesCreateResponseStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsBatchesCreateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AgentsTestsBatchesCreateResponseStatus.Completed,
                "running" => AgentsTestsBatchesCreateResponseStatus.Running,
                _ => null,
            };
        }
    }
}