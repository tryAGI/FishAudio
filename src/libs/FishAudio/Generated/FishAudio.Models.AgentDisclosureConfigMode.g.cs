
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `off` (default): no notice. `text`: the agent says `text`. `audio`: the clip named by `audio_asset_id` is played.<br/>
    /// Default Value: off
    /// </summary>
    public enum AgentDisclosureConfigMode
    {
        /// <summary>
        /// no notice. `text`: the agent says `text`. `audio`: the clip named by `audio_asset_id` is played.
        /// </summary>
        Audio,
        /// <summary>
        /// no notice. `text`: the agent says `text`. `audio`: the clip named by `audio_asset_id` is played.
        /// </summary>
        Off,
        /// <summary>
        /// no notice. `text`: the agent says `text`. `audio`: the clip named by `audio_asset_id` is played.
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentDisclosureConfigModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentDisclosureConfigMode value)
        {
            return value switch
            {
                AgentDisclosureConfigMode.Audio => "audio",
                AgentDisclosureConfigMode.Off => "off",
                AgentDisclosureConfigMode.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentDisclosureConfigMode? ToEnum(string value)
        {
            return value switch
            {
                "audio" => AgentDisclosureConfigMode.Audio,
                "off" => AgentDisclosureConfigMode.Off,
                "text" => AgentDisclosureConfigMode.Text,
                _ => null,
            };
        }
    }
}