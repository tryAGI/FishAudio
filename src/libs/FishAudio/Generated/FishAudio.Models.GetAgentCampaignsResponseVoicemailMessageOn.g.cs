
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAgentCampaignsResponseVoicemailMessageOn
    {
        /// <summary>
        ///
        /// </summary>
        EveryCall,
        /// <summary>
        ///
        /// </summary>
        LastCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAgentCampaignsResponseVoicemailMessageOnExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAgentCampaignsResponseVoicemailMessageOn value)
        {
            return value switch
            {
                GetAgentCampaignsResponseVoicemailMessageOn.EveryCall => "every_call",
                GetAgentCampaignsResponseVoicemailMessageOn.LastCall => "last_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAgentCampaignsResponseVoicemailMessageOn? ToEnum(string value)
        {
            return value switch
            {
                "every_call" => GetAgentCampaignsResponseVoicemailMessageOn.EveryCall,
                "last_call" => GetAgentCampaignsResponseVoicemailMessageOn.LastCall,
                _ => null,
            };
        }
    }
}