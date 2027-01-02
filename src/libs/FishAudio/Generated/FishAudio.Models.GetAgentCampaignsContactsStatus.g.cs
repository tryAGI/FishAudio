
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAgentCampaignsContactsStatus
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
    public static class GetAgentCampaignsContactsStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAgentCampaignsContactsStatus value)
        {
            return value switch
            {
                GetAgentCampaignsContactsStatus.Canceled => "canceled",
                GetAgentCampaignsContactsStatus.DoNotCall => "do_not_call",
                GetAgentCampaignsContactsStatus.InProgress => "in_progress",
                GetAgentCampaignsContactsStatus.Invalid => "invalid",
                GetAgentCampaignsContactsStatus.NotReached => "not_reached",
                GetAgentCampaignsContactsStatus.Pending => "pending",
                GetAgentCampaignsContactsStatus.Reached => "reached",
                GetAgentCampaignsContactsStatus.Removed => "removed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAgentCampaignsContactsStatus? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => GetAgentCampaignsContactsStatus.Canceled,
                "do_not_call" => GetAgentCampaignsContactsStatus.DoNotCall,
                "in_progress" => GetAgentCampaignsContactsStatus.InProgress,
                "invalid" => GetAgentCampaignsContactsStatus.Invalid,
                "not_reached" => GetAgentCampaignsContactsStatus.NotReached,
                "pending" => GetAgentCampaignsContactsStatus.Pending,
                "reached" => GetAgentCampaignsContactsStatus.Reached,
                "removed" => GetAgentCampaignsContactsStatus.Removed,
                _ => null,
            };
        }
    }
}