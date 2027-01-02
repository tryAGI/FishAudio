
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicIntegrationConnectionStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        CredentialInvalid,
        /// <summary>
        ///
        /// </summary>
        RefreshFailed,
        /// <summary>
        ///
        /// </summary>
        Revoked,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicIntegrationConnectionStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicIntegrationConnectionStatus value)
        {
            return value switch
            {
                PublicIntegrationConnectionStatus.Active => "active",
                PublicIntegrationConnectionStatus.CredentialInvalid => "credential_invalid",
                PublicIntegrationConnectionStatus.RefreshFailed => "refresh_failed",
                PublicIntegrationConnectionStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicIntegrationConnectionStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => PublicIntegrationConnectionStatus.Active,
                "credential_invalid" => PublicIntegrationConnectionStatus.CredentialInvalid,
                "refresh_failed" => PublicIntegrationConnectionStatus.RefreshFailed,
                "revoked" => PublicIntegrationConnectionStatus.Revoked,
                _ => null,
            };
        }
    }
}