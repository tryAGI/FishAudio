#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Create Integration Connection<br/>
        /// Connect a provider with a token you paste: Cal.com or Calendly. Fish checks<br/>
        /// the token with the provider first, read-only, and stores it encrypted only<br/>
        /// if the check passes. The connection is created in the default workspace of<br/>
        /// the API key's owner and comes back without the token.<br/>
        /// Only providers that take a token can be created here: Cal.com and<br/>
        /// Calendly. Google Calendar connects through OAuth; connect it in the<br/>
        /// dashboard (asking for it here returns 422 with reason `oauth_provider`).<br/>
        /// A `provider_key` Fish does not know also returns 422, as does a token the<br/>
        /// provider refuses: the response carries `reason` (for example<br/>
        /// `not_connected` or `missing_scope`) and a `message` you can show.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "provider_key": "calcom",<br/>
        ///     "name": "Front desk calendar",<br/>
        ///     "credential": "your-cal-com-api-key"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsCreateResponse> AgentsIntegrationsConnectionsCreateAsync(

            global::FishAudio.PublicIntegrationConnectionCreate request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Integration Connection<br/>
        /// Connect a provider with a token you paste: Cal.com or Calendly. Fish checks<br/>
        /// the token with the provider first, read-only, and stores it encrypted only<br/>
        /// if the check passes. The connection is created in the default workspace of<br/>
        /// the API key's owner and comes back without the token.<br/>
        /// Only providers that take a token can be created here: Cal.com and<br/>
        /// Calendly. Google Calendar connects through OAuth; connect it in the<br/>
        /// dashboard (asking for it here returns 422 with reason `oauth_provider`).<br/>
        /// A `provider_key` Fish does not know also returns 422, as does a token the<br/>
        /// provider refuses: the response carries `reason` (for example<br/>
        /// `not_connected` or `missing_scope`) and a `message` you can show.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/integration-connections \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "provider_key": "calcom",<br/>
        ///     "name": "Front desk calendar",<br/>
        ///     "credential": "your-cal-com-api-key"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsIntegrationsConnectionsCreateResponse>> AgentsIntegrationsConnectionsCreateAsResponseAsync(

            global::FishAudio.PublicIntegrationConnectionCreate request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Integration Connection<br/>
        /// Connect a provider with a token you paste: Cal.com or Calendly. Fish checks<br/>
        /// the token with the provider first, read-only, and stores it encrypted only<br/>
        /// if the check passes. The connection is created in the default workspace of<br/>
        /// the API key's owner and comes back without the token.<br/>
        /// Only providers that take a token can be created here: Cal.com and<br/>
        /// Calendly. Google Calendar connects through OAuth; connect it in the<br/>
        /// dashboard (asking for it here returns 422 with reason `oauth_provider`).<br/>
        /// A `provider_key` Fish does not know also returns 422, as does a token the<br/>
        /// provider refuses: the response carries `reason` (for example<br/>
        /// `not_connected` or `missing_scope`) and a `message` you can show.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="credential"></param>
        /// <param name="options">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="providerKey">
        /// `calcom` or `calendly`. `google_calendar` connects through OAuth in the dashboard.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsCreateResponse> AgentsIntegrationsConnectionsCreateAsync(
            string credential,
            string providerKey,
            string? name = default,
            object? options = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}