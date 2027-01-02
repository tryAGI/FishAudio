
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Display config for the embeddable `&lt;fish-agent&gt;` widget.<br/>
    /// Served without authentication for public agents; HTML attributes on the<br/>
    /// embed tag override every field. Grows alongside the Builder widget tab<br/>
    /// (greeting, policy switches, styles) — additions only, never renames.
    /// </summary>
    public sealed partial class AgentsGetWidgetResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentName { get; set; }

        /// <summary>
        /// Custom avatar for the widget: either a two-color gradient orb or an HTTPS image URL. Null when the widget uses its built-in default orb.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar")]
        public global::FishAudio.AvatarVariant12? Avatar { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsGetWidgetResponse" /> class.
        /// </summary>
        /// <param name="agentName"></param>
        /// <param name="avatar">
        /// Custom avatar for the widget: either a two-color gradient orb or an HTTPS image URL. Null when the widget uses its built-in default orb.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsGetWidgetResponse(
            string agentName,
            global::FishAudio.AvatarVariant12? avatar)
        {
            this.AgentName = agentName ?? throw new global::System.ArgumentNullException(nameof(agentName));
            this.Avatar = avatar;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsGetWidgetResponse" /> class.
        /// </summary>
        public AgentsGetWidgetResponse()
        {
        }

    }
}