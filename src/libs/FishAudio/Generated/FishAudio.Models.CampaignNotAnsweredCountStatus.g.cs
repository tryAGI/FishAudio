
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignNotAnsweredCountStatus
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
    public static class CampaignNotAnsweredCountStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignNotAnsweredCountStatus value)
        {
            return value switch
            {
                CampaignNotAnsweredCountStatus.Canceled => "canceled",
                CampaignNotAnsweredCountStatus.DoNotCall => "do_not_call",
                CampaignNotAnsweredCountStatus.InProgress => "in_progress",
                CampaignNotAnsweredCountStatus.Invalid => "invalid",
                CampaignNotAnsweredCountStatus.NotReached => "not_reached",
                CampaignNotAnsweredCountStatus.Pending => "pending",
                CampaignNotAnsweredCountStatus.Reached => "reached",
                CampaignNotAnsweredCountStatus.Removed => "removed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignNotAnsweredCountStatus? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => CampaignNotAnsweredCountStatus.Canceled,
                "do_not_call" => CampaignNotAnsweredCountStatus.DoNotCall,
                "in_progress" => CampaignNotAnsweredCountStatus.InProgress,
                "invalid" => CampaignNotAnsweredCountStatus.Invalid,
                "not_reached" => CampaignNotAnsweredCountStatus.NotReached,
                "pending" => CampaignNotAnsweredCountStatus.Pending,
                "reached" => CampaignNotAnsweredCountStatus.Reached,
                "removed" => CampaignNotAnsweredCountStatus.Removed,
                _ => null,
            };
        }
    }
}