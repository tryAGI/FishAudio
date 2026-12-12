
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsCreateResponseStatus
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
    public static class AgentsCreateResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsCreateResponseStatus value)
        {
            return value switch
            {
                AgentsCreateResponseStatus.Active => "active",
                AgentsCreateResponseStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsCreateResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsCreateResponseStatus.Active,
                "archived" => AgentsCreateResponseStatus.Archived,
                _ => null,
            };
        }
    }
}