
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersUpdateResponseStatus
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
    public static class AgentsPhoneNumbersUpdateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateResponseStatus value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateResponseStatus.Active => "active",
                AgentsPhoneNumbersUpdateResponseStatus.Error => "error",
                AgentsPhoneNumbersUpdateResponseStatus.Provisioning => "provisioning",
                AgentsPhoneNumbersUpdateResponseStatus.Released => "released",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsPhoneNumbersUpdateResponseStatus.Active,
                "error" => AgentsPhoneNumbersUpdateResponseStatus.Error,
                "provisioning" => AgentsPhoneNumbersUpdateResponseStatus.Provisioning,
                "released" => AgentsPhoneNumbersUpdateResponseStatus.Released,
                _ => null,
            };
        }
    }
}