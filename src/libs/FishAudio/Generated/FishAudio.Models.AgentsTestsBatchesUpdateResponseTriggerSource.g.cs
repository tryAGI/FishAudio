
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the batch was started: the console or the API.
    /// </summary>
    public enum AgentsTestsBatchesUpdateResponseTriggerSource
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
    public static class AgentsTestsBatchesUpdateResponseTriggerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsBatchesUpdateResponseTriggerSource value)
        {
            return value switch
            {
                AgentsTestsBatchesUpdateResponseTriggerSource.Api => "api",
                AgentsTestsBatchesUpdateResponseTriggerSource.Console => "console",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsBatchesUpdateResponseTriggerSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => AgentsTestsBatchesUpdateResponseTriggerSource.Api,
                "console" => AgentsTestsBatchesUpdateResponseTriggerSource.Console,
                _ => null,
            };
        }
    }
}