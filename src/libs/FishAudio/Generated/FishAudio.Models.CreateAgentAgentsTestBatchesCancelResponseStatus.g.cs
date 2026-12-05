
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// running until every run has finished.
    /// </summary>
    public enum CreateAgentAgentsTestBatchesCancelResponseStatus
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
    public static class CreateAgentAgentsTestBatchesCancelResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentAgentsTestBatchesCancelResponseStatus value)
        {
            return value switch
            {
                CreateAgentAgentsTestBatchesCancelResponseStatus.Completed => "completed",
                CreateAgentAgentsTestBatchesCancelResponseStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentAgentsTestBatchesCancelResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CreateAgentAgentsTestBatchesCancelResponseStatus.Completed,
                "running" => CreateAgentAgentsTestBatchesCancelResponseStatus.Running,
                _ => null,
            };
        }
    }
}