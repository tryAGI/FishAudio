
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// invalid: the wrong shape, or refused as a session creation would refuse it. not_supported: a section a session cannot override. conflict: a deprecated field sent beside the section it belongs to. too_large: over its size limit.
    /// </summary>
    public enum AgentSessionInitWebhookIgnoredReason
    {
        /// <summary>
        /// the wrong shape, or refused as a session creation would refuse it. not_supported: a section a session cannot override. conflict: a deprecated field sent beside the section it belongs to. too_large: over its size limit.
        /// </summary>
        Conflict,
        /// <summary>
        /// the wrong shape, or refused as a session creation would refuse it. not_supported: a section a session cannot override. conflict: a deprecated field sent beside the section it belongs to. too_large: over its size limit.
        /// </summary>
        Invalid,
        /// <summary>
        /// the wrong shape, or refused as a session creation would refuse it. not_supported: a section a session cannot override. conflict: a deprecated field sent beside the section it belongs to. too_large: over its size limit.
        /// </summary>
        NotSupported,
        /// <summary>
        /// the wrong shape, or refused as a session creation would refuse it. not_supported: a section a session cannot override. conflict: a deprecated field sent beside the section it belongs to. too_large: over its size limit.
        /// </summary>
        TooLarge,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentSessionInitWebhookIgnoredReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSessionInitWebhookIgnoredReason value)
        {
            return value switch
            {
                AgentSessionInitWebhookIgnoredReason.Conflict => "conflict",
                AgentSessionInitWebhookIgnoredReason.Invalid => "invalid",
                AgentSessionInitWebhookIgnoredReason.NotSupported => "not_supported",
                AgentSessionInitWebhookIgnoredReason.TooLarge => "too_large",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSessionInitWebhookIgnoredReason? ToEnum(string value)
        {
            return value switch
            {
                "conflict" => AgentSessionInitWebhookIgnoredReason.Conflict,
                "invalid" => AgentSessionInitWebhookIgnoredReason.Invalid,
                "not_supported" => AgentSessionInitWebhookIgnoredReason.NotSupported,
                "too_large" => AgentSessionInitWebhookIgnoredReason.TooLarge,
                _ => null,
            };
        }
    }
}