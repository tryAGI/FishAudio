
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsGetResponseDialStatus
    {
        /// <summary>
        ///
        /// </summary>
        Answered,
        /// <summary>
        ///
        /// </summary>
        Busy,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        NoAnswer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsGetResponseDialStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetResponseDialStatus value)
        {
            return value switch
            {
                AgentsSessionsGetResponseDialStatus.Answered => "answered",
                AgentsSessionsGetResponseDialStatus.Busy => "busy",
                AgentsSessionsGetResponseDialStatus.Failed => "failed",
                AgentsSessionsGetResponseDialStatus.NoAnswer => "no_answer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetResponseDialStatus? ToEnum(string value)
        {
            return value switch
            {
                "answered" => AgentsSessionsGetResponseDialStatus.Answered,
                "busy" => AgentsSessionsGetResponseDialStatus.Busy,
                "failed" => AgentsSessionsGetResponseDialStatus.Failed,
                "no_answer" => AgentsSessionsGetResponseDialStatus.NoAnswer,
                _ => null,
            };
        }
    }
}