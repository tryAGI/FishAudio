
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId
    {
        /// <summary>
        ///
        /// </summary>
        AgentNumber,
        /// <summary>
        ///
        /// </summary>
        OriginalCaller,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId.AgentNumber => "agent_number",
                AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId.OriginalCaller => "original_caller",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId? ToEnum(string value)
        {
            return value switch
            {
                "agent_number" => AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId.AgentNumber,
                "original_caller" => AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId.OriginalCaller,
                _ => null,
            };
        }
    }
}