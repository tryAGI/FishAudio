
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `synced` once the carrier confirmed the policy, `pending` while it is being applied, `error` when the last attempt failed (send `retry_caller_id_sync`), `carrier_managed` for imported `sip` numbers.<br/>
    /// Default Value: carrier_managed
    /// </summary>
    public enum AgentsPhoneNumbersCreateResponseCallerIdSyncStatus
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
    public static class AgentsPhoneNumbersCreateResponseCallerIdSyncStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersCreateResponseCallerIdSyncStatus value)
        {
            return value switch
            {
                AgentsPhoneNumbersCreateResponseCallerIdSyncStatus.CarrierManaged => "carrier_managed",
                AgentsPhoneNumbersCreateResponseCallerIdSyncStatus.Error => "error",
                AgentsPhoneNumbersCreateResponseCallerIdSyncStatus.Pending => "pending",
                AgentsPhoneNumbersCreateResponseCallerIdSyncStatus.Synced => "synced",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersCreateResponseCallerIdSyncStatus? ToEnum(string value)
        {
            return value switch
            {
                "carrier_managed" => AgentsPhoneNumbersCreateResponseCallerIdSyncStatus.CarrierManaged,
                "error" => AgentsPhoneNumbersCreateResponseCallerIdSyncStatus.Error,
                "pending" => AgentsPhoneNumbersCreateResponseCallerIdSyncStatus.Pending,
                "synced" => AgentsPhoneNumbersCreateResponseCallerIdSyncStatus.Synced,
                _ => null,
            };
        }
    }
}