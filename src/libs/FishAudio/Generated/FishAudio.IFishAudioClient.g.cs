
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public partial interface IFishAudioClient : global::System.IDisposable
    {
        /// <summary>
        /// The HttpClient instance.
        /// </summary>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <summary>
        /// The base URL for the API.
        /// </summary>
        public System.Uri? BaseUri { get; }

        /// <summary>
        /// The authorizations to use for the requests.
        /// </summary>
        public global::System.Collections.Generic.List<global::FishAudio.EndPointAuthorization> Authorizations { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the response content should be read as a string.
        /// True by default in debug builds, false otherwise.
        /// When false, successful responses are deserialized directly from the response stream for better performance.
        /// Error responses are always read as strings regardless of this setting,
        /// ensuring <see cref="ApiException.ResponseBody"/> is populated.
        /// </summary>
        public bool ReadResponseAsString { get; set; }
        /// <summary>
        /// Client-wide request defaults such as headers, query parameters, retries, and timeout.
        /// </summary>
        public global::FishAudio.AutoSDKClientOptions Options { get; }

        /// <summary>
        /// Creates idempotency keys for generated idempotent requests when the caller does not provide one.
        /// </summary>
        public global::System.Func<string> CreateIdempotencyKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext { get; set; }


        /// <summary>
        ///
        /// </summary>
        public AgentBackgroundSoundsClient AgentBackgroundSounds { get; }

        /// <summary>
        ///
        /// </summary>
        public AgentDisclosureClipsClient AgentDisclosureClips { get; }

        /// <summary>
        ///
        /// </summary>
        public AgentLlmModelsClient AgentLlmModels { get; }

        /// <summary>
        ///
        /// </summary>
        public AgentSessionsClient AgentSessions { get; }

        /// <summary>
        ///
        /// </summary>
        public AgentTestsClient AgentTests { get; }

        /// <summary>
        ///
        /// </summary>
        public AgentToolsClient AgentTools { get; }

        /// <summary>
        ///
        /// </summary>
        public AgentsClient Agents { get; }

        /// <summary>
        ///
        /// </summary>
        public AuditLogsClient AuditLogs { get; }

        /// <summary>
        ///
        /// </summary>
        public AuthClient Auth { get; }

        /// <summary>
        ///
        /// </summary>
        public BillingClient Billing { get; }

        /// <summary>
        ///
        /// </summary>
        public CampaignsClient Campaigns { get; }

        /// <summary>
        ///
        /// </summary>
        public DoNotCallClient DoNotCall { get; }

        /// <summary>
        ///
        /// </summary>
        public IntegrationsClient Integrations { get; }

        /// <summary>
        ///
        /// </summary>
        public KnowledgeFoldersClient KnowledgeFolders { get; }

        /// <summary>
        ///
        /// </summary>
        public KnowledgeSourcesClient KnowledgeSources { get; }

        /// <summary>
        ///
        /// </summary>
        public ModelClient Model { get; }

        /// <summary>
        ///
        /// </summary>
        public OpenAPIClient OpenAPI { get; }

        /// <summary>
        ///
        /// </summary>
        public OpenAPIV1Client OpenAPIV1 { get; }

        /// <summary>
        ///
        /// </summary>
        public PhoneCallsClient PhoneCalls { get; }

        /// <summary>
        ///
        /// </summary>
        public PhoneNumbersClient PhoneNumbers { get; }

        /// <summary>
        ///
        /// </summary>
        public PronunciationDictionariesClient PronunciationDictionaries { get; }

        /// <summary>
        ///
        /// </summary>
        public TemplatesClient Templates { get; }

        /// <summary>
        ///
        /// </summary>
        public WalletClient Wallet { get; }

    }
}