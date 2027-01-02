#nullable enable

namespace FishAudio
{
    public partial interface IIntegrationsClient
    {
        /// <summary>
        /// Create Integration Connection<br/>
        /// Connect a provider with a token you paste, such as Calendly or Cursor, or<br/>
        /// with the several fields of its form, such as Freshdesk. Fish checks them<br/>
        /// with the provider first, read-only, and stores the secret ones encrypted<br/>
        /// only if the check passes. The connection is created in `workspace_id`, or<br/>
        /// in the default workspace of the API key's owner when you leave it out, and<br/>
        /// comes back without its secrets. A `workspace_id` that is not one of your<br/>
        /// team's returns 404.<br/>
        /// Send a single token as `credential`. Send several fields as `credentials`,<br/>
        /// by the keys in the provider's `credential.fields`: Freshdesk takes `domain`<br/>
        /// and `api_key`. For a form in `credential.alternatives`, add its<br/>
        /// `auth_kind`. Send `credential` or `credentials`, not both. The values that<br/>
        /// are not secret come back in the connection's `fields`.<br/>
        /// A provider whose `auth_kind` in List Integration Providers is<br/>
        /// `oauth2_authorization_code` cannot be created here. Google Calendar and<br/>
        /// Cal.com connect through OAuth: start them with Create Integration<br/>
        /// Authorization (asking for one here returns 422 with reason<br/>
        /// `oauth_provider`). A Cal.com connection that was made with an API key<br/>
        /// keeps working, and Replace Integration Connection Token still takes a new<br/>
        /// key for it.<br/>
        /// A `provider_key` Fish does not know also returns 422, as do credentials the<br/>
        /// provider refuses: the response carries `reason` (for example<br/>
        /// `not_connected` or `permission_denied`), a `message` you can show and, when<br/>
        /// one input is to blame, its key in `field`. A Freshdesk address that does<br/>
        /// not exist is reason `address_not_found` with field `domain`.<br/>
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
        /// Connect a provider with a token you paste, such as Calendly or Cursor, or<br/>
        /// with the several fields of its form, such as Freshdesk. Fish checks them<br/>
        /// with the provider first, read-only, and stores the secret ones encrypted<br/>
        /// only if the check passes. The connection is created in `workspace_id`, or<br/>
        /// in the default workspace of the API key's owner when you leave it out, and<br/>
        /// comes back without its secrets. A `workspace_id` that is not one of your<br/>
        /// team's returns 404.<br/>
        /// Send a single token as `credential`. Send several fields as `credentials`,<br/>
        /// by the keys in the provider's `credential.fields`: Freshdesk takes `domain`<br/>
        /// and `api_key`. For a form in `credential.alternatives`, add its<br/>
        /// `auth_kind`. Send `credential` or `credentials`, not both. The values that<br/>
        /// are not secret come back in the connection's `fields`.<br/>
        /// A provider whose `auth_kind` in List Integration Providers is<br/>
        /// `oauth2_authorization_code` cannot be created here. Google Calendar and<br/>
        /// Cal.com connect through OAuth: start them with Create Integration<br/>
        /// Authorization (asking for one here returns 422 with reason<br/>
        /// `oauth_provider`). A Cal.com connection that was made with an API key<br/>
        /// keeps working, and Replace Integration Connection Token still takes a new<br/>
        /// key for it.<br/>
        /// A `provider_key` Fish does not know also returns 422, as do credentials the<br/>
        /// provider refuses: the response carries `reason` (for example<br/>
        /// `not_connected` or `permission_denied`), a `message` you can show and, when<br/>
        /// one input is to blame, its key in `field`. A Freshdesk address that does<br/>
        /// not exist is reason `address_not_found` with field `domain`.<br/>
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
        /// Connect a provider with a token you paste, such as Calendly or Cursor, or<br/>
        /// with the several fields of its form, such as Freshdesk. Fish checks them<br/>
        /// with the provider first, read-only, and stores the secret ones encrypted<br/>
        /// only if the check passes. The connection is created in `workspace_id`, or<br/>
        /// in the default workspace of the API key's owner when you leave it out, and<br/>
        /// comes back without its secrets. A `workspace_id` that is not one of your<br/>
        /// team's returns 404.<br/>
        /// Send a single token as `credential`. Send several fields as `credentials`,<br/>
        /// by the keys in the provider's `credential.fields`: Freshdesk takes `domain`<br/>
        /// and `api_key`. For a form in `credential.alternatives`, add its<br/>
        /// `auth_kind`. Send `credential` or `credentials`, not both. The values that<br/>
        /// are not secret come back in the connection's `fields`.<br/>
        /// A provider whose `auth_kind` in List Integration Providers is<br/>
        /// `oauth2_authorization_code` cannot be created here. Google Calendar and<br/>
        /// Cal.com connect through OAuth: start them with Create Integration<br/>
        /// Authorization (asking for one here returns 422 with reason<br/>
        /// `oauth_provider`). A Cal.com connection that was made with an API key<br/>
        /// keeps working, and Replace Integration Connection Token still takes a new<br/>
        /// key for it.<br/>
        /// A `provider_key` Fish does not know also returns 422, as do credentials the<br/>
        /// provider refuses: the response carries `reason` (for example<br/>
        /// `not_connected` or `permission_denied`), a `message` you can show and, when<br/>
        /// one input is to blame, its key in `field`. A Freshdesk address that does<br/>
        /// not exist is reason `address_not_found` with field `domain`.<br/>
        /// Each team can make 30 of these calls per minute; the 31st within the same<br/>
        /// minute returns 429 and the count starts again the next minute.
        /// </summary>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="credential">
        /// The token of a provider that takes a single one. The same as sending it in `credentials` under `token`. Send `credential` or `credentials`, not both.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="credentials">
        /// The values of the provider's connect form by field key (the provider's `credential.fields`). Secret fields are stored encrypted and never returned.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="authKind">
        /// Which of the provider's forms the values are for, when it has `credential.alternatives`. Left out: the provider's own.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="options">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="providerKey">
        /// A provider whose `auth_kind` in List Integration Providers is `api_key`, `bearer_token`, `basic_auth` or `oauth2_client_credentials`, such as `calendly` or `freshdesk`. One that connects through OAuth, such as `google_calendar` and `calcom`, is started with Create Integration Authorization.
        /// </param>
        /// <param name="workspaceId">
        /// The workspace the connection is created in. Defaults to the default workspace of the API key's owner.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsIntegrationsConnectionsCreateResponse> AgentsIntegrationsConnectionsCreateAsync(
            string providerKey,
            string? name = default,
            string? credential = default,
            global::System.Collections.Generic.Dictionary<string, string>? credentials = default,
            string? authKind = default,
            object? options = default,
            string? workspaceId = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}