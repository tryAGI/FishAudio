
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAgentCampaignsExportStatus
    {
        /// <summary>
        ///
        /// </summary>
        Canceled,
        /// <summary>
        ///
        /// </summary>
        DoNotCall,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Invalid,
        /// <summary>
        ///
        /// </summary>
        NotReached,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Reached,
        /// <summary>
        ///
        /// </summary>
        Removed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAgentCampaignsExportStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAgentCampaignsExportStatus value)
        {
            return value switch
            {
                GetAgentCampaignsExportStatus.Canceled => "canceled",
                GetAgentCampaignsExportStatus.DoNotCall => "do_not_call",
                GetAgentCampaignsExportStatus.InProgress => "in_progress",
                GetAgentCampaignsExportStatus.Invalid => "invalid",
                GetAgentCampaignsExportStatus.NotReached => "not_reached",
                GetAgentCampaignsExportStatus.Pending => "pending",
                GetAgentCampaignsExportStatus.Reached => "reached",
                GetAgentCampaignsExportStatus.Removed => "removed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAgentCampaignsExportStatus? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => GetAgentCampaignsExportStatus.Canceled,
                "do_not_call" => GetAgentCampaignsExportStatus.DoNotCall,
                "in_progress" => GetAgentCampaignsExportStatus.InProgress,
                "invalid" => GetAgentCampaignsExportStatus.Invalid,
                "not_reached" => GetAgentCampaignsExportStatus.NotReached,
                "pending" => GetAgentCampaignsExportStatus.Pending,
                "reached" => GetAgentCampaignsExportStatus.Reached,
                "removed" => GetAgentCampaignsExportStatus.Removed,
                _ => null,
            };
        }
    }
}