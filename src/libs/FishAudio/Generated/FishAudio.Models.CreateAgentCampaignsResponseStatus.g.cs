
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentCampaignsResponseStatus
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
    public static class CreateAgentCampaignsResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentCampaignsResponseStatus value)
        {
            return value switch
            {
                CreateAgentCampaignsResponseStatus.Completed => "completed",
                CreateAgentCampaignsResponseStatus.Draft => "draft",
                CreateAgentCampaignsResponseStatus.Paused => "paused",
                CreateAgentCampaignsResponseStatus.Running => "running",
                CreateAgentCampaignsResponseStatus.Scheduled => "scheduled",
                CreateAgentCampaignsResponseStatus.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentCampaignsResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CreateAgentCampaignsResponseStatus.Completed,
                "draft" => CreateAgentCampaignsResponseStatus.Draft,
                "paused" => CreateAgentCampaignsResponseStatus.Paused,
                "running" => CreateAgentCampaignsResponseStatus.Running,
                "scheduled" => CreateAgentCampaignsResponseStatus.Scheduled,
                "stopped" => CreateAgentCampaignsResponseStatus.Stopped,
                _ => null,
            };
        }
    }
}