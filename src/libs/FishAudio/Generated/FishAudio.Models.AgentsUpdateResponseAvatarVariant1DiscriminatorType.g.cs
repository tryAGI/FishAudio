
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsUpdateResponseAvatarVariant1DiscriminatorType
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
    public static class AgentsUpdateResponseAvatarVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsUpdateResponseAvatarVariant1DiscriminatorType value)
        {
            return value switch
            {
                AgentsUpdateResponseAvatarVariant1DiscriminatorType.Image => "image",
                AgentsUpdateResponseAvatarVariant1DiscriminatorType.Orb => "orb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsUpdateResponseAvatarVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image" => AgentsUpdateResponseAvatarVariant1DiscriminatorType.Image,
                "orb" => AgentsUpdateResponseAvatarVariant1DiscriminatorType.Orb,
                _ => null,
            };
        }
    }
}