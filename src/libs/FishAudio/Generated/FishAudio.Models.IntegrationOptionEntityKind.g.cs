
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum IntegrationOptionEntityKind
    {
        /// <summary>
        ///
        /// </summary>
        Boolean,
        /// <summary>
        ///
        /// </summary>
        Choice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class IntegrationOptionEntityKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IntegrationOptionEntityKind value)
        {
            return value switch
            {
                IntegrationOptionEntityKind.Boolean => "boolean",
                IntegrationOptionEntityKind.Choice => "choice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IntegrationOptionEntityKind? ToEnum(string value)
        {
            return value switch
            {
                "boolean" => IntegrationOptionEntityKind.Boolean,
                "choice" => IntegrationOptionEntityKind.Choice,
                _ => null,
            };
        }
    }
}