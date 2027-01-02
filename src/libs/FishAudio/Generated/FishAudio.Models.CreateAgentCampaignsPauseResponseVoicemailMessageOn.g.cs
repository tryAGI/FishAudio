
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentCampaignsPauseResponseVoicemailMessageOn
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
    public static class CreateAgentCampaignsPauseResponseVoicemailMessageOnExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentCampaignsPauseResponseVoicemailMessageOn value)
        {
            return value switch
            {
                CreateAgentCampaignsPauseResponseVoicemailMessageOn.EveryCall => "every_call",
                CreateAgentCampaignsPauseResponseVoicemailMessageOn.LastCall => "last_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentCampaignsPauseResponseVoicemailMessageOn? ToEnum(string value)
        {
            return value switch
            {
                "every_call" => CreateAgentCampaignsPauseResponseVoicemailMessageOn.EveryCall,
                "last_call" => CreateAgentCampaignsPauseResponseVoicemailMessageOn.LastCall,
                _ => null,
            };
        }
    }
}