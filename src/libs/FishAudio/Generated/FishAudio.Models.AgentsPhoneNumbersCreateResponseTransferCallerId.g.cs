
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsPhoneNumbersCreateResponseTransferCallerId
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
    public static class AgentsPhoneNumbersCreateResponseTransferCallerIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsPhoneNumbersCreateResponseTransferCallerId value)
        {
            return value switch
            {
                AgentsPhoneNumbersCreateResponseTransferCallerId.AgentNumber => "agent_number",
                AgentsPhoneNumbersCreateResponseTransferCallerId.OriginalCaller => "original_caller",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsPhoneNumbersCreateResponseTransferCallerId? ToEnum(string value)
        {
            return value switch
            {
                "agent_number" => AgentsPhoneNumbersCreateResponseTransferCallerId.AgentNumber,
                "original_caller" => AgentsPhoneNumbersCreateResponseTransferCallerId.OriginalCaller,
                _ => null,
            };
        }
    }
}