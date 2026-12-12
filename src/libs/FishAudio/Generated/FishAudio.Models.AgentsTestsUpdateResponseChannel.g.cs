
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsUpdateResponseChannel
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
    public static class AgentsTestsUpdateResponseChannelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsUpdateResponseChannel value)
        {
            return value switch
            {
                AgentsTestsUpdateResponseChannel.PhoneInbound => "phone_inbound",
                AgentsTestsUpdateResponseChannel.PhoneOutbound => "phone_outbound",
                AgentsTestsUpdateResponseChannel.WebVoice => "web_voice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsUpdateResponseChannel? ToEnum(string value)
        {
            return value switch
            {
                "phone_inbound" => AgentsTestsUpdateResponseChannel.PhoneInbound,
                "phone_outbound" => AgentsTestsUpdateResponseChannel.PhoneOutbound,
                "web_voice" => AgentsTestsUpdateResponseChannel.WebVoice,
                _ => null,
            };
        }
    }
}