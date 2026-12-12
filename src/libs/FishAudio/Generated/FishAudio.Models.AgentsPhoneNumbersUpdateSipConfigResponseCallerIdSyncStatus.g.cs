
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `synced` once the carrier confirmed the policy, `pending` while it is being applied, `error` when the last attempt failed (send `retry_caller_id_sync`), `carrier_managed` for imported `sip` numbers.<br/>
    /// Default Value: carrier_managed
    /// </summary>
    public enum AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus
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
    public static class AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus.CarrierManaged => "carrier_managed",
                AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus.Error => "error",
                AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus.Pending => "pending",
                AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus.Synced => "synced",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus? ToEnum(string value)
        {
            return value switch
            {
                "carrier_managed" => AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus.CarrierManaged,
                "error" => AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus.Error,
                "pending" => AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus.Pending,
                "synced" => AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus.Synced,
                _ => null,
            };
        }
    }
}