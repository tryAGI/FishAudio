
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersGetResponseTransferCallerId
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
    public static class AgentsPhoneNumbersGetResponseTransferCallerIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersGetResponseTransferCallerId value)
        {
            return value switch
            {
                AgentsPhoneNumbersGetResponseTransferCallerId.AgentNumber => "agent_number",
                AgentsPhoneNumbersGetResponseTransferCallerId.OriginalCaller => "original_caller",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersGetResponseTransferCallerId? ToEnum(string value)
        {
            return value switch
            {
                "agent_number" => AgentsPhoneNumbersGetResponseTransferCallerId.AgentNumber,
                "original_caller" => AgentsPhoneNumbersGetResponseTransferCallerId.OriginalCaller,
                _ => null,
            };
        }
    }
}