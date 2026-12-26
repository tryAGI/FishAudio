#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Create Integration Connection<br/>
        /// Connect a provider with a token you paste, such as Calendly. Fish checks<br/>
        /// the token with the provider first, read-only, and stores it encrypted only<br/>
        /// if the check passes. The connection is created in `workspace_id`, or in the<br/>
        /// default workspace of the API key's owner when you leave it out, and comes<br/>
        /// back without the token. A `workspace_id` that is not one of your team's<br/>
        /// returns 404.<br/>
        /// Only a provider whose `auth_kind` in List Integration Providers is<br/>
        /// `api_key` or `bearer_token` can be created here. Google Calendar and<br/>
        /// Cal.com connect through OAuth: start them with Create Integration<br/>
        /// Authorization (asking for one here returns 422 with reason<br/>
        /// `oauth_provider`). A Cal.com connection that was made with an API key<br/>
        /// keeps working, and Replace Integration Connection Token still takes a new<br/>
        /// key for it.<br/>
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
        ///     "provider_key": "calendly",<br/>
        ///     "name": "Front desk calendar",<br/>
        ///     "credential": "your-calendly-personal-access-token"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsCreateResponse> AgentsIntegrationsConnectionsCreateAsync(

            global::FishAudio.PublicIntegrationConnectionCreate request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Integration Connection<br/>
        /// Connect a provider with a token you paste, such as Calendly. Fish checks<br/>
        /// the token with the provider first, read-only, and stores it encrypted only<br/>
        /// if the check passes. The connection is created in `workspace_id`, or in the<br/>
        /// default workspace of the API key's owner when you leave it out, and comes<br/>
        /// back without the token. A `workspace_id` that is not one of your team's<br/>
        /// returns 404.<br/>
        /// Only a provider whose `auth_kind` in List Integration Providers is<br/>
        /// `api_key` or `bearer_token` can be created here. Google Calendar and<br/>
        /// Cal.com connect through OAuth: start them with Create Integration<br/>
        /// Authorization (asking for one here returns 422 with reason<br/>
        /// `oauth_provider`). A Cal.com connection that was made with an API key<br/>
        /// keeps working, and Replace Integration Connection Token still takes a new<br/>
        /// key for it.<br/>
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
        ///     "provider_key": "calendly",<br/>
        ///     "name": "Front desk calendar",<br/>
        ///     "credential": "your-calendly-personal-access-token"<br/>
        ///   }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsIntegrationsConnectionsCreateResponse>> AgentsIntegrationsConnectionsCreateAsResponseAsync(

            global::FishAudio.PublicIntegrationConnectionCreate request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Integration Connection<br/>
        /// Connect a provider with a token you paste, such as Calendly. Fish checks<br/>
        /// the token with the provider first, read-only, and stores it encrypted only<br/>
        /// if the check passes. The connection is created in `workspace_id`, or in the<br/>
        /// default workspace of the API key's owner when you leave it out, and comes<br/>
        /// back without the token. A `workspace_id` that is not one of your team's<br/>
        /// returns 404.<br/>
        /// Only a provider whose `auth_kind` in List Integration Providers is<br/>
        /// `api_key` or `bearer_token` can be created here. Google Calendar and<br/>
        /// Cal.com connect through OAuth: start them with Create Integration<br/>
        /// Authorization (asking for one here returns 422 with reason<br/>
        /// `oauth_provider`). A Cal.com connection that was made with an API key<br/>
        /// keeps working, and Replace Integration Connection Token still takes a new<br/>
        /// key for it.<br/>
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
        /// A provider whose `auth_kind` in List Integration Providers is `api_key` or `bearer_token`, such as `calendly`. One that connects through OAuth, such as `google_calendar` and `calcom`, is started with Create Integration Authorization.
        /// </param>
        /// <param name="workspaceId">
        /// The workspace the connection is created in. Defaults to the default workspace of the API key's owner.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsCreateResponse> AgentsIntegrationsConnectionsCreateAsync(
            string credential,
            string providerKey,
            string? name = default,
            object? options = default,
            string? workspaceId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}