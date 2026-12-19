
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentTestBatchRunChannel
    {
        /// <summary>
        ///
        /// </summary>
        PhoneInbound,
        /// <summary>
        ///
        /// </summary>
        PhoneOutbound,
        /// <summary>
        ///
        /// </summary>
        WebVoice,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicAgentTestBatchRunChannelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentTestBatchRunChannel value)
        {
            return value switch
            {
                PublicAgentTestBatchRunChannel.PhoneInbound => "phone_inbound",
                PublicAgentTestBatchRunChannel.PhoneOutbound => "phone_outbound",
                PublicAgentTestBatchRunChannel.WebVoice => "web_voice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentTestBatchRunChannel? ToEnum(string value)
        {
            return value switch
            {
                "phone_inbound" => PublicAgentTestBatchRunChannel.PhoneInbound,
                "phone_outbound" => PublicAgentTestBatchRunChannel.PhoneOutbound,
                "web_voice" => PublicAgentTestBatchRunChannel.WebVoice,
                _ => null,
            };
        }
    }
}