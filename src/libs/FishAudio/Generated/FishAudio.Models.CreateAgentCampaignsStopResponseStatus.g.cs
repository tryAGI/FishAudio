
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentCampaignsStopResponseStatus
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
    public static class CreateAgentCampaignsStopResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentCampaignsStopResponseStatus value)
        {
            return value switch
            {
                CreateAgentCampaignsStopResponseStatus.Completed => "completed",
                CreateAgentCampaignsStopResponseStatus.Draft => "draft",
                CreateAgentCampaignsStopResponseStatus.Paused => "paused",
                CreateAgentCampaignsStopResponseStatus.Running => "running",
                CreateAgentCampaignsStopResponseStatus.Scheduled => "scheduled",
                CreateAgentCampaignsStopResponseStatus.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentCampaignsStopResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CreateAgentCampaignsStopResponseStatus.Completed,
                "draft" => CreateAgentCampaignsStopResponseStatus.Draft,
                "paused" => CreateAgentCampaignsStopResponseStatus.Paused,
                "running" => CreateAgentCampaignsStopResponseStatus.Running,
                "scheduled" => CreateAgentCampaignsStopResponseStatus.Scheduled,
                "stopped" => CreateAgentCampaignsStopResponseStatus.Stopped,
                _ => null,
            };
        }
    }
}