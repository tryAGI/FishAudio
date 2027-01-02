
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// The template to start a new agent from. The server lays the template's<br/>
    /// config for one conversation language under the request's `config`, and<br/>
    /// records the template on the agent.
    /// </summary>
    public sealed partial class PublicAgentCreateTemplate
    {
        /// <summary>
        /// Key of a published template, as `GET /v1/agent/templates` lists it. An unknown or unpublished key is a 422.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Key { get; set; }

        /// <summary>
        /// The template version you read. Optional. Only the latest version is supported for now: when sent it must equal the template's current version, else 409 with the current version in the message. Reading and creating from an earlier version will be supported later.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public int? Version { get; set; }

        /// <summary>
        /// The conversation language whose content of the template is used. Default `"en"`. A language the template has no content in is a 422 that lists the ones it has.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public global::FishAudio.PublicAgentCreateTemplateLanguage? Language { get; set; }

        /// <summary>
        /// Values for the fields the template declares (`GET /v1/agent/templates/{key}` lists them), by field key. A key the template does not declare is a 422, and so is a required field that is missing or only whitespace. Each value is written into `config.variables.defaults` under its key, over the default of the same name; an optional field left out is written as an empty string, so its `{{placeholder}}` renders as empty text.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.Dictionary<string, string>? Fields { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentCreateTemplate" /> class.
        /// </summary>
        /// <param name="key">
        /// Key of a published template, as `GET /v1/agent/templates` lists it. An unknown or unpublished key is a 422.
        /// </param>
        /// <param name="version">
        /// The template version you read. Optional. Only the latest version is supported for now: when sent it must equal the template's current version, else 409 with the current version in the message. Reading and creating from an earlier version will be supported later.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="language">
        /// The conversation language whose content of the template is used. Default `"en"`. A language the template has no content in is a 422 that lists the ones it has.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="fields">
        /// Values for the fields the template declares (`GET /v1/agent/templates/{key}` lists them), by field key. A key the template does not declare is a 422, and so is a required field that is missing or only whitespace. Each value is written into `config.variables.defaults` under its key, over the default of the same name; an optional field left out is written as an empty string, so its `{{placeholder}}` renders as empty text.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicAgentCreateTemplate(
            string key,
            int? version,
            global::FishAudio.PublicAgentCreateTemplateLanguage? language,
            global::System.Collections.Generic.Dictionary<string, string>? fields)
        {
            this.Key = key ?? throw new global::System.ArgumentNullException(nameof(key));
            this.Version = version;
            this.Language = language;
            this.Fields = fields;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicAgentCreateTemplate" /> class.
        /// </summary>
        public PublicAgentCreateTemplate()
        {
        }

    }
}