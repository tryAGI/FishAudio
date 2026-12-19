
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// This mount's overrides of the connection's settings, as set when mounted. No credentials are stored here.
    /// </summary>
    public sealed partial class PublicAgentIntegrationSettings
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}