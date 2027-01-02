
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsCreateResponseMethod
    {
        /// <summary>
        ///
        /// </summary>
        Delete,
        /// <summary>
        ///
        /// </summary>
        Get,
        /// <summary>
        ///
        /// </summary>
        Patch,
        /// <summary>
        ///
        /// </summary>
        Post,
        /// <summary>
        ///
        /// </summary>
        Put,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsToolsCreateResponseMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsCreateResponseMethod value)
        {
            return value switch
            {
                AgentsToolsCreateResponseMethod.Delete => "DELETE",
                AgentsToolsCreateResponseMethod.Get => "GET",
                AgentsToolsCreateResponseMethod.Patch => "PATCH",
                AgentsToolsCreateResponseMethod.Post => "POST",
                AgentsToolsCreateResponseMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsCreateResponseMethod? ToEnum(string value)
        {
            return value switch
            {
                "DELETE" => AgentsToolsCreateResponseMethod.Delete,
                "GET" => AgentsToolsCreateResponseMethod.Get,
                "PATCH" => AgentsToolsCreateResponseMethod.Patch,
                "POST" => AgentsToolsCreateResponseMethod.Post,
                "PUT" => AgentsToolsCreateResponseMethod.Put,
                _ => null,
            };
        }
    }
}