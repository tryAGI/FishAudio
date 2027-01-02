
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentCampaignsResponseVoicemailMessageOn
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
    public static class CreateAgentCampaignsResponseVoicemailMessageOnExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentCampaignsResponseVoicemailMessageOn value)
        {
            return value switch
            {
                CreateAgentCampaignsResponseVoicemailMessageOn.EveryCall => "every_call",
                CreateAgentCampaignsResponseVoicemailMessageOn.LastCall => "last_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentCampaignsResponseVoicemailMessageOn? ToEnum(string value)
        {
            return value switch
            {
                "every_call" => CreateAgentCampaignsResponseVoicemailMessageOn.EveryCall,
                "last_call" => CreateAgentCampaignsResponseVoicemailMessageOn.LastCall,
                _ => null,
            };
        }
    }
}