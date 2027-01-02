
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsGetResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsGetResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetResponseStatus value)
        {
            return value switch
            {
                AgentsSessionsGetResponseStatus.Active => "active",
                AgentsSessionsGetResponseStatus.Completed => "completed",
                AgentsSessionsGetResponseStatus.Failed => "failed",
                AgentsSessionsGetResponseStatus.Pending => "pending",
                AgentsSessionsGetResponseStatus.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsSessionsGetResponseStatus.Active,
                "completed" => AgentsSessionsGetResponseStatus.Completed,
                "failed" => AgentsSessionsGetResponseStatus.Failed,
                "pending" => AgentsSessionsGetResponseStatus.Pending,
                "unknown" => AgentsSessionsGetResponseStatus.Unknown,
                _ => null,
            };
        }
    }
}