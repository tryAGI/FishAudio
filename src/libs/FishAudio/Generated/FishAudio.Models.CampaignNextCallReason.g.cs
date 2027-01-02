
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignNextCallReason
    {
        /// <summary>
        ///
        /// </summary>
        Callback,
        /// <summary>
        ///
        /// </summary>
        CallingHours,
        /// <summary>
        ///
        /// </summary>
        Redial,
        /// <summary>
        ///
        /// </summary>
        Scheduled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignNextCallReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignNextCallReason value)
        {
            return value switch
            {
                CampaignNextCallReason.Callback => "callback",
                CampaignNextCallReason.CallingHours => "calling_hours",
                CampaignNextCallReason.Redial => "redial",
                CampaignNextCallReason.Scheduled => "scheduled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignNextCallReason? ToEnum(string value)
        {
            return value switch
            {
                "callback" => CampaignNextCallReason.Callback,
                "calling_hours" => CampaignNextCallReason.CallingHours,
                "redial" => CampaignNextCallReason.Redial,
                "scheduled" => CampaignNextCallReason.Scheduled,
                _ => null,
            };
        }
    }
}