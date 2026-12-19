
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.JsonValue))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicDependentAgent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummaryToolType), TypeInfoPropertyName = "PublicAgentToolSummaryToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummaryMethod), TypeInfoPropertyName = "PublicAgentToolSummaryMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentToolPreToolSpeech))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentToolPreToolSpeechMode), TypeInfoPropertyName = "AgentToolPreToolSpeechMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookArgumentPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookHeaderPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookHeaderPayloadKind), TypeInfoPropertyName = "AgentWebhookHeaderPayloadKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookMockResponsePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType), TypeInfoPropertyName = "PublicAgentToolCreatePayloadToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookArgumentPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode), TypeInfoPropertyName = "PublicAgentToolCreatePayloadParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod), TypeInfoPropertyName = "PublicAgentToolCreatePayloadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookHeaderPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling), TypeInfoPropertyName = "PublicAgentToolCreatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookMockResponsePayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode), TypeInfoPropertyName = "PublicAgentToolCreatePayloadExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookToolSigningStatus))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolWarning))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeader))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderKind), TypeInfoPropertyName = "PublicToolHeaderKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeaderInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode), TypeInfoPropertyName = "PublicAgentToolUpdatePayloadExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderInputKind), TypeInfoPropertyName = "PublicToolHeaderInputKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookToolSigningSecretRotatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicDependentAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseToolType), TypeInfoPropertyName = "AgentsToolsCreateResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseMethod), TypeInfoPropertyName = "AgentsToolsCreateResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode), TypeInfoPropertyName = "AgentsToolsCreateResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeader>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling), TypeInfoPropertyName = "AgentsToolsCreateResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode), TypeInfoPropertyName = "AgentsToolsCreateResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicAgentToolWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseToolType), TypeInfoPropertyName = "AgentsToolsGetResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseMethod), TypeInfoPropertyName = "AgentsToolsGetResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseParameterMode), TypeInfoPropertyName = "AgentsToolsGetResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling), TypeInfoPropertyName = "AgentsToolsGetResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode), TypeInfoPropertyName = "AgentsToolsGetResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseToolType), TypeInfoPropertyName = "AgentsToolsUpdateResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseMethod), TypeInfoPropertyName = "AgentsToolsUpdateResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode), TypeInfoPropertyName = "AgentsToolsUpdateResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling), TypeInfoPropertyName = "AgentsToolsUpdateResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode), TypeInfoPropertyName = "AgentsToolsUpdateResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsTestResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeleteSigningSecretResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsRotateSigningSecretResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsDeletePreviousSigningSecretResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListAgentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListAgentsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListAgentsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsListAgentsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummaryToolType?), TypeInfoPropertyName = "NullablePublicAgentToolSummaryToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolSummaryMethod?), TypeInfoPropertyName = "NullablePublicAgentToolSummaryMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentToolPreToolSpeechMode?), TypeInfoPropertyName = "NullableAgentToolPreToolSpeechMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentWebhookHeaderPayloadKind?), TypeInfoPropertyName = "NullableAgentWebhookHeaderPayloadKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode?), TypeInfoPropertyName = "NullablePublicAgentToolCreatePayloadExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderKind?), TypeInfoPropertyName = "NullablePublicToolHeaderKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode?), TypeInfoPropertyName = "NullablePublicAgentToolUpdatePayloadParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod?), TypeInfoPropertyName = "NullablePublicAgentToolUpdatePayloadMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling?), TypeInfoPropertyName = "NullablePublicAgentToolUpdatePayloadErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode?), TypeInfoPropertyName = "NullablePublicAgentToolUpdatePayloadExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicToolHeaderInputKind?), TypeInfoPropertyName = "NullablePublicToolHeaderInputKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseToolType?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseMethod?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode?), TypeInfoPropertyName = "NullableAgentsToolsCreateResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseToolType?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseMethod?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseParameterMode?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode?), TypeInfoPropertyName = "NullableAgentsToolsGetResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseToolType?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseToolType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseMethod?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseParameterMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseErrorHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode?), TypeInfoPropertyName = "NullableAgentsToolsUpdateResponseExecutionMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentWebhookArgumentPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentWebhookHeaderPayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.AgentWebhookMockResponsePayload>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicToolHeaderInput>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicDependentAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicToolHeader>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicAgentToolWarning>))]
    internal sealed partial class AgentToolsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentToolsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static AgentToolsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private AgentToolsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, double?, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<bool?, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<byte[]>, byte[]>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<string>, string>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::FishAudio.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryToolType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryToolType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryMethod)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryMethod?)

                    || typeToConvert == typeof(global::FishAudio.AgentToolPreToolSpeechMode)

                    || typeToConvert == typeof(global::FishAudio.AgentToolPreToolSpeechMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentWebhookHeaderPayloadKind)

                    || typeToConvert == typeof(global::FishAudio.AgentWebhookHeaderPayloadKind?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicToolHeaderKind)

                    || typeToConvert == typeof(global::FishAudio.PublicToolHeaderKind?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.PublicToolHeaderInputKind)

                    || typeToConvert == typeof(global::FishAudio.PublicToolHeaderInputKind?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseToolType)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseToolType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseMethod)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseMethod?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling?)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode)

                    || typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryToolType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolSummaryToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryToolType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolSummaryToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryMethod))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolSummaryMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolSummaryMethod?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolSummaryMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentToolPreToolSpeechMode))
                {
                    return new global::FishAudio.JsonConverters.AgentToolPreToolSpeechModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentToolPreToolSpeechMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentToolPreToolSpeechModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentWebhookHeaderPayloadKind))
                {
                    return new global::FishAudio.JsonConverters.AgentWebhookHeaderPayloadKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentWebhookHeaderPayloadKind?))
                {
                    return new global::FishAudio.JsonConverters.AgentWebhookHeaderPayloadKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadToolType?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadMethod?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolCreatePayloadExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolCreatePayloadExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicToolHeaderKind))
                {
                    return new global::FishAudio.JsonConverters.PublicToolHeaderKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicToolHeaderKind?))
                {
                    return new global::FishAudio.JsonConverters.PublicToolHeaderKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadMethod?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.PublicAgentToolUpdatePayloadExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicToolHeaderInputKind))
                {
                    return new global::FishAudio.JsonConverters.PublicToolHeaderInputKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicToolHeaderInputKind?))
                {
                    return new global::FishAudio.JsonConverters.PublicToolHeaderInputKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsCreateResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsCreateResponseExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsGetResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsGetResponseExecutionModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseToolType))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseToolTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseToolType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseToolTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseMethod))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseMethod?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseParameterModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseParameterMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseParameterModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseErrorHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseErrorHandling?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseErrorHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseExecutionModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsToolsUpdateResponseExecutionMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentsToolsUpdateResponseExecutionModeNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new AgentToolsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}