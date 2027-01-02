
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersCreateResponseProvider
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
    public static class AgentsPhoneNumbersCreateResponseProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersCreateResponseProvider value)
        {
            return value switch
            {
                AgentsPhoneNumbersCreateResponseProvider.Livekit => "livekit",
                AgentsPhoneNumbersCreateResponseProvider.Sip => "sip",
                AgentsPhoneNumbersCreateResponseProvider.Twilio => "twilio",
                AgentsPhoneNumbersCreateResponseProvider.Whatsapp => "whatsapp",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersCreateResponseProvider? ToEnum(string value)
        {
            return value switch
            {
                "livekit" => AgentsPhoneNumbersCreateResponseProvider.Livekit,
                "sip" => AgentsPhoneNumbersCreateResponseProvider.Sip,
                "twilio" => AgentsPhoneNumbersCreateResponseProvider.Twilio,
                "whatsapp" => AgentsPhoneNumbersCreateResponseProvider.Whatsapp,
                _ => null,
            };
        }
    }
}