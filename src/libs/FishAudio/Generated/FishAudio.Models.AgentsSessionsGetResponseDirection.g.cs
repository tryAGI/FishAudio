
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: inbound
    /// </summary>
    public enum AgentsSessionsGetResponseDirection
    {
        /// <summary>
        ///
        /// </summary>
        Inbound,
        /// <summary>
        ///
        /// </summary>
        Outbound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsGetResponseDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetResponseDirection value)
        {
            return value switch
            {
                AgentsSessionsGetResponseDirection.Inbound => "inbound",
                AgentsSessionsGetResponseDirection.Outbound => "outbound",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetResponseDirection? ToEnum(string value)
        {
            return value switch
            {
                "inbound" => AgentsSessionsGetResponseDirection.Inbound,
                "outbound" => AgentsSessionsGetResponseDirection.Outbound,
                _ => null,
            };
        }
    }
}