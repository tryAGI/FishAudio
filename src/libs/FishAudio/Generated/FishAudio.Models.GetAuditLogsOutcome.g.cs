
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum GetAuditLogsOutcome
    {
        /// <summary>
        ///
        /// </summary>
        Failure,
        /// <summary>
        ///
        /// </summary>
        Success,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAuditLogsOutcomeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAuditLogsOutcome value)
        {
            return value switch
            {
                GetAuditLogsOutcome.Failure => "failure",
                GetAuditLogsOutcome.Success => "success",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAuditLogsOutcome? ToEnum(string value)
        {
            return value switch
            {
                "failure" => GetAuditLogsOutcome.Failure,
                "success" => GetAuditLogsOutcome.Success,
                _ => null,
            };
        }
    }
}