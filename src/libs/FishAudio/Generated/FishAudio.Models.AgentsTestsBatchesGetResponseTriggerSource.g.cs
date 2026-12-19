
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the batch was started: the console or the API.
    /// </summary>
    public enum AgentsTestsBatchesGetResponseTriggerSource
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
    public static class AgentsTestsBatchesGetResponseTriggerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsBatchesGetResponseTriggerSource value)
        {
            return value switch
            {
                AgentsTestsBatchesGetResponseTriggerSource.Api => "api",
                AgentsTestsBatchesGetResponseTriggerSource.Console => "console",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsBatchesGetResponseTriggerSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => AgentsTestsBatchesGetResponseTriggerSource.Api,
                "console" => AgentsTestsBatchesGetResponseTriggerSource.Console,
                _ => null,
            };
        }
    }
}