
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsGetResponseErrorHandling
    {
        /// <summary>
        ///
        /// </summary>
        Hide,
        /// <summary>
        ///
        /// </summary>
        Passthrough,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsToolsGetResponseErrorHandlingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsGetResponseErrorHandling value)
        {
            return value switch
            {
                AgentsToolsGetResponseErrorHandling.Hide => "hide",
                AgentsToolsGetResponseErrorHandling.Passthrough => "passthrough",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsGetResponseErrorHandling? ToEnum(string value)
        {
            return value switch
            {
                "hide" => AgentsToolsGetResponseErrorHandling.Hide,
                "passthrough" => AgentsToolsGetResponseErrorHandling.Passthrough,
                _ => null,
            };
        }
    }
}