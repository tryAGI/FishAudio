
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsGetResponseRejectionReason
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
    public static class AgentsSessionsGetResponseRejectionReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetResponseRejectionReason value)
        {
            return value switch
            {
                AgentsSessionsGetResponseRejectionReason.AgentNotPublished => "agent_not_published",
                AgentsSessionsGetResponseRejectionReason.ConcurrencyLimitExceeded => "concurrency_limit_exceeded",
                AgentsSessionsGetResponseRejectionReason.MissingDynamicVariables => "missing_dynamic_variables",
                AgentsSessionsGetResponseRejectionReason.NumberNotActive => "number_not_active",
                AgentsSessionsGetResponseRejectionReason.NumberUnassigned => "number_unassigned",
                AgentsSessionsGetResponseRejectionReason.OutOfCredit => "out_of_credit",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetResponseRejectionReason? ToEnum(string value)
        {
            return value switch
            {
                "agent_not_published" => AgentsSessionsGetResponseRejectionReason.AgentNotPublished,
                "concurrency_limit_exceeded" => AgentsSessionsGetResponseRejectionReason.ConcurrencyLimitExceeded,
                "missing_dynamic_variables" => AgentsSessionsGetResponseRejectionReason.MissingDynamicVariables,
                "number_not_active" => AgentsSessionsGetResponseRejectionReason.NumberNotActive,
                "number_unassigned" => AgentsSessionsGetResponseRejectionReason.NumberUnassigned,
                "out_of_credit" => AgentsSessionsGetResponseRejectionReason.OutOfCredit,
                _ => null,
            };
        }
    }
}