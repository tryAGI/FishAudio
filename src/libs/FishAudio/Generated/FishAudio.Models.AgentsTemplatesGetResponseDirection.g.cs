
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTemplatesGetResponseDirection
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
    public static class AgentsTemplatesGetResponseDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTemplatesGetResponseDirection value)
        {
            return value switch
            {
                AgentsTemplatesGetResponseDirection.Inbound => "inbound",
                AgentsTemplatesGetResponseDirection.Outbound => "outbound",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTemplatesGetResponseDirection? ToEnum(string value)
        {
            return value switch
            {
                "inbound" => AgentsTemplatesGetResponseDirection.Inbound,
                "outbound" => AgentsTemplatesGetResponseDirection.Outbound,
                _ => null,
            };
        }
    }
}