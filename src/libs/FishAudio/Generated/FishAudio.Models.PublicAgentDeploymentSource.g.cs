
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Where the change was made. `unknown` marks changes from before deployments were recorded.
    /// </summary>
    public enum PublicAgentDeploymentSource
    {
        /// <summary>
        ///
        /// </summary>
        Api,
        /// <summary>
        ///
        /// </summary>
        Console,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicAgentDeploymentSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentDeploymentSource value)
        {
            return value switch
            {
                PublicAgentDeploymentSource.Api => "api",
                PublicAgentDeploymentSource.Console => "console",
                PublicAgentDeploymentSource.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentDeploymentSource? ToEnum(string value)
        {
            return value switch
            {
                "api" => PublicAgentDeploymentSource.Api,
                "console" => PublicAgentDeploymentSource.Console,
                "unknown" => PublicAgentDeploymentSource.Unknown,
                _ => null,
            };
        }
    }
}