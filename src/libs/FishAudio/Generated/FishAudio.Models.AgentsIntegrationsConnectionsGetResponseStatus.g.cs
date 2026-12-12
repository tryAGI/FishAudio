
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsIntegrationsConnectionsGetResponseStatus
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
    public static class AgentsIntegrationsConnectionsGetResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsIntegrationsConnectionsGetResponseStatus value)
        {
            return value switch
            {
                AgentsIntegrationsConnectionsGetResponseStatus.Active => "active",
                AgentsIntegrationsConnectionsGetResponseStatus.CredentialInvalid => "credential_invalid",
                AgentsIntegrationsConnectionsGetResponseStatus.RefreshFailed => "refresh_failed",
                AgentsIntegrationsConnectionsGetResponseStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsIntegrationsConnectionsGetResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsIntegrationsConnectionsGetResponseStatus.Active,
                "credential_invalid" => AgentsIntegrationsConnectionsGetResponseStatus.CredentialInvalid,
                "refresh_failed" => AgentsIntegrationsConnectionsGetResponseStatus.RefreshFailed,
                "revoked" => AgentsIntegrationsConnectionsGetResponseStatus.Revoked,
                _ => null,
            };
        }
    }
}