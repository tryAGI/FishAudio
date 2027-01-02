
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `live` once at least one version is published; `draft` agents cannot take sessions yet.
    /// </summary>
    public enum AgentsUpdateResponsePublicationState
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
    public static class AgentsUpdateResponsePublicationStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsUpdateResponsePublicationState value)
        {
            return value switch
            {
                AgentsUpdateResponsePublicationState.Draft => "draft",
                AgentsUpdateResponsePublicationState.Live => "live",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsUpdateResponsePublicationState? ToEnum(string value)
        {
            return value switch
            {
                "draft" => AgentsUpdateResponsePublicationState.Draft,
                "live" => AgentsUpdateResponsePublicationState.Live,
                _ => null,
            };
        }
    }
}