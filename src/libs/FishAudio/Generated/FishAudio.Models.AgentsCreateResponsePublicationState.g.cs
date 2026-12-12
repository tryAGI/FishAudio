
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `live` once at least one version is published; `draft` agents cannot take sessions yet.
    /// </summary>
    public enum AgentsCreateResponsePublicationState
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
    public static class AgentsCreateResponsePublicationStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsCreateResponsePublicationState value)
        {
            return value switch
            {
                AgentsCreateResponsePublicationState.Draft => "draft",
                AgentsCreateResponsePublicationState.Live => "live",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsCreateResponsePublicationState? ToEnum(string value)
        {
            return value switch
            {
                "draft" => AgentsCreateResponsePublicationState.Draft,
                "live" => AgentsCreateResponsePublicationState.Live,
                _ => null,
            };
        }
    }
}