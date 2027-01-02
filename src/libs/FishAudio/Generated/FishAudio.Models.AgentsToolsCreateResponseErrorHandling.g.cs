
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsCreateResponseErrorHandling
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
    public static class AgentsToolsCreateResponseErrorHandlingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsCreateResponseErrorHandling value)
        {
            return value switch
            {
                AgentsToolsCreateResponseErrorHandling.Hide => "hide",
                AgentsToolsCreateResponseErrorHandling.Passthrough => "passthrough",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsCreateResponseErrorHandling? ToEnum(string value)
        {
            return value switch
            {
                "hide" => AgentsToolsCreateResponseErrorHandling.Hide,
                "passthrough" => AgentsToolsCreateResponseErrorHandling.Passthrough,
                _ => null,
            };
        }
    }
}