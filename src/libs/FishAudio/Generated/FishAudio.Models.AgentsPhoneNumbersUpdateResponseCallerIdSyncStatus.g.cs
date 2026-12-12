
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `synced` once the carrier confirmed the policy, `pending` while it is being applied, `error` when the last attempt failed (send `retry_caller_id_sync`), `carrier_managed` for imported `sip` numbers.<br/>
    /// Default Value: carrier_managed
    /// </summary>
    public enum AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus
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
    public static class AgentsPhoneNumbersUpdateResponseCallerIdSyncStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus.CarrierManaged => "carrier_managed",
                AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus.Error => "error",
                AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus.Pending => "pending",
                AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus.Synced => "synced",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus? ToEnum(string value)
        {
            return value switch
            {
                "carrier_managed" => AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus.CarrierManaged,
                "error" => AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus.Error,
                "pending" => AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus.Pending,
                "synced" => AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus.Synced,
                _ => null,
            };
        }
    }
}