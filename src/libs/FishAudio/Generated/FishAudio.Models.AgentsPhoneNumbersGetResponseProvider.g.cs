
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersGetResponseProvider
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
    public static class AgentsPhoneNumbersGetResponseProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersGetResponseProvider value)
        {
            return value switch
            {
                AgentsPhoneNumbersGetResponseProvider.Livekit => "livekit",
                AgentsPhoneNumbersGetResponseProvider.Sip => "sip",
                AgentsPhoneNumbersGetResponseProvider.Twilio => "twilio",
                AgentsPhoneNumbersGetResponseProvider.Whatsapp => "whatsapp",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersGetResponseProvider? ToEnum(string value)
        {
            return value switch
            {
                "livekit" => AgentsPhoneNumbersGetResponseProvider.Livekit,
                "sip" => AgentsPhoneNumbersGetResponseProvider.Sip,
                "twilio" => AgentsPhoneNumbersGetResponseProvider.Twilio,
                "whatsapp" => AgentsPhoneNumbersGetResponseProvider.Whatsapp,
                _ => null,
            };
        }
    }
}