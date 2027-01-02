
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignContactEntityStatus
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
    public static class CampaignContactEntityStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignContactEntityStatus value)
        {
            return value switch
            {
                CampaignContactEntityStatus.Canceled => "canceled",
                CampaignContactEntityStatus.DoNotCall => "do_not_call",
                CampaignContactEntityStatus.InProgress => "in_progress",
                CampaignContactEntityStatus.Invalid => "invalid",
                CampaignContactEntityStatus.NotReached => "not_reached",
                CampaignContactEntityStatus.Pending => "pending",
                CampaignContactEntityStatus.Reached => "reached",
                CampaignContactEntityStatus.Removed => "removed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignContactEntityStatus? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => CampaignContactEntityStatus.Canceled,
                "do_not_call" => CampaignContactEntityStatus.DoNotCall,
                "in_progress" => CampaignContactEntityStatus.InProgress,
                "invalid" => CampaignContactEntityStatus.Invalid,
                "not_reached" => CampaignContactEntityStatus.NotReached,
                "pending" => CampaignContactEntityStatus.Pending,
                "reached" => CampaignContactEntityStatus.Reached,
                "removed" => CampaignContactEntityStatus.Removed,
                _ => null,
            };
        }
    }
}