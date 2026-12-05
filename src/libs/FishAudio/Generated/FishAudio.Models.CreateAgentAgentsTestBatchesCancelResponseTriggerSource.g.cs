
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the batch was started: the console or the API.
    /// </summary>
    public enum CreateAgentAgentsTestBatchesCancelResponseTriggerSource
    {
        /// <summary>
        ///
        /// </summary>
        Api,
        /// <summary>
        /// the console or the API.
        /// </summary>
        Console,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAgentAgentsTestBatchesCancelResponseTriggerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentAgentsTestBatchesCancelResponseTriggerSource value)
        {
            return value switch
            {
                CreateAgentAgentsTestBatchesCancelResponseTriggerSource.Api => "api",
                CreateAgentAgentsTestBatchesCancelResponseTriggerSource.Console => "console",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentAgentsTestBatchesCancelResponseTriggerSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => CreateAgentAgentsTestBatchesCancelResponseTriggerSource.Api,
                "console" => CreateAgentAgentsTestBatchesCancelResponseTriggerSource.Console,
                _ => null,
            };
        }
    }
}