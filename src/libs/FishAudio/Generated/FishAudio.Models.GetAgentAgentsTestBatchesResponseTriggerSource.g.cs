
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the batch was started: the console or the API.
    /// </summary>
    public enum GetAgentAgentsTestBatchesResponseTriggerSource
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
    public static class GetAgentAgentsTestBatchesResponseTriggerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAgentAgentsTestBatchesResponseTriggerSource value)
        {
            return value switch
            {
                GetAgentAgentsTestBatchesResponseTriggerSource.Api => "api",
                GetAgentAgentsTestBatchesResponseTriggerSource.Console => "console",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAgentAgentsTestBatchesResponseTriggerSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => GetAgentAgentsTestBatchesResponseTriggerSource.Api,
                "console" => GetAgentAgentsTestBatchesResponseTriggerSource.Console,
                _ => null,
            };
        }
    }
}