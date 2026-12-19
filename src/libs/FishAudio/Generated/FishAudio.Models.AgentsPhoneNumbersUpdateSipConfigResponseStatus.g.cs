
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersUpdateSipConfigResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Provisioning,
        /// <summary>
        ///
        /// </summary>
        Released,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsPhoneNumbersUpdateSipConfigResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateSipConfigResponseStatus value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateSipConfigResponseStatus.Active => "active",
                AgentsPhoneNumbersUpdateSipConfigResponseStatus.Error => "error",
                AgentsPhoneNumbersUpdateSipConfigResponseStatus.Provisioning => "provisioning",
                AgentsPhoneNumbersUpdateSipConfigResponseStatus.Released => "released",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateSipConfigResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsPhoneNumbersUpdateSipConfigResponseStatus.Active,
                "error" => AgentsPhoneNumbersUpdateSipConfigResponseStatus.Error,
                "provisioning" => AgentsPhoneNumbersUpdateSipConfigResponseStatus.Provisioning,
                "released" => AgentsPhoneNumbersUpdateSipConfigResponseStatus.Released,
                _ => null,
            };
        }
    }
}