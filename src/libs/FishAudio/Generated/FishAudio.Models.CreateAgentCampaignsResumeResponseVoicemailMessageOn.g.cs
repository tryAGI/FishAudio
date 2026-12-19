
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentCampaignsResumeResponseVoicemailMessageOn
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
    public static class CreateAgentCampaignsResumeResponseVoicemailMessageOnExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentCampaignsResumeResponseVoicemailMessageOn value)
        {
            return value switch
            {
                CreateAgentCampaignsResumeResponseVoicemailMessageOn.EveryCall => "every_call",
                CreateAgentCampaignsResumeResponseVoicemailMessageOn.LastCall => "last_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentCampaignsResumeResponseVoicemailMessageOn? ToEnum(string value)
        {
            return value switch
            {
                "every_call" => CreateAgentCampaignsResumeResponseVoicemailMessageOn.EveryCall,
                "last_call" => CreateAgentCampaignsResumeResponseVoicemailMessageOn.LastCall,
                _ => null,
            };
        }
    }
}