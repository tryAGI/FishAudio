
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsIntegrationsConnectionsCreateResponseStatus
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
    public static class AgentsIntegrationsConnectionsCreateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsIntegrationsConnectionsCreateResponseStatus value)
        {
            return value switch
            {
                AgentsIntegrationsConnectionsCreateResponseStatus.Active => "active",
                AgentsIntegrationsConnectionsCreateResponseStatus.CredentialInvalid => "credential_invalid",
                AgentsIntegrationsConnectionsCreateResponseStatus.RefreshFailed => "refresh_failed",
                AgentsIntegrationsConnectionsCreateResponseStatus.Revoked => "revoked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsIntegrationsConnectionsCreateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsIntegrationsConnectionsCreateResponseStatus.Active,
                "credential_invalid" => AgentsIntegrationsConnectionsCreateResponseStatus.CredentialInvalid,
                "refresh_failed" => AgentsIntegrationsConnectionsCreateResponseStatus.RefreshFailed,
                "revoked" => AgentsIntegrationsConnectionsCreateResponseStatus.Revoked,
                _ => null,
            };
        }
    }
}