
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsGetResponseChannel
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
    public static class AgentsTestsGetResponseChannelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsGetResponseChannel value)
        {
            return value switch
            {
                AgentsTestsGetResponseChannel.PhoneInbound => "phone_inbound",
                AgentsTestsGetResponseChannel.PhoneOutbound => "phone_outbound",
                AgentsTestsGetResponseChannel.WebVoice => "web_voice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsGetResponseChannel? ToEnum(string value)
        {
            return value switch
            {
                "phone_inbound" => AgentsTestsGetResponseChannel.PhoneInbound,
                "phone_outbound" => AgentsTestsGetResponseChannel.PhoneOutbound,
                "web_voice" => AgentsTestsGetResponseChannel.WebVoice,
                _ => null,
            };
        }
    }
}