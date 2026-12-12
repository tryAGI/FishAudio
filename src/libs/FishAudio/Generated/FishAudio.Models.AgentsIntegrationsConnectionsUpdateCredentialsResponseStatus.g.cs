
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus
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
    public static class AgentsIntegrationsConnectionsUpdateCredentialsResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus value)
        {
            return value switch
            {
                AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus.Active => "active",
                AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus.CredentialInvalid => "credential_invalid",
                AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus.RefreshFailed => "refresh_failed",
                AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus.Active,
                "credential_invalid" => AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus.CredentialInvalid,
                "refresh_failed" => AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus.RefreshFailed,
                "revoked" => AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus.Revoked,
                _ => null,
            };
        }
    }
}