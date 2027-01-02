
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersUpdateResponseStatusReason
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
    public static class AgentsPhoneNumbersUpdateResponseStatusReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateResponseStatusReason value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateResponseStatusReason.OutOfCredit => "out_of_credit",
                AgentsPhoneNumbersUpdateResponseStatusReason.ProvisioningFailed => "provisioning_failed",
                AgentsPhoneNumbersUpdateResponseStatusReason.ReleasedByCarrier => "released_by_carrier",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateResponseStatusReason? ToEnum(string value)
        {
            return value switch
            {
                "out_of_credit" => AgentsPhoneNumbersUpdateResponseStatusReason.OutOfCredit,
                "provisioning_failed" => AgentsPhoneNumbersUpdateResponseStatusReason.ProvisioningFailed,
                "released_by_carrier" => AgentsPhoneNumbersUpdateResponseStatusReason.ReleasedByCarrier,
                _ => null,
            };
        }
    }
}