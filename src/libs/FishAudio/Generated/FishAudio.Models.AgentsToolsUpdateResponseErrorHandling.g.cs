
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsUpdateResponseErrorHandling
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
    public static class AgentsToolsUpdateResponseErrorHandlingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsUpdateResponseErrorHandling value)
        {
            return value switch
            {
                AgentsToolsUpdateResponseErrorHandling.Hide => "hide",
                AgentsToolsUpdateResponseErrorHandling.Passthrough => "passthrough",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsUpdateResponseErrorHandling? ToEnum(string value)
        {
            return value switch
            {
                "hide" => AgentsToolsUpdateResponseErrorHandling.Hide,
                "passthrough" => AgentsToolsUpdateResponseErrorHandling.Passthrough,
                _ => null,
            };
        }
    }
}