
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersUpdateResponseProvider
    {
        /// <summary>
        ///
        /// </summary>
        Livekit,
        /// <summary>
        ///
        /// </summary>
        Sip,
        /// <summary>
        ///
        /// </summary>
        Twilio,
        /// <summary>
        ///
        /// </summary>
        Whatsapp,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsPhoneNumbersUpdateResponseProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateResponseProvider value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateResponseProvider.Livekit => "livekit",
                AgentsPhoneNumbersUpdateResponseProvider.Sip => "sip",
                AgentsPhoneNumbersUpdateResponseProvider.Twilio => "twilio",
                AgentsPhoneNumbersUpdateResponseProvider.Whatsapp => "whatsapp",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateResponseProvider? ToEnum(string value)
        {
            return value switch
            {
                "livekit" => AgentsPhoneNumbersUpdateResponseProvider.Livekit,
                "sip" => AgentsPhoneNumbersUpdateResponseProvider.Sip,
                "twilio" => AgentsPhoneNumbersUpdateResponseProvider.Twilio,
                "whatsapp" => AgentsPhoneNumbersUpdateResponseProvider.Whatsapp,
                _ => null,
            };
        }
    }
}