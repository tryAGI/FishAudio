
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentIntegrationPreToolSpeech))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode), TypeInfoPropertyName = "AgentIntegrationPreToolSpeechMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationCredentialEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationOptionChoiceEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationOptionEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationOptionEntityKind), TypeInfoPropertyName = "IntegrationOptionEntityKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, string>), TypeInfoPropertyName = "AnyOfBooleanString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionChoiceEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationProviderToolEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationProviderToolEntityRisk), TypeInfoPropertyName = "IntegrationProviderToolEntityRisk2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationProvider))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationProviderToolEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationOptionEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationConnectionUsedByAgent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnection))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnectionStatus), TypeInfoPropertyName = "PublicIntegrationConnectionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.IntegrationConnectionUsedByAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnectionCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnectionUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationAttachPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationCredentialReplacePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsProvidersListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationProvider>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsProvidersListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsProvidersListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicIntegrationConnection>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsAttachResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsDetachResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus), TypeInfoPropertyName = "AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode?), TypeInfoPropertyName = "NullableAgentIntegrationPreToolSpeechMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationOptionEntityKind?), TypeInfoPropertyName = "NullableIntegrationOptionEntityKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<bool?, string>?), TypeInfoPropertyName = "NullableAnyOfBooleanString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.IntegrationProviderToolEntityRisk?), TypeInfoPropertyName = "NullableIntegrationProviderToolEntityRisk2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicIntegrationConnectionStatus?), TypeInfoPropertyName = "NullablePublicIntegrationConnectionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsAttachResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus?), TypeInfoPropertyName = "NullableAgentsIntegrationsConnectionsUpdateCredentialsResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionChoiceEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationProviderToolEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationOptionEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.IntegrationConnectionUsedByAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationProvider>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicIntegrationConnection>))]
    internal sealed partial class IntegrationsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class IntegrationsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static IntegrationsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private IntegrationsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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
                    typeToConvert == typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode)

                    || typeToConvert == typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode?)

                    || typeToConvert == typeof(global::FishAudio.IntegrationOptionEntityKind)

                    || typeToConvert == typeof(global::FishAudio.IntegrationOptionEntityKind?)

                    || typeToConvert == typeof(global::FishAudio.IntegrationProviderToolEntityRisk)

                    || typeToConvert == typeof(global::FishAudio.IntegrationProviderToolEntityRisk?)

                    || typeToConvert == typeof(global::FishAudio.PublicIntegrationConnectionStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicIntegrationConnectionStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode))
                {
                    return new global::FishAudio.JsonConverters.AgentIntegrationPreToolSpeechModeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentIntegrationPreToolSpeechMode?))
                {
                    return new global::FishAudio.JsonConverters.AgentIntegrationPreToolSpeechModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.IntegrationOptionEntityKind))
                {
                    return new global::FishAudio.JsonConverters.IntegrationOptionEntityKindJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.IntegrationOptionEntityKind?))
                {
                    return new global::FishAudio.JsonConverters.IntegrationOptionEntityKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.IntegrationProviderToolEntityRisk))
                {
                    return new global::FishAudio.JsonConverters.IntegrationProviderToolEntityRiskJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.IntegrationProviderToolEntityRisk?))
                {
                    return new global::FishAudio.JsonConverters.IntegrationProviderToolEntityRiskNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicIntegrationConnectionStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicIntegrationConnectionStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicIntegrationConnectionStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicIntegrationConnectionStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsCreateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsCreateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsCreateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsGetResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsUpdateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsUpdateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsAttachResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsAttachResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsAttachResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatusNullableJsonConverter();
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
                    0 => new IntegrationsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}