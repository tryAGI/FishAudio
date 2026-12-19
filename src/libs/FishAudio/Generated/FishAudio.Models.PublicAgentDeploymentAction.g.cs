
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `publish`: a published draft became a new version and went live. `rollback`: the live version moved to an existing version.
    /// </summary>
    public enum PublicAgentDeploymentAction
    {
        /// <summary>
        /// a published draft became a new version and went live. `rollback`: the live version moved to an existing version.
        /// </summary>
        Publish,
        /// <summary>
        /// a published draft became a new version and went live. `rollback`: the live version moved to an existing version.
        /// </summary>
        Rollback,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicAgentDeploymentActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentDeploymentAction value)
        {
            return value switch
            {
                PublicAgentDeploymentAction.Publish => "publish",
                PublicAgentDeploymentAction.Rollback => "rollback",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentDeploymentAction? ToEnum(string value)
        {
            return value switch
            {
                "publish" => PublicAgentDeploymentAction.Publish,
                "rollback" => PublicAgentDeploymentAction.Rollback,
                _ => null,
            };
        }
    }
}