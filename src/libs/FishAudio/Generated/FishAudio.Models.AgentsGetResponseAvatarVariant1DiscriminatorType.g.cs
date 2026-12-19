
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsGetResponseAvatarVariant1DiscriminatorType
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
    public static class AgentsGetResponseAvatarVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsGetResponseAvatarVariant1DiscriminatorType value)
        {
            return value switch
            {
                AgentsGetResponseAvatarVariant1DiscriminatorType.Image => "image",
                AgentsGetResponseAvatarVariant1DiscriminatorType.Orb => "orb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsGetResponseAvatarVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => AgentsGetResponseAvatarVariant1DiscriminatorType.Image,
                "orb" => AgentsGetResponseAvatarVariant1DiscriminatorType.Orb,
                _ => null,
            };
        }
    }
}