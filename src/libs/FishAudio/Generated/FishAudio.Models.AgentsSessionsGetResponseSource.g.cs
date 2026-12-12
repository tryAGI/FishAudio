
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsGetResponseSource
    {
        /// <summary>
        ///
        /// </summary>
        ApiKey,
        /// <summary>
        ///
        /// </summary>
        Dashboard,
        /// <summary>
        ///
        /// </summary>
        Phone,
        /// <summary>
        ///
        /// </summary>
        Public,
        /// <summary>
        ///
        /// </summary>
        Whatsapp,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsGetResponseSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetResponseSource value)
        {
            return value switch
            {
                AgentsSessionsGetResponseSource.ApiKey => "api_key",
                AgentsSessionsGetResponseSource.Dashboard => "dashboard",
                AgentsSessionsGetResponseSource.Phone => "phone",
                AgentsSessionsGetResponseSource.Public => "public",
                AgentsSessionsGetResponseSource.Whatsapp => "whatsapp",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetResponseSource? ToEnum(string value)
        {
            return value switch
            {
                "api_key" => AgentsSessionsGetResponseSource.ApiKey,
                "dashboard" => AgentsSessionsGetResponseSource.Dashboard,
                "phone" => AgentsSessionsGetResponseSource.Phone,
                "public" => AgentsSessionsGetResponseSource.Public,
                "whatsapp" => AgentsSessionsGetResponseSource.Whatsapp,
                _ => null,
            };
        }
    }
}