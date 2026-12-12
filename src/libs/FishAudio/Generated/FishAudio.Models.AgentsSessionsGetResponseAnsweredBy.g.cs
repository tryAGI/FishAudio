
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsSessionsGetResponseAnsweredBy
    {
        /// <summary>
        ///
        /// </summary>
        Human,
        /// <summary>
        ///
        /// </summary>
        Unknown,
        /// <summary>
        ///
        /// </summary>
        Voicemail,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSessionsGetResponseAnsweredByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSessionsGetResponseAnsweredBy value)
        {
            return value switch
            {
                AgentsSessionsGetResponseAnsweredBy.Human => "human",
                AgentsSessionsGetResponseAnsweredBy.Unknown => "unknown",
                AgentsSessionsGetResponseAnsweredBy.Voicemail => "voicemail",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSessionsGetResponseAnsweredBy? ToEnum(string value)
        {
            return value switch
            {
                "human" => AgentsSessionsGetResponseAnsweredBy.Human,
                "unknown" => AgentsSessionsGetResponseAnsweredBy.Unknown,
                "voicemail" => AgentsSessionsGetResponseAnsweredBy.Voicemail,
                _ => null,
            };
        }
    }
}