
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentTestSnapshotChannel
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
    public static class PublicAgentTestSnapshotChannelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentTestSnapshotChannel value)
        {
            return value switch
            {
                PublicAgentTestSnapshotChannel.PhoneInbound => "phone_inbound",
                PublicAgentTestSnapshotChannel.PhoneOutbound => "phone_outbound",
                PublicAgentTestSnapshotChannel.WebVoice => "web_voice",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentTestSnapshotChannel? ToEnum(string value)
        {
            return value switch
            {
                "phone_inbound" => PublicAgentTestSnapshotChannel.PhoneInbound,
                "phone_outbound" => PublicAgentTestSnapshotChannel.PhoneOutbound,
                "web_voice" => PublicAgentTestSnapshotChannel.WebVoice,
                _ => null,
            };
        }
    }
}