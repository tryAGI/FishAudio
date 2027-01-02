
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersUpdateSipConfigResponseProvider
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
    public static class AgentsPhoneNumbersUpdateSipConfigResponseProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateSipConfigResponseProvider value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateSipConfigResponseProvider.Livekit => "livekit",
                AgentsPhoneNumbersUpdateSipConfigResponseProvider.Sip => "sip",
                AgentsPhoneNumbersUpdateSipConfigResponseProvider.Twilio => "twilio",
                AgentsPhoneNumbersUpdateSipConfigResponseProvider.Whatsapp => "whatsapp",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateSipConfigResponseProvider? ToEnum(string value)
        {
            return value switch
            {
                "livekit" => AgentsPhoneNumbersUpdateSipConfigResponseProvider.Livekit,
                "sip" => AgentsPhoneNumbersUpdateSipConfigResponseProvider.Sip,
                "twilio" => AgentsPhoneNumbersUpdateSipConfigResponseProvider.Twilio,
                "whatsapp" => AgentsPhoneNumbersUpdateSipConfigResponseProvider.Whatsapp,
                _ => null,
            };
        }
    }
}