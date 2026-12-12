
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsToolsGetResponseMethod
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
    public static class AgentsToolsGetResponseMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsGetResponseMethod value)
        {
            return value switch
            {
                AgentsToolsGetResponseMethod.Delete => "DELETE",
                AgentsToolsGetResponseMethod.Get => "GET",
                AgentsToolsGetResponseMethod.Patch => "PATCH",
                AgentsToolsGetResponseMethod.Post => "POST",
                AgentsToolsGetResponseMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsGetResponseMethod? ToEnum(string value)
        {
            return value switch
            {
                "DELETE" => AgentsToolsGetResponseMethod.Delete,
                "GET" => AgentsToolsGetResponseMethod.Get,
                "PATCH" => AgentsToolsGetResponseMethod.Patch,
                "POST" => AgentsToolsGetResponseMethod.Post,
                "PUT" => AgentsToolsGetResponseMethod.Put,
                _ => null,
            };
        }
    }
}