
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsUpdateResponseStatus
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
    public static class AgentsUpdateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsUpdateResponseStatus value)
        {
            return value switch
            {
                AgentsUpdateResponseStatus.Active => "active",
                AgentsUpdateResponseStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsUpdateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsUpdateResponseStatus.Active,
                "archived" => AgentsUpdateResponseStatus.Archived,
                _ => null,
            };
        }
    }
}