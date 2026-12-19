
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsGetWidgetResponseAvatarVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Image,
        /// <summary>
        ///
        /// </summary>
        Orb,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsGetWidgetResponseAvatarVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsGetWidgetResponseAvatarVariant1DiscriminatorType value)
        {
            return value switch
            {
                AgentsGetWidgetResponseAvatarVariant1DiscriminatorType.Image => "image",
                AgentsGetWidgetResponseAvatarVariant1DiscriminatorType.Orb => "orb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsGetWidgetResponseAvatarVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => AgentsGetWidgetResponseAvatarVariant1DiscriminatorType.Image,
                "orb" => AgentsGetWidgetResponseAvatarVariant1DiscriminatorType.Orb,
                _ => null,
            };
        }
    }
}