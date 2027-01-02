
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType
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
    public static class PublicAgentUpdatePayloadAvatarVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType value)
        {
            return value switch
            {
                PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType.Image => "image",
                PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType.Orb => "orb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType.Image,
                "orb" => PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType.Orb,
                _ => null,
            };
        }
    }
}