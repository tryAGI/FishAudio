
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsCloneResponseAvatarVariant1DiscriminatorType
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
    public static class AgentsCloneResponseAvatarVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsCloneResponseAvatarVariant1DiscriminatorType value)
        {
            return value switch
            {
                AgentsCloneResponseAvatarVariant1DiscriminatorType.Image => "image",
                AgentsCloneResponseAvatarVariant1DiscriminatorType.Orb => "orb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsCloneResponseAvatarVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => AgentsCloneResponseAvatarVariant1DiscriminatorType.Image,
                "orb" => AgentsCloneResponseAvatarVariant1DiscriminatorType.Orb,
                _ => null,
            };
        }
    }
}