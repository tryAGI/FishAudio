
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsTestsCreateResponseChannel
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
    public static class AgentsTestsCreateResponseChannelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsTestsCreateResponseChannel value)
        {
            return value switch
            {
                AgentsTestsCreateResponseChannel.PhoneInbound => "phone_inbound",
                AgentsTestsCreateResponseChannel.PhoneOutbound => "phone_outbound",
                AgentsTestsCreateResponseChannel.WebVoice => "web_voice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsTestsCreateResponseChannel? ToEnum(string value)
        {
            return value switch
            {
                "phone_inbound" => AgentsTestsCreateResponseChannel.PhoneInbound,
                "phone_outbound" => AgentsTestsCreateResponseChannel.PhoneOutbound,
                "web_voice" => AgentsTestsCreateResponseChannel.WebVoice,
                _ => null,
            };
        }
    }
}