
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `synced` once the carrier confirmed the policy, `pending` while it is being applied, `error` when the last attempt failed (send `retry_caller_id_sync`), `carrier_managed` for imported `sip` numbers.<br/>
    /// Default Value: carrier_managed
    /// </summary>
    public enum AgentsPhoneNumbersGetResponseCallerIdSyncStatus
    {
        /// <summary>
        ///
        /// </summary>
        CarrierManaged,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Synced,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsPhoneNumbersGetResponseCallerIdSyncStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersGetResponseCallerIdSyncStatus value)
        {
            return value switch
            {
                AgentsPhoneNumbersGetResponseCallerIdSyncStatus.CarrierManaged => "carrier_managed",
                AgentsPhoneNumbersGetResponseCallerIdSyncStatus.Error => "error",
                AgentsPhoneNumbersGetResponseCallerIdSyncStatus.Pending => "pending",
                AgentsPhoneNumbersGetResponseCallerIdSyncStatus.Synced => "synced",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersGetResponseCallerIdSyncStatus? ToEnum(string value)
        {
            return value switch
            {
                "carrier_managed" => AgentsPhoneNumbersGetResponseCallerIdSyncStatus.CarrierManaged,
                "error" => AgentsPhoneNumbersGetResponseCallerIdSyncStatus.Error,
                "pending" => AgentsPhoneNumbersGetResponseCallerIdSyncStatus.Pending,
                "synced" => AgentsPhoneNumbersGetResponseCallerIdSyncStatus.Synced,
                _ => null,
            };
        }
    }
}