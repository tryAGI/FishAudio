
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: all
    /// </summary>
    public enum AgentsListPublicationState
    {
        /// <summary>
        ///
        /// </summary>
        All,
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
    public static class AgentsListPublicationStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsListPublicationState value)
        {
            return value switch
            {
                AgentsListPublicationState.All => "all",
                AgentsListPublicationState.Draft => "draft",
                AgentsListPublicationState.Live => "live",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsListPublicationState? ToEnum(string value)
        {
            return value switch
            {
                "all" => AgentsListPublicationState.All,
                "draft" => AgentsListPublicationState.Draft,
                "live" => AgentsListPublicationState.Live,
                _ => null,
            };
        }
    }
}