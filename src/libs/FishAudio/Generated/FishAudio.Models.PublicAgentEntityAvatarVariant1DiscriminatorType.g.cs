
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentEntityAvatarVariant1DiscriminatorType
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
    public static class PublicAgentEntityAvatarVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentEntityAvatarVariant1DiscriminatorType value)
        {
            return value switch
            {
                PublicAgentEntityAvatarVariant1DiscriminatorType.Image => "image",
                PublicAgentEntityAvatarVariant1DiscriminatorType.Orb => "orb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentEntityAvatarVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => PublicAgentEntityAvatarVariant1DiscriminatorType.Image,
                "orb" => PublicAgentEntityAvatarVariant1DiscriminatorType.Orb,
                _ => null,
            };
        }
    }
}