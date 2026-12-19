
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// What happened to this session. `deleted`: the session is deleted, by this request or an earlier one. `not_found`: your team has no session with this ID. `in_progress`: the call, or the work that follows it, is still running, so the session was not deleted. Send the request again shortly. `failed`: the session could not be deleted this time and was left unchanged. Treat a value you do not know as not deleted.
    /// </summary>
    public enum AgentSessionDeleteResultOutcome
    {
        /// <summary>
        /// the session is deleted, by this request or an earlier one. `not_found`: your team has no session with this ID. `in_progress`: the call, or the work that follows it, is still running, so the session was not deleted. Send the request again shortly. `failed`: the session could not be deleted this time and was left unchanged. Treat a value you do not know as not deleted.
        /// </summary>
        Deleted,
        /// <summary>
        /// the session is deleted, by this request or an earlier one. `not_found`: your team has no session with this ID. `in_progress`: the call, or the work that follows it, is still running, so the session was not deleted. Send the request again shortly. `failed`: the session could not be deleted this time and was left unchanged. Treat a value you do not know as not deleted.
        /// </summary>
        Failed,
        /// <summary>
        /// the session is deleted, by this request or an earlier one. `not_found`: your team has no session with this ID. `in_progress`: the call, or the work that follows it, is still running, so the session was not deleted. Send the request again shortly. `failed`: the session could not be deleted this time and was left unchanged. Treat a value you do not know as not deleted.
        /// </summary>
        InProgress,
        /// <summary>
        /// the session is deleted, by this request or an earlier one. `not_found`: your team has no session with this ID. `in_progress`: the call, or the work that follows it, is still running, so the session was not deleted. Send the request again shortly. `failed`: the session could not be deleted this time and was left unchanged. Treat a value you do not know as not deleted.
        /// </summary>
        NotFound,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentSessionDeleteResultOutcomeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSessionDeleteResultOutcome value)
        {
            return value switch
            {
                AgentSessionDeleteResultOutcome.Deleted => "deleted",
                AgentSessionDeleteResultOutcome.Failed => "failed",
                AgentSessionDeleteResultOutcome.InProgress => "in_progress",
                AgentSessionDeleteResultOutcome.NotFound => "not_found",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSessionDeleteResultOutcome? ToEnum(string value)
        {
            return value switch
            {
                "deleted" => AgentSessionDeleteResultOutcome.Deleted,
                "failed" => AgentSessionDeleteResultOutcome.Failed,
                "in_progress" => AgentSessionDeleteResultOutcome.InProgress,
                "not_found" => AgentSessionDeleteResultOutcome.NotFound,
                _ => null,
            };
        }
    }
}