
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsGetResponseStatus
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
    public static class AgentsGetResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsGetResponseStatus value)
        {
            return value switch
            {
                AgentsGetResponseStatus.Active => "active",
                AgentsGetResponseStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsGetResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsGetResponseStatus.Active,
                "archived" => AgentsGetResponseStatus.Archived,
                _ => null,
            };
        }
    }
}