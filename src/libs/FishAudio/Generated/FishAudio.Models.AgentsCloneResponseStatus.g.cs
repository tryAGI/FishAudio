
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsCloneResponseStatus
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
    public static class AgentsCloneResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsCloneResponseStatus value)
        {
            return value switch
            {
                AgentsCloneResponseStatus.Active => "active",
                AgentsCloneResponseStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsCloneResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsCloneResponseStatus.Active,
                "archived" => AgentsCloneResponseStatus.Archived,
                _ => null,
            };
        }
    }
}