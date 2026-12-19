
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchAgentCampaignsResponseVoicemailMessageOn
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
    public static class PatchAgentCampaignsResponseVoicemailMessageOnExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchAgentCampaignsResponseVoicemailMessageOn value)
        {
            return value switch
            {
                PatchAgentCampaignsResponseVoicemailMessageOn.EveryCall => "every_call",
                PatchAgentCampaignsResponseVoicemailMessageOn.LastCall => "last_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchAgentCampaignsResponseVoicemailMessageOn? ToEnum(string value)
        {
            return value switch
            {
                "every_call" => PatchAgentCampaignsResponseVoicemailMessageOn.EveryCall,
                "last_call" => PatchAgentCampaignsResponseVoicemailMessageOn.LastCall,
                _ => null,
            };
        }
    }
}