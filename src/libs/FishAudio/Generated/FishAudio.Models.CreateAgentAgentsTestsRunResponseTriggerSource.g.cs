
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the batch was started: the console or the API.
    /// </summary>
    public enum CreateAgentAgentsTestsRunResponseTriggerSource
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
    public static class CreateAgentAgentsTestsRunResponseTriggerSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentAgentsTestsRunResponseTriggerSource value)
        {
            return value switch
            {
                CreateAgentAgentsTestsRunResponseTriggerSource.Api => "api",
                CreateAgentAgentsTestsRunResponseTriggerSource.Console => "console",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentAgentsTestsRunResponseTriggerSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => CreateAgentAgentsTestsRunResponseTriggerSource.Api,
                "console" => CreateAgentAgentsTestsRunResponseTriggerSource.Console,
                _ => null,
            };
        }
    }
}