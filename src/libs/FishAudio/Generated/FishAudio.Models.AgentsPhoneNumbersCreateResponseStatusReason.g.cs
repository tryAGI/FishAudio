
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersCreateResponseStatusReason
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
    public static class AgentsPhoneNumbersCreateResponseStatusReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersCreateResponseStatusReason value)
        {
            return value switch
            {
                AgentsPhoneNumbersCreateResponseStatusReason.OutOfCredit => "out_of_credit",
                AgentsPhoneNumbersCreateResponseStatusReason.ProvisioningFailed => "provisioning_failed",
                AgentsPhoneNumbersCreateResponseStatusReason.ReleasedByCarrier => "released_by_carrier",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersCreateResponseStatusReason? ToEnum(string value)
        {
            return value switch
            {
                "out_of_credit" => AgentsPhoneNumbersCreateResponseStatusReason.OutOfCredit,
                "provisioning_failed" => AgentsPhoneNumbersCreateResponseStatusReason.ProvisioningFailed,
                "released_by_carrier" => AgentsPhoneNumbersCreateResponseStatusReason.ReleasedByCarrier,
                _ => null,
            };
        }
    }
}