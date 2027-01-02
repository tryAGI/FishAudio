
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `live` once at least one version is published; `draft` agents cannot take sessions yet.
    /// </summary>
    public enum AgentsCloneResponsePublicationState
    {
        /// <summary>
        ///
        /// </summary>
        Draft,
        /// <summary>
        ///
        /// </summary>
        Live,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsCloneResponsePublicationStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsCloneResponsePublicationState value)
        {
            return value switch
            {
                AgentsCloneResponsePublicationState.Draft => "draft",
                AgentsCloneResponsePublicationState.Live => "live",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsCloneResponsePublicationState? ToEnum(string value)
        {
            return value switch
            {
                "draft" => AgentsCloneResponsePublicationState.Draft,
                "live" => AgentsCloneResponsePublicationState.Live,
                _ => null,
            };
        }
    }
}