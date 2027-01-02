
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignEntityStatus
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
    public static class CampaignEntityStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignEntityStatus value)
        {
            return value switch
            {
                CampaignEntityStatus.Completed => "completed",
                CampaignEntityStatus.Draft => "draft",
                CampaignEntityStatus.Paused => "paused",
                CampaignEntityStatus.Running => "running",
                CampaignEntityStatus.Scheduled => "scheduled",
                CampaignEntityStatus.Stopped => "stopped",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignEntityStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => CampaignEntityStatus.Completed,
                "draft" => CampaignEntityStatus.Draft,
                "paused" => CampaignEntityStatus.Paused,
                "running" => CampaignEntityStatus.Running,
                "scheduled" => CampaignEntityStatus.Scheduled,
                "stopped" => CampaignEntityStatus.Stopped,
                _ => null,
            };
        }
    }
}