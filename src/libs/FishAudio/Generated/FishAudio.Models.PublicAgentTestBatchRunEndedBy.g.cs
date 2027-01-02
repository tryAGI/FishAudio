
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum PublicAgentTestBatchRunEndedBy
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        MaxTurns,
        /// <summary>
        ///
        /// </summary>
        Timeout,
        /// <summary>
        ///
        /// </summary>
        Transfer,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicAgentTestBatchRunEndedByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicAgentTestBatchRunEndedBy value)
        {
            return value switch
            {
                PublicAgentTestBatchRunEndedBy.Agent => "agent",
                PublicAgentTestBatchRunEndedBy.Error => "error",
                PublicAgentTestBatchRunEndedBy.MaxTurns => "max_turns",
                PublicAgentTestBatchRunEndedBy.Timeout => "timeout",
                PublicAgentTestBatchRunEndedBy.Transfer => "transfer",
                PublicAgentTestBatchRunEndedBy.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicAgentTestBatchRunEndedBy? ToEnum(string value)
        {
            return value switch
            {
                "agent" => PublicAgentTestBatchRunEndedBy.Agent,
                "error" => PublicAgentTestBatchRunEndedBy.Error,
                "max_turns" => PublicAgentTestBatchRunEndedBy.MaxTurns,
                "timeout" => PublicAgentTestBatchRunEndedBy.Timeout,
                "transfer" => PublicAgentTestBatchRunEndedBy.Transfer,
                "user" => PublicAgentTestBatchRunEndedBy.User,
                _ => null,
            };
        }
    }
}