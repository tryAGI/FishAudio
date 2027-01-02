
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `conversation`: a person answered. `voicemail_message`: a voicemail answered and the agent left its message. `voicemail`: a voicemail answered and the agent hung up. `no_conversation`: answered with nothing to read. `in_progress`: no result yet.
    /// </summary>
    public enum CampaignCallResultCountResult
    {
        /// <summary>
        ///
        /// </summary>
        Busy,
        /// <summary>
        /// a person answered. `voicemail_message`: a voicemail answered and the agent left its message. `voicemail`: a voicemail answered and the agent hung up. `no_conversation`: answered with nothing to read. `in_progress`: no result yet.
        /// </summary>
        Conversation,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        /// a person answered. `voicemail_message`: a voicemail answered and the agent left its message. `voicemail`: a voicemail answered and the agent hung up. `no_conversation`: answered with nothing to read. `in_progress`: no result yet.
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        NoAnswer,
        /// <summary>
        /// a person answered. `voicemail_message`: a voicemail answered and the agent left its message. `voicemail`: a voicemail answered and the agent hung up. `no_conversation`: answered with nothing to read. `in_progress`: no result yet.
        /// </summary>
        NoConversation,
        /// <summary>
        /// a person answered. `voicemail_message`: a voicemail answered and the agent left its message. `voicemail`: a voicemail answered and the agent hung up. `no_conversation`: answered with nothing to read. `in_progress`: no result yet.
        /// </summary>
        Voicemail,
        /// <summary>
        /// a person answered. `voicemail_message`: a voicemail answered and the agent left its message. `voicemail`: a voicemail answered and the agent hung up. `no_conversation`: answered with nothing to read. `in_progress`: no result yet.
        /// </summary>
        VoicemailMessage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CampaignCallResultCountResultExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CampaignCallResultCountResult value)
        {
            return value switch
            {
                CampaignCallResultCountResult.Busy => "busy",
                CampaignCallResultCountResult.Conversation => "conversation",
                CampaignCallResultCountResult.Failed => "failed",
                CampaignCallResultCountResult.InProgress => "in_progress",
                CampaignCallResultCountResult.NoAnswer => "no_answer",
                CampaignCallResultCountResult.NoConversation => "no_conversation",
                CampaignCallResultCountResult.Voicemail => "voicemail",
                CampaignCallResultCountResult.VoicemailMessage => "voicemail_message",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CampaignCallResultCountResult? ToEnum(string value)
        {
            return value switch
            {
                "busy" => CampaignCallResultCountResult.Busy,
                "conversation" => CampaignCallResultCountResult.Conversation,
                "failed" => CampaignCallResultCountResult.Failed,
                "in_progress" => CampaignCallResultCountResult.InProgress,
                "no_answer" => CampaignCallResultCountResult.NoAnswer,
                "no_conversation" => CampaignCallResultCountResult.NoConversation,
                "voicemail" => CampaignCallResultCountResult.Voicemail,
                "voicemail_message" => CampaignCallResultCountResult.VoicemailMessage,
                _ => null,
            };
        }
    }
}