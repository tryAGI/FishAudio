
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: last_call
    /// </summary>
    public enum CampaignCreatePayloadVoicemailMessageOn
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
    public static class CampaignCreatePayloadVoicemailMessageOnExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignCreatePayloadVoicemailMessageOn value)
        {
            return value switch
            {
                CampaignCreatePayloadVoicemailMessageOn.EveryCall => "every_call",
                CampaignCreatePayloadVoicemailMessageOn.LastCall => "last_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignCreatePayloadVoicemailMessageOn? ToEnum(string value)
        {
            return value switch
            {
                "every_call" => CampaignCreatePayloadVoicemailMessageOn.EveryCall,
                "last_call" => CampaignCreatePayloadVoicemailMessageOn.LastCall,
                _ => null,
            };
        }
    }
}