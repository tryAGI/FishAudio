
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentSessionSummaryRejectionReason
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
    public static class AgentSessionSummaryRejectionReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSessionSummaryRejectionReason value)
        {
            return value switch
            {
                AgentSessionSummaryRejectionReason.AgentNotPublished => "agent_not_published",
                AgentSessionSummaryRejectionReason.ConcurrencyLimitExceeded => "concurrency_limit_exceeded",
                AgentSessionSummaryRejectionReason.MissingDynamicVariables => "missing_dynamic_variables",
                AgentSessionSummaryRejectionReason.NumberNotActive => "number_not_active",
                AgentSessionSummaryRejectionReason.NumberUnassigned => "number_unassigned",
                AgentSessionSummaryRejectionReason.OutOfCredit => "out_of_credit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSessionSummaryRejectionReason? ToEnum(string value)
        {
            return value switch
            {
                "agent_not_published" => AgentSessionSummaryRejectionReason.AgentNotPublished,
                "concurrency_limit_exceeded" => AgentSessionSummaryRejectionReason.ConcurrencyLimitExceeded,
                "missing_dynamic_variables" => AgentSessionSummaryRejectionReason.MissingDynamicVariables,
                "number_not_active" => AgentSessionSummaryRejectionReason.NumberNotActive,
                "number_unassigned" => AgentSessionSummaryRejectionReason.NumberUnassigned,
                "out_of_credit" => AgentSessionSummaryRejectionReason.OutOfCredit,
                _ => null,
            };
        }
    }
}