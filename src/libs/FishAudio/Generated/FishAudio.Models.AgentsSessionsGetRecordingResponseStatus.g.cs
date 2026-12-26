
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsGetRecordingResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Complete,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Processing,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsGetRecordingResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetRecordingResponseStatus value)
        {
            return value switch
            {
                AgentsSessionsGetRecordingResponseStatus.Complete => "complete",
                AgentsSessionsGetRecordingResponseStatus.Failed => "failed",
                AgentsSessionsGetRecordingResponseStatus.Processing => "processing",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetRecordingResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "complete" => AgentsSessionsGetRecordingResponseStatus.Complete,
                "failed" => AgentsSessionsGetRecordingResponseStatus.Failed,
                "processing" => AgentsSessionsGetRecordingResponseStatus.Processing,
                _ => null,
            };
        }
    }
}