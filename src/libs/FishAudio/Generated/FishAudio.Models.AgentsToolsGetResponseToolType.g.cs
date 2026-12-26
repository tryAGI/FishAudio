
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsGetResponseToolType
    {
        /// <summary>
        ///
        /// </summary>
        Client,
        /// <summary>
        ///
        /// </summary>
        Webhook,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsToolsGetResponseToolTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsGetResponseToolType value)
        {
            return value switch
            {
                AgentsToolsGetResponseToolType.Client => "client",
                AgentsToolsGetResponseToolType.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsGetResponseToolType? ToEnum(string value)
        {
            return value switch
            {
                "client" => AgentsToolsGetResponseToolType.Client,
                "webhook" => AgentsToolsGetResponseToolType.Webhook,
                _ => null,
            };
        }
    }
}