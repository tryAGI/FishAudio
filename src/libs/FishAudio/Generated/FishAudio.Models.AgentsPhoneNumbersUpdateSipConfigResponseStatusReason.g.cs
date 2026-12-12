
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersUpdateSipConfigResponseStatusReason
    {
        /// <summary>
        ///
        /// </summary>
        OutOfCredit,
        /// <summary>
        ///
        /// </summary>
        ProvisioningFailed,
        /// <summary>
        ///
        /// </summary>
        ReleasedByCarrier,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsPhoneNumbersUpdateSipConfigResponseStatusReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateSipConfigResponseStatusReason value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateSipConfigResponseStatusReason.OutOfCredit => "out_of_credit",
                AgentsPhoneNumbersUpdateSipConfigResponseStatusReason.ProvisioningFailed => "provisioning_failed",
                AgentsPhoneNumbersUpdateSipConfigResponseStatusReason.ReleasedByCarrier => "released_by_carrier",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateSipConfigResponseStatusReason? ToEnum(string value)
        {
            return value switch
            {
                "out_of_credit" => AgentsPhoneNumbersUpdateSipConfigResponseStatusReason.OutOfCredit,
                "provisioning_failed" => AgentsPhoneNumbersUpdateSipConfigResponseStatusReason.ProvisioningFailed,
                "released_by_carrier" => AgentsPhoneNumbersUpdateSipConfigResponseStatusReason.ReleasedByCarrier,
                _ => null,
            };
        }
    }
}