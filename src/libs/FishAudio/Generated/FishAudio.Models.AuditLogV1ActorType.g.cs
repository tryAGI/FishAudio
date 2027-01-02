
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// user, api_key, deploy_token, service_account, system, anonymous or support.
    /// </summary>
    public enum AuditLogV1ActorType
    {
        /// <summary>
        ///
        /// </summary>
        Anonymous,
        /// <summary>
        ///
        /// </summary>
        ApiKey,
        /// <summary>
        ///
        /// </summary>
        DeployToken,
        /// <summary>
        ///
        /// </summary>
        ServiceAccount,
        /// <summary>
        ///
        /// </summary>
        Support,
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogV1ActorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogV1ActorType value)
        {
            return value switch
            {
                AuditLogV1ActorType.Anonymous => "anonymous",
                AuditLogV1ActorType.ApiKey => "api_key",
                AuditLogV1ActorType.DeployToken => "deploy_token",
                AuditLogV1ActorType.ServiceAccount => "service_account",
                AuditLogV1ActorType.Support => "support",
                AuditLogV1ActorType.System => "system",
                AuditLogV1ActorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogV1ActorType? ToEnum(string value)
        {
            return value switch
            {
                "anonymous" => AuditLogV1ActorType.Anonymous,
                "api_key" => AuditLogV1ActorType.ApiKey,
                "deploy_token" => AuditLogV1ActorType.DeployToken,
                "service_account" => AuditLogV1ActorType.ServiceAccount,
                "support" => AuditLogV1ActorType.Support,
                "system" => AuditLogV1ActorType.System,
                "user" => AuditLogV1ActorType.User,
                _ => null,
            };
        }
    }
}