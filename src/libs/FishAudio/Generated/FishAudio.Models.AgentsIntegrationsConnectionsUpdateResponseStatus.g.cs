
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsIntegrationsConnectionsUpdateResponseStatus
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
    public static class AgentsIntegrationsConnectionsUpdateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsIntegrationsConnectionsUpdateResponseStatus value)
        {
            return value switch
            {
                AgentsIntegrationsConnectionsUpdateResponseStatus.Active => "active",
                AgentsIntegrationsConnectionsUpdateResponseStatus.CredentialInvalid => "credential_invalid",
                AgentsIntegrationsConnectionsUpdateResponseStatus.RefreshFailed => "refresh_failed",
                AgentsIntegrationsConnectionsUpdateResponseStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsIntegrationsConnectionsUpdateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsIntegrationsConnectionsUpdateResponseStatus.Active,
                "credential_invalid" => AgentsIntegrationsConnectionsUpdateResponseStatus.CredentialInvalid,
                "refresh_failed" => AgentsIntegrationsConnectionsUpdateResponseStatus.RefreshFailed,
                "revoked" => AgentsIntegrationsConnectionsUpdateResponseStatus.Revoked,
                _ => null,
            };
        }
    }
}