
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchAgentCampaignsResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Draft,
        /// <summary>
        ///
        /// </summary>
        Paused,
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        Scheduled,
        /// <summary>
        ///
        /// </summary>
        Stopped,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchAgentCampaignsResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchAgentCampaignsResponseStatus value)
        {
            return value switch
            {
                PatchAgentCampaignsResponseStatus.Completed => "completed",
                PatchAgentCampaignsResponseStatus.Draft => "draft",
                PatchAgentCampaignsResponseStatus.Paused => "paused",
                PatchAgentCampaignsResponseStatus.Running => "running",
                PatchAgentCampaignsResponseStatus.Scheduled => "scheduled",
                PatchAgentCampaignsResponseStatus.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchAgentCampaignsResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => PatchAgentCampaignsResponseStatus.Completed,
                "draft" => PatchAgentCampaignsResponseStatus.Draft,
                "paused" => PatchAgentCampaignsResponseStatus.Paused,
                "running" => PatchAgentCampaignsResponseStatus.Running,
                "scheduled" => PatchAgentCampaignsResponseStatus.Scheduled,
                "stopped" => PatchAgentCampaignsResponseStatus.Stopped,
                _ => null,
            };
        }
    }
}