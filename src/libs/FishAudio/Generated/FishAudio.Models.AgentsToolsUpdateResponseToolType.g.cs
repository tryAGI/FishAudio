
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsUpdateResponseToolType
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
    public static class AgentsToolsUpdateResponseToolTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsUpdateResponseToolType value)
        {
            return value switch
            {
                AgentsToolsUpdateResponseToolType.Client => "client",
                AgentsToolsUpdateResponseToolType.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsUpdateResponseToolType? ToEnum(string value)
        {
            return value switch
            {
                "client" => AgentsToolsUpdateResponseToolType.Client,
                "webhook" => AgentsToolsUpdateResponseToolType.Webhook,
                _ => null,
            };
        }
    }
}