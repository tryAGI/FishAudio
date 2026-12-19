
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `live` once at least one version is published; `draft` agents cannot take sessions yet.
    /// </summary>
    public enum AgentsGetResponsePublicationState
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
    public static class AgentsGetResponsePublicationStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsGetResponsePublicationState value)
        {
            return value switch
            {
                AgentsGetResponsePublicationState.Draft => "draft",
                AgentsGetResponsePublicationState.Live => "live",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsGetResponsePublicationState? ToEnum(string value)
        {
            return value switch
            {
                "draft" => AgentsGetResponsePublicationState.Draft,
                "live" => AgentsGetResponsePublicationState.Live,
                _ => null,
            };
        }
    }
}