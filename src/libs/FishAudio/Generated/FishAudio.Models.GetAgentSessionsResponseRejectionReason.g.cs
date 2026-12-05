
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAgentSessionsResponseRejectionReason
    {
        /// <summary>
        ///
        /// </summary>
        AgentNotPublished,
        /// <summary>
        ///
        /// </summary>
        ConcurrencyLimitExceeded,
        /// <summary>
        ///
        /// </summary>
        MissingDynamicVariables,
        /// <summary>
        ///
        /// </summary>
        NumberNotActive,
        /// <summary>
        ///
        /// </summary>
        NumberUnassigned,
        /// <summary>
        ///
        /// </summary>
        OutOfCredit,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAgentSessionsResponseRejectionReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAgentSessionsResponseRejectionReason value)
        {
            return value switch
            {
                GetAgentSessionsResponseRejectionReason.AgentNotPublished => "agent_not_published",
                GetAgentSessionsResponseRejectionReason.ConcurrencyLimitExceeded => "concurrency_limit_exceeded",
                GetAgentSessionsResponseRejectionReason.MissingDynamicVariables => "missing_dynamic_variables",
                GetAgentSessionsResponseRejectionReason.NumberNotActive => "number_not_active",
                GetAgentSessionsResponseRejectionReason.NumberUnassigned => "number_unassigned",
                GetAgentSessionsResponseRejectionReason.OutOfCredit => "out_of_credit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAgentSessionsResponseRejectionReason? ToEnum(string value)
        {
            return value switch
            {
                "agent_not_published" => GetAgentSessionsResponseRejectionReason.AgentNotPublished,
                "concurrency_limit_exceeded" => GetAgentSessionsResponseRejectionReason.ConcurrencyLimitExceeded,
                "missing_dynamic_variables" => GetAgentSessionsResponseRejectionReason.MissingDynamicVariables,
                "number_not_active" => GetAgentSessionsResponseRejectionReason.NumberNotActive,
                "number_unassigned" => GetAgentSessionsResponseRejectionReason.NumberUnassigned,
                "out_of_credit" => GetAgentSessionsResponseRejectionReason.OutOfCredit,
                _ => null,
            };
        }
    }
}