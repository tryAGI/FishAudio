
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the batch was started: the console or the API.
    /// </summary>
    public enum AgentsTestsBatchesCreateResponseTriggerSource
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
    public static class AgentsTestsBatchesCreateResponseTriggerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsBatchesCreateResponseTriggerSource value)
        {
            return value switch
            {
                AgentsTestsBatchesCreateResponseTriggerSource.Api => "api",
                AgentsTestsBatchesCreateResponseTriggerSource.Console => "console",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsBatchesCreateResponseTriggerSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => AgentsTestsBatchesCreateResponseTriggerSource.Api,
                "console" => AgentsTestsBatchesCreateResponseTriggerSource.Console,
                _ => null,
            };
        }
    }
}