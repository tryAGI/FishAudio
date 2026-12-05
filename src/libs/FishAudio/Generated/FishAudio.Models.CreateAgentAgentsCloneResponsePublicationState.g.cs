
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `live` once at least one version is published; `draft` agents cannot take sessions yet.
    /// </summary>
    public enum CreateAgentAgentsCloneResponsePublicationState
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
    public static class CreateAgentAgentsCloneResponsePublicationStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentAgentsCloneResponsePublicationState value)
        {
            return value switch
            {
                CreateAgentAgentsCloneResponsePublicationState.Draft => "draft",
                CreateAgentAgentsCloneResponsePublicationState.Live => "live",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentAgentsCloneResponsePublicationState? ToEnum(string value)
        {
            return value switch
            {
                "draft" => CreateAgentAgentsCloneResponsePublicationState.Draft,
                "live" => CreateAgentAgentsCloneResponsePublicationState.Live,
                _ => null,
            };
        }
    }
}