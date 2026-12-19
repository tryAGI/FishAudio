
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsUpdateResponseMethod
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
    public static class AgentsToolsUpdateResponseMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsUpdateResponseMethod value)
        {
            return value switch
            {
                AgentsToolsUpdateResponseMethod.Delete => "DELETE",
                AgentsToolsUpdateResponseMethod.Get => "GET",
                AgentsToolsUpdateResponseMethod.Patch => "PATCH",
                AgentsToolsUpdateResponseMethod.Post => "POST",
                AgentsToolsUpdateResponseMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsUpdateResponseMethod? ToEnum(string value)
        {
            return value switch
            {
                "DELETE" => AgentsToolsUpdateResponseMethod.Delete,
                "GET" => AgentsToolsUpdateResponseMethod.Get,
                "PATCH" => AgentsToolsUpdateResponseMethod.Patch,
                "POST" => AgentsToolsUpdateResponseMethod.Post,
                "PUT" => AgentsToolsUpdateResponseMethod.Put,
                _ => null,
            };
        }
    }
}