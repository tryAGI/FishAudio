
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAgentCampaignsContactsResponseStatus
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
    public static class GetAgentCampaignsContactsResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAgentCampaignsContactsResponseStatus value)
        {
            return value switch
            {
                GetAgentCampaignsContactsResponseStatus.Canceled => "canceled",
                GetAgentCampaignsContactsResponseStatus.DoNotCall => "do_not_call",
                GetAgentCampaignsContactsResponseStatus.InProgress => "in_progress",
                GetAgentCampaignsContactsResponseStatus.Invalid => "invalid",
                GetAgentCampaignsContactsResponseStatus.NotReached => "not_reached",
                GetAgentCampaignsContactsResponseStatus.Pending => "pending",
                GetAgentCampaignsContactsResponseStatus.Reached => "reached",
                GetAgentCampaignsContactsResponseStatus.Removed => "removed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAgentCampaignsContactsResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => GetAgentCampaignsContactsResponseStatus.Canceled,
                "do_not_call" => GetAgentCampaignsContactsResponseStatus.DoNotCall,
                "in_progress" => GetAgentCampaignsContactsResponseStatus.InProgress,
                "invalid" => GetAgentCampaignsContactsResponseStatus.Invalid,
                "not_reached" => GetAgentCampaignsContactsResponseStatus.NotReached,
                "pending" => GetAgentCampaignsContactsResponseStatus.Pending,
                "reached" => GetAgentCampaignsContactsResponseStatus.Reached,
                "removed" => GetAgentCampaignsContactsResponseStatus.Removed,
                _ => null,
            };
        }
    }
}