
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsIntegrationsConnectionsAttachResponseStatus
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
    public static class AgentsIntegrationsConnectionsAttachResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsIntegrationsConnectionsAttachResponseStatus value)
        {
            return value switch
            {
                AgentsIntegrationsConnectionsAttachResponseStatus.Active => "active",
                AgentsIntegrationsConnectionsAttachResponseStatus.CredentialInvalid => "credential_invalid",
                AgentsIntegrationsConnectionsAttachResponseStatus.RefreshFailed => "refresh_failed",
                AgentsIntegrationsConnectionsAttachResponseStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsIntegrationsConnectionsAttachResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsIntegrationsConnectionsAttachResponseStatus.Active,
                "credential_invalid" => AgentsIntegrationsConnectionsAttachResponseStatus.CredentialInvalid,
                "refresh_failed" => AgentsIntegrationsConnectionsAttachResponseStatus.RefreshFailed,
                "revoked" => AgentsIntegrationsConnectionsAttachResponseStatus.Revoked,
                _ => null,
            };
        }
    }
}