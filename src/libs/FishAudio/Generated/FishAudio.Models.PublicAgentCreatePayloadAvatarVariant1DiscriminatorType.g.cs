
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentCreatePayloadAvatarVariant1DiscriminatorType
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
    public static class PublicAgentCreatePayloadAvatarVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentCreatePayloadAvatarVariant1DiscriminatorType value)
        {
            return value switch
            {
                PublicAgentCreatePayloadAvatarVariant1DiscriminatorType.Image => "image",
                PublicAgentCreatePayloadAvatarVariant1DiscriminatorType.Orb => "orb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentCreatePayloadAvatarVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => PublicAgentCreatePayloadAvatarVariant1DiscriminatorType.Image,
                "orb" => PublicAgentCreatePayloadAvatarVariant1DiscriminatorType.Orb,
                _ => null,
            };
        }
    }
}