
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateAgentAgentsCloneResponseStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Archived,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAgentAgentsCloneResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAgentAgentsCloneResponseStatus value)
        {
            return value switch
            {
                CreateAgentAgentsCloneResponseStatus.Active => "active",
                CreateAgentAgentsCloneResponseStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAgentAgentsCloneResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => CreateAgentAgentsCloneResponseStatus.Active,
                "archived" => CreateAgentAgentsCloneResponseStatus.Archived,
                _ => null,
            };
        }
    }
}