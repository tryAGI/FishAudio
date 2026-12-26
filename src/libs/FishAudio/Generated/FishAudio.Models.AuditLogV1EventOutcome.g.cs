
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AuditLogV1EventOutcome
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
    public static class AuditLogV1EventOutcomeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogV1EventOutcome value)
        {
            return value switch
            {
                AuditLogV1EventOutcome.Failure => "failure",
                AuditLogV1EventOutcome.Success => "success",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogV1EventOutcome? ToEnum(string value)
        {
            return value switch
            {
                "failure" => AuditLogV1EventOutcome.Failure,
                "success" => AuditLogV1EventOutcome.Success,
                _ => null,
            };
        }
    }
}