
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the batch was started: the console or the API.
    /// </summary>
    public enum PatchAgentAgentsTestBatchesResponseTriggerSource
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
    public static class PatchAgentAgentsTestBatchesResponseTriggerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchAgentAgentsTestBatchesResponseTriggerSource value)
        {
            return value switch
            {
                PatchAgentAgentsTestBatchesResponseTriggerSource.Api => "api",
                PatchAgentAgentsTestBatchesResponseTriggerSource.Console => "console",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchAgentAgentsTestBatchesResponseTriggerSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => PatchAgentAgentsTestBatchesResponseTriggerSource.Api,
                "console" => PatchAgentAgentsTestBatchesResponseTriggerSource.Console,
                _ => null,
            };
        }
    }
}