
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsCreateResponseToolType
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
    public static class AgentsToolsCreateResponseToolTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsCreateResponseToolType value)
        {
            return value switch
            {
                AgentsToolsCreateResponseToolType.Client => "client",
                AgentsToolsCreateResponseToolType.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsCreateResponseToolType? ToEnum(string value)
        {
            return value switch
            {
                "client" => AgentsToolsCreateResponseToolType.Client,
                "webhook" => AgentsToolsCreateResponseToolType.Webhook,
                _ => null,
            };
        }
    }
}