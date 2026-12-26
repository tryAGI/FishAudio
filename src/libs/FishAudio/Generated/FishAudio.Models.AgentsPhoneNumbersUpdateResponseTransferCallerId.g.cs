
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersUpdateResponseTransferCallerId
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
    public static class AgentsPhoneNumbersUpdateResponseTransferCallerIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersUpdateResponseTransferCallerId value)
        {
            return value switch
            {
                AgentsPhoneNumbersUpdateResponseTransferCallerId.AgentNumber => "agent_number",
                AgentsPhoneNumbersUpdateResponseTransferCallerId.OriginalCaller => "original_caller",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersUpdateResponseTransferCallerId? ToEnum(string value)
        {
            return value switch
            {
                "agent_number" => AgentsPhoneNumbersUpdateResponseTransferCallerId.AgentNumber,
                "original_caller" => AgentsPhoneNumbersUpdateResponseTransferCallerId.OriginalCaller,
                _ => null,
            };
        }
    }
}