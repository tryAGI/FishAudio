
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentCampaignsResumeResponseStatus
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
    public static class CreateAgentCampaignsResumeResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentCampaignsResumeResponseStatus value)
        {
            return value switch
            {
                CreateAgentCampaignsResumeResponseStatus.Completed => "completed",
                CreateAgentCampaignsResumeResponseStatus.Draft => "draft",
                CreateAgentCampaignsResumeResponseStatus.Paused => "paused",
                CreateAgentCampaignsResumeResponseStatus.Running => "running",
                CreateAgentCampaignsResumeResponseStatus.Scheduled => "scheduled",
                CreateAgentCampaignsResumeResponseStatus.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentCampaignsResumeResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CreateAgentCampaignsResumeResponseStatus.Completed,
                "draft" => CreateAgentCampaignsResumeResponseStatus.Draft,
                "paused" => CreateAgentCampaignsResumeResponseStatus.Paused,
                "running" => CreateAgentCampaignsResumeResponseStatus.Running,
                "scheduled" => CreateAgentCampaignsResumeResponseStatus.Scheduled,
                "stopped" => CreateAgentCampaignsResumeResponseStatus.Stopped,
                _ => null,
            };
        }
    }
}