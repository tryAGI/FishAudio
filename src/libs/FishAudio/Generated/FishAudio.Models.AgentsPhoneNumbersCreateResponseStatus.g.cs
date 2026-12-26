
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersCreateResponseStatus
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
    public static class AgentsPhoneNumbersCreateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersCreateResponseStatus value)
        {
            return value switch
            {
                AgentsPhoneNumbersCreateResponseStatus.Active => "active",
                AgentsPhoneNumbersCreateResponseStatus.Error => "error",
                AgentsPhoneNumbersCreateResponseStatus.Provisioning => "provisioning",
                AgentsPhoneNumbersCreateResponseStatus.Released => "released",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersCreateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsPhoneNumbersCreateResponseStatus.Active,
                "error" => AgentsPhoneNumbersCreateResponseStatus.Error,
                "provisioning" => AgentsPhoneNumbersCreateResponseStatus.Provisioning,
                "released" => AgentsPhoneNumbersCreateResponseStatus.Released,
                _ => null,
            };
        }
    }
}