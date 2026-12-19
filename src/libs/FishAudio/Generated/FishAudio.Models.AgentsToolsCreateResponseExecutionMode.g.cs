
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: blocking
    /// </summary>
    public enum AgentsToolsCreateResponseExecutionMode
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
    public static class AgentsToolsCreateResponseExecutionModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsToolsCreateResponseExecutionMode value)
        {
            return value switch
            {
                AgentsToolsCreateResponseExecutionMode.Background => "background",
                AgentsToolsCreateResponseExecutionMode.Blocking => "blocking",
                AgentsToolsCreateResponseExecutionMode.FireAndForget => "fire_and_forget",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsToolsCreateResponseExecutionMode? ToEnum(string value)
        {
            return value switch
            {
                "background" => AgentsToolsCreateResponseExecutionMode.Background,
                "blocking" => AgentsToolsCreateResponseExecutionMode.Blocking,
                "fire_and_forget" => AgentsToolsCreateResponseExecutionMode.FireAndForget,
                _ => null,
            };
        }
    }
}