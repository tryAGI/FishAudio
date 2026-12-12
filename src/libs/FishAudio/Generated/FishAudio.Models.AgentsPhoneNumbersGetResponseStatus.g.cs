
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersGetResponseStatus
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
    public static class AgentsPhoneNumbersGetResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersGetResponseStatus value)
        {
            return value switch
            {
                AgentsPhoneNumbersGetResponseStatus.Active => "active",
                AgentsPhoneNumbersGetResponseStatus.Error => "error",
                AgentsPhoneNumbersGetResponseStatus.Provisioning => "provisioning",
                AgentsPhoneNumbersGetResponseStatus.Released => "released",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersGetResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsPhoneNumbersGetResponseStatus.Active,
                "error" => AgentsPhoneNumbersGetResponseStatus.Error,
                "provisioning" => AgentsPhoneNumbersGetResponseStatus.Provisioning,
                "released" => AgentsPhoneNumbersGetResponseStatus.Released,
                _ => null,
            };
        }
    }
}