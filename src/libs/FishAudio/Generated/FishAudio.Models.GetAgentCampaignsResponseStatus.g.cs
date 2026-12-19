
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAgentCampaignsResponseStatus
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
    public static class GetAgentCampaignsResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAgentCampaignsResponseStatus value)
        {
            return value switch
            {
                GetAgentCampaignsResponseStatus.Completed => "completed",
                GetAgentCampaignsResponseStatus.Draft => "draft",
                GetAgentCampaignsResponseStatus.Paused => "paused",
                GetAgentCampaignsResponseStatus.Running => "running",
                GetAgentCampaignsResponseStatus.Scheduled => "scheduled",
                GetAgentCampaignsResponseStatus.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAgentCampaignsResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => GetAgentCampaignsResponseStatus.Completed,
                "draft" => GetAgentCampaignsResponseStatus.Draft,
                "paused" => GetAgentCampaignsResponseStatus.Paused,
                "running" => GetAgentCampaignsResponseStatus.Running,
                "scheduled" => GetAgentCampaignsResponseStatus.Scheduled,
                "stopped" => GetAgentCampaignsResponseStatus.Stopped,
                _ => null,
            };
        }
    }
}