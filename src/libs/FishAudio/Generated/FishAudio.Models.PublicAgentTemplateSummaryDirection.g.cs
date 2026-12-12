
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentTemplateSummaryDirection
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
    public static class PublicAgentTemplateSummaryDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentTemplateSummaryDirection value)
        {
            return value switch
            {
                PublicAgentTemplateSummaryDirection.Inbound => "inbound",
                PublicAgentTemplateSummaryDirection.Outbound => "outbound",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentTemplateSummaryDirection? ToEnum(string value)
        {
            return value switch
            {
                "inbound" => PublicAgentTemplateSummaryDirection.Inbound,
                "outbound" => PublicAgentTemplateSummaryDirection.Outbound,
                _ => null,
            };
        }
    }
}