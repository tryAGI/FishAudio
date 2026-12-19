
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentCampaignsStartResponseStatus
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
    public static class CreateAgentCampaignsStartResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentCampaignsStartResponseStatus value)
        {
            return value switch
            {
                CreateAgentCampaignsStartResponseStatus.Completed => "completed",
                CreateAgentCampaignsStartResponseStatus.Draft => "draft",
                CreateAgentCampaignsStartResponseStatus.Paused => "paused",
                CreateAgentCampaignsStartResponseStatus.Running => "running",
                CreateAgentCampaignsStartResponseStatus.Scheduled => "scheduled",
                CreateAgentCampaignsStartResponseStatus.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentCampaignsStartResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CreateAgentCampaignsStartResponseStatus.Completed,
                "draft" => CreateAgentCampaignsStartResponseStatus.Draft,
                "paused" => CreateAgentCampaignsStartResponseStatus.Paused,
                "running" => CreateAgentCampaignsStartResponseStatus.Running,
                "scheduled" => CreateAgentCampaignsStartResponseStatus.Scheduled,
                "stopped" => CreateAgentCampaignsStartResponseStatus.Stopped,
                _ => null,
            };
        }
    }
}