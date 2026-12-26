
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersGetResponseStatusReason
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
    public static class AgentsPhoneNumbersGetResponseStatusReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersGetResponseStatusReason value)
        {
            return value switch
            {
                AgentsPhoneNumbersGetResponseStatusReason.OutOfCredit => "out_of_credit",
                AgentsPhoneNumbersGetResponseStatusReason.ProvisioningFailed => "provisioning_failed",
                AgentsPhoneNumbersGetResponseStatusReason.ReleasedByCarrier => "released_by_carrier",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersGetResponseStatusReason? ToEnum(string value)
        {
            return value switch
            {
                "out_of_credit" => AgentsPhoneNumbersGetResponseStatusReason.OutOfCredit,
                "provisioning_failed" => AgentsPhoneNumbersGetResponseStatusReason.ProvisioningFailed,
                "released_by_carrier" => AgentsPhoneNumbersGetResponseStatusReason.ReleasedByCarrier,
                _ => null,
            };
        }
    }
}