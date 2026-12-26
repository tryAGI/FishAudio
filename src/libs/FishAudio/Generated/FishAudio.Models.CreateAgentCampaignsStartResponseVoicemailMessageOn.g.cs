
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentCampaignsStartResponseVoicemailMessageOn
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
    public static class CreateAgentCampaignsStartResponseVoicemailMessageOnExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentCampaignsStartResponseVoicemailMessageOn value)
        {
            return value switch
            {
                CreateAgentCampaignsStartResponseVoicemailMessageOn.EveryCall => "every_call",
                CreateAgentCampaignsStartResponseVoicemailMessageOn.LastCall => "last_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentCampaignsStartResponseVoicemailMessageOn? ToEnum(string value)
        {
            return value switch
            {
                "every_call" => CreateAgentCampaignsStartResponseVoicemailMessageOn.EveryCall,
                "last_call" => CreateAgentCampaignsStartResponseVoicemailMessageOn.LastCall,
                _ => null,
            };
        }
    }
}