
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: local
    /// </summary>
    public enum AgentsPhoneNumbersAvailableListNumberType
    {
        /// <summary>
        ///
        /// </summary>
        Local,
        /// <summary>
        ///
        /// </summary>
        TollFree,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsPhoneNumbersAvailableListNumberTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersAvailableListNumberType value)
        {
            return value switch
            {
                AgentsPhoneNumbersAvailableListNumberType.Local => "local",
                AgentsPhoneNumbersAvailableListNumberType.TollFree => "toll_free",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersAvailableListNumberType? ToEnum(string value)
        {
            return value switch
            {
                "local" => AgentsPhoneNumbersAvailableListNumberType.Local,
                "toll_free" => AgentsPhoneNumbersAvailableListNumberType.TollFree,
                _ => null,
            };
        }
    }
}