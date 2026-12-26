
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: blocking
    /// </summary>
    public enum AgentsToolsUpdateResponseExecutionMode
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
    public static class AgentsToolsUpdateResponseExecutionModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsUpdateResponseExecutionMode value)
        {
            return value switch
            {
                AgentsToolsUpdateResponseExecutionMode.Background => "background",
                AgentsToolsUpdateResponseExecutionMode.Blocking => "blocking",
                AgentsToolsUpdateResponseExecutionMode.FireAndForget => "fire_and_forget",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsUpdateResponseExecutionMode? ToEnum(string value)
        {
            return value switch
            {
                "background" => AgentsToolsUpdateResponseExecutionMode.Background,
                "blocking" => AgentsToolsUpdateResponseExecutionMode.Blocking,
                "fire_and_forget" => AgentsToolsUpdateResponseExecutionMode.FireAndForget,
                _ => null,
            };
        }
    }
}