
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: blocking
    /// </summary>
    public enum AgentsToolsGetResponseExecutionMode
    {
        /// <summary>
        ///
        /// </summary>
        Background,
        /// <summary>
        ///
        /// </summary>
        Blocking,
        /// <summary>
        ///
        /// </summary>
        FireAndForget,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsToolsGetResponseExecutionModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsGetResponseExecutionMode value)
        {
            return value switch
            {
                AgentsToolsGetResponseExecutionMode.Background => "background",
                AgentsToolsGetResponseExecutionMode.Blocking => "blocking",
                AgentsToolsGetResponseExecutionMode.FireAndForget => "fire_and_forget",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsGetResponseExecutionMode? ToEnum(string value)
        {
            return value switch
            {
                "background" => AgentsToolsGetResponseExecutionMode.Background,
                "blocking" => AgentsToolsGetResponseExecutionMode.Blocking,
                "fire_and_forget" => AgentsToolsGetResponseExecutionMode.FireAndForget,
                _ => null,
            };
        }
    }
}