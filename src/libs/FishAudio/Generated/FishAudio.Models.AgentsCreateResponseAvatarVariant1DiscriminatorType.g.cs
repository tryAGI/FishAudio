
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsCreateResponseAvatarVariant1DiscriminatorType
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
    public static class AgentsCreateResponseAvatarVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsCreateResponseAvatarVariant1DiscriminatorType value)
        {
            return value switch
            {
                AgentsCreateResponseAvatarVariant1DiscriminatorType.Image => "image",
                AgentsCreateResponseAvatarVariant1DiscriminatorType.Orb => "orb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsCreateResponseAvatarVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => AgentsCreateResponseAvatarVariant1DiscriminatorType.Image,
                "orb" => AgentsCreateResponseAvatarVariant1DiscriminatorType.Orb,
                _ => null,
            };
        }
    }
}