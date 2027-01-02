
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// How often the web page at `source_url` is read again by itself. `off` (the default) reads it only when Refresh Knowledge Source is called. While it is `daily` or `weekly`, sessions use the source's newest text without the agent being published again: see `knowledge_base.knowledge_sources[].follows_latest` on the agent config. Always `off` for a source made from a file.<br/>
    /// Default Value: off
    /// </summary>
    public enum AgentsKnowledgeSourcesCreateResponseRefreshFrequency
    {
        /// <summary>
        /// see `knowledge_base.knowledge_sources[].follows_latest` on the agent config. Always `off` for a source made from a file.
        /// </summary>
        Daily,
        /// <summary>
        /// see `knowledge_base.knowledge_sources[].follows_latest` on the agent config. Always `off` for a source made from a file.
        /// </summary>
        Off,
        /// <summary>
        /// see `knowledge_base.knowledge_sources[].follows_latest` on the agent config. Always `off` for a source made from a file.
        /// </summary>
        Weekly,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsKnowledgeSourcesCreateResponseRefreshFrequencyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsKnowledgeSourcesCreateResponseRefreshFrequency value)
        {
            return value switch
            {
                AgentsKnowledgeSourcesCreateResponseRefreshFrequency.Daily => "daily",
                AgentsKnowledgeSourcesCreateResponseRefreshFrequency.Off => "off",
                AgentsKnowledgeSourcesCreateResponseRefreshFrequency.Weekly => "weekly",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsKnowledgeSourcesCreateResponseRefreshFrequency? ToEnum(string value)
        {
            return value switch
            {
                "daily" => AgentsKnowledgeSourcesCreateResponseRefreshFrequency.Daily,
                "off" => AgentsKnowledgeSourcesCreateResponseRefreshFrequency.Off,
                "weekly" => AgentsKnowledgeSourcesCreateResponseRefreshFrequency.Weekly,
                _ => null,
            };
        }
    }
}