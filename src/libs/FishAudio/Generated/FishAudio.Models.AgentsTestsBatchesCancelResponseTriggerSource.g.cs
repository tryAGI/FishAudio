
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the batch was started: the console or the API.
    /// </summary>
    public enum AgentsTestsBatchesCancelResponseTriggerSource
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
    public static class AgentsTestsBatchesCancelResponseTriggerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsBatchesCancelResponseTriggerSource value)
        {
            return value switch
            {
                AgentsTestsBatchesCancelResponseTriggerSource.Api => "api",
                AgentsTestsBatchesCancelResponseTriggerSource.Console => "console",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsBatchesCancelResponseTriggerSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => AgentsTestsBatchesCancelResponseTriggerSource.Api,
                "console" => AgentsTestsBatchesCancelResponseTriggerSource.Console,
                _ => null,
            };
        }
    }
}