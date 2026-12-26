
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum IntegrationProviderToolEntityRisk
    {
        /// <summary>
        ///
        /// </summary>
        Read,
        /// <summary>
        ///
        /// </summary>
        Write,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class IntegrationProviderToolEntityRiskExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IntegrationProviderToolEntityRisk value)
        {
            return value switch
            {
                IntegrationProviderToolEntityRisk.Read => "read",
                IntegrationProviderToolEntityRisk.Write => "write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IntegrationProviderToolEntityRisk? ToEnum(string value)
        {
            return value switch
            {
                "read" => IntegrationProviderToolEntityRisk.Read,
                "write" => IntegrationProviderToolEntityRisk.Write,
                _ => null,
            };
        }
    }
}