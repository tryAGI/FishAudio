
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CampaignUpdatePayloadVoicemailMessageOn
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
    public static class CampaignUpdatePayloadVoicemailMessageOnExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignUpdatePayloadVoicemailMessageOn value)
        {
            return value switch
            {
                CampaignUpdatePayloadVoicemailMessageOn.EveryCall => "every_call",
                CampaignUpdatePayloadVoicemailMessageOn.LastCall => "last_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignUpdatePayloadVoicemailMessageOn? ToEnum(string value)
        {
            return value switch
            {
                "every_call" => CampaignUpdatePayloadVoicemailMessageOn.EveryCall,
                "last_call" => CampaignUpdatePayloadVoicemailMessageOn.LastCall,
                _ => null,
            };
        }
    }
}