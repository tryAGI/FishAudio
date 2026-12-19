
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityProvider), TypeInfoPropertyName = "PublicPhoneNumberEntityProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId), TypeInfoPropertyName = "PublicPhoneNumberEntityTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus), TypeInfoPropertyName = "PublicPhoneNumberEntityCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatus), TypeInfoPropertyName = "PublicPhoneNumberEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason), TypeInfoPropertyName = "PublicPhoneNumberEntityStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppSettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberPurchasePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport), TypeInfoPropertyName = "PublicSipNumberImportPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId), TypeInfoPropertyName = "PublicPhoneNumberUpdatePayloadTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppSettingsPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport), TypeInfoPropertyName = "PublicSipNumberConfigPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppAccountEntity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus), TypeInfoPropertyName = "PublicWhatsAppAccountEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicPhoneNumberEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppAccountConnectPayload))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>), TypeInfoPropertyName = "AnyOfPublicPhoneNumberPurchasePayloadPublicSipNumberImportPayload2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType), TypeInfoPropertyName = "AgentsPhoneNumbersAvailableListNumberType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersListResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason), TypeInfoPropertyName = "AgentsPhoneNumbersCreateResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponse8))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason), TypeInfoPropertyName = "AgentsPhoneNumbersGetResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason), TypeInfoPropertyName = "AgentsPhoneNumbersUpdateSipConfigResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::FishAudio.PublicWhatsAppAccountEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsListResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsListResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus), TypeInfoPropertyName = "AgentsWhatsappAccountsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponse7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus), TypeInfoPropertyName = "AgentsWhatsappAccountsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityProvider?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatus?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason?), TypeInfoPropertyName = "NullablePublicPhoneNumberEntityStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport?), TypeInfoPropertyName = "NullablePublicSipNumberImportPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId?), TypeInfoPropertyName = "NullablePublicPhoneNumberUpdatePayloadTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport?), TypeInfoPropertyName = "NullablePublicSipNumberConfigPayloadTerminationTransport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus?), TypeInfoPropertyName = "NullablePublicWhatsAppAccountEntityStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AnyOf<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>?), TypeInfoPropertyName = "NullableAnyOfPublicPhoneNumberPurchasePayloadPublicSipNumberImportPayload2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersAvailableListNumberType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersCreateResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersGetResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason?), TypeInfoPropertyName = "NullableAgentsPhoneNumbersUpdateSipConfigResponseStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus?), TypeInfoPropertyName = "NullableAgentsWhatsappAccountsCreateResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus?), TypeInfoPropertyName = "NullableAgentsWhatsappAccountsGetResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicPhoneNumberEntity>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::FishAudio.PublicWhatsAppAccountEntity>))]
    internal sealed partial class PhoneNumbersSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PhoneNumbersSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static PhoneNumbersSourceGenerationContext Default { get; } = new(DefaultOptions);

        private PhoneNumbersSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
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
            options.Converters.Add(new global::FishAudio.JsonConverters.AnyOfJsonConverter<global::FishAudio.PublicPhoneNumberPurchasePayload, global::FishAudio.PublicSipNumberImportPayload>());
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
                    typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityProvider)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityProvider?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport)

                    || typeToConvert == typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport?)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport)

                    || typeToConvert == typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport?)

                    || typeToConvert == typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus)

                    || typeToConvert == typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason)

                    || typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason?)

                    || typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus?)

                    || typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus)

                    || typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityProvider))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityProvider?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberEntityStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberEntityStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport))
                {
                    return new global::FishAudio.JsonConverters.PublicSipNumberImportPayloadTerminationTransportJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSipNumberImportPayloadTerminationTransport?))
                {
                    return new global::FishAudio.JsonConverters.PublicSipNumberImportPayloadTerminationTransportNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberUpdatePayloadTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicPhoneNumberUpdatePayloadTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.PublicPhoneNumberUpdatePayloadTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport))
                {
                    return new global::FishAudio.JsonConverters.PublicSipNumberConfigPayloadTerminationTransportJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicSipNumberConfigPayloadTerminationTransport?))
                {
                    return new global::FishAudio.JsonConverters.PublicSipNumberConfigPayloadTerminationTransportNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus))
                {
                    return new global::FishAudio.JsonConverters.PublicWhatsAppAccountEntityStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.PublicWhatsAppAccountEntityStatus?))
                {
                    return new global::FishAudio.JsonConverters.PublicWhatsAppAccountEntityStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersAvailableListNumberTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersAvailableListNumberType?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersAvailableListNumberTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersCreateResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersCreateResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersGetResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersGetResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseProvider?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerIdJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerId?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseTransferCallerIdNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseCallerIdSyncStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsPhoneNumbersUpdateSipConfigResponseStatusReason?))
                {
                    return new global::FishAudio.JsonConverters.AgentsPhoneNumbersUpdateSipConfigResponseStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsWhatsappAccountsCreateResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsCreateResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsWhatsappAccountsCreateResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus))
                {
                    return new global::FishAudio.JsonConverters.AgentsWhatsappAccountsGetResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::FishAudio.AgentsWhatsappAccountsGetResponseStatus?))
                {
                    return new global::FishAudio.JsonConverters.AgentsWhatsappAccountsGetResponseStatusNullableJsonConverter();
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
                    0 => new PhoneNumbersSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}