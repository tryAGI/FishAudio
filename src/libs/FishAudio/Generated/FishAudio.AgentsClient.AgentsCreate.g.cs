
#nullable enable

namespace FishAudio
{
    public partial class AgentsClient
    {


        private static readonly global::FishAudio.EndPointSecurityRequirement s_AgentsCreateSecurityRequirement0 =
            new global::FishAudio.EndPointSecurityRequirement
            {
                Authorizations = new global::FishAudio.EndPointAuthorizationRequirement[]
                {                    new global::FishAudio.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::FishAudio.EndPointSecurityRequirement[] s_AgentsCreateSecurityRequirements =
            new global::FishAudio.EndPointSecurityRequirement[]
            {                s_AgentsCreateSecurityRequirement0,
            };
        partial void PrepareAgentsCreateArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::FishAudio.PublicAgentCreatePayload request);
        partial void PrepareAgentsCreateRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::FishAudio.PublicAgentCreatePayload request);
        partial void ProcessAgentsCreateResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessAgentsCreateResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Create Agent<br/>
        /// Create an agent, optionally with its full initial configuration inline —<br/>
        /// one call provisions a ready-to-publish agent. The agent starts as a draft:<br/>
        /// publish it before creating sessions with it.<br/>
        /// Send `template` to start from a published template (see<br/>
        /// `GET /v1/agent/templates`). The config is laid in this order, each layer<br/>
        /// over the one before it, the way `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// applies a body: the platform defaults, the template's config in<br/>
        /// `template.language` (`en` when omitted), then the `config` of this request.<br/>
        /// A setting you send in `config` replaces the template's setting; a list<br/>
        /// replaces the whole list; `variables.defaults` replaces the whole map; the<br/>
        /// objects `llm.custom`, `llm.fallback` and `webhooks.conversation_init` are<br/>
        /// replaced whole. The values in `template.fields` are then written into<br/>
        /// `variables.defaults` one key at a time, over any default of the same name;<br/>
        /// an optional field you leave out is written as an empty string, so its<br/>
        /// `{{placeholder}}` renders as empty text instead of being read out as<br/>
        /// written. The result goes through the same checks as a `config` sent<br/>
        /// without a template, before anything is created. The agent records the<br/>
        /// template's key and current version, which every read of the agent returns<br/>
        /// as `template`.<br/>
        /// A create that fails leaves no agent behind. Errors: 422 when the template<br/>
        /// does not exist or is not published, has no content in the language (the<br/>
        /// message lists the languages it has), when `fields` has a key the template<br/>
        /// does not declare or leaves a required field out or blank, and when the<br/>
        /// laid config is not valid. 409 when `template.version` is sent and is not<br/>
        /// the template's current version (the message has the current one); only the<br/>
        /// latest version is supported for now, and earlier versions will be<br/>
        /// supported later.<br/>
        /// The console adds a few rules of its own when it creates an agent from a<br/>
        /// template: it sets `voice.speaking_language` and the summary language to<br/>
        /// the conversation language, switches `voice.engine` to `fish_tts` for a<br/>
        /// language Live 3 does not support, picks a voice for the language when the<br/>
        /// template names none, sets `first_message_mode` to `fixed` when there is a<br/>
        /// first message and no mode, and fills in `company_name`-like fields. This<br/>
        /// endpoint does not: write what you want in `config`. For example, a<br/>
        /// template used in `zh` without `voice.speaking_language` set in `config`<br/>
        /// makes an agent that listens and speaks in the default `en`. The<br/>
        /// template's test cases are not created either; take them from the template<br/>
        /// and create them with `POST /v1/agent/tests`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "name": "Receptionist",<br/>
        ///     "description": "Handles inbound calls.",<br/>
        ///     "config": {<br/>
        ///       "prompt": {<br/>
        ///         "system_prompt": "You are the receptionist for Fish Dental."<br/>
        ///       },<br/>
        ///       "voice": {<br/>
        ///         "voice_id": "&lt;voice-model-id&gt;",<br/>
        ///         "speaking_language": "en"<br/>
        ///       }<br/>
        ///     }<br/>
        ///   }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AgentsCreateResponse> AgentsCreateAsync(

            global::FishAudio.PublicAgentCreatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await AgentsCreateAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Create Agent<br/>
        /// Create an agent, optionally with its full initial configuration inline —<br/>
        /// one call provisions a ready-to-publish agent. The agent starts as a draft:<br/>
        /// publish it before creating sessions with it.<br/>
        /// Send `template` to start from a published template (see<br/>
        /// `GET /v1/agent/templates`). The config is laid in this order, each layer<br/>
        /// over the one before it, the way `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// applies a body: the platform defaults, the template's config in<br/>
        /// `template.language` (`en` when omitted), then the `config` of this request.<br/>
        /// A setting you send in `config` replaces the template's setting; a list<br/>
        /// replaces the whole list; `variables.defaults` replaces the whole map; the<br/>
        /// objects `llm.custom`, `llm.fallback` and `webhooks.conversation_init` are<br/>
        /// replaced whole. The values in `template.fields` are then written into<br/>
        /// `variables.defaults` one key at a time, over any default of the same name;<br/>
        /// an optional field you leave out is written as an empty string, so its<br/>
        /// `{{placeholder}}` renders as empty text instead of being read out as<br/>
        /// written. The result goes through the same checks as a `config` sent<br/>
        /// without a template, before anything is created. The agent records the<br/>
        /// template's key and current version, which every read of the agent returns<br/>
        /// as `template`.<br/>
        /// A create that fails leaves no agent behind. Errors: 422 when the template<br/>
        /// does not exist or is not published, has no content in the language (the<br/>
        /// message lists the languages it has), when `fields` has a key the template<br/>
        /// does not declare or leaves a required field out or blank, and when the<br/>
        /// laid config is not valid. 409 when `template.version` is sent and is not<br/>
        /// the template's current version (the message has the current one); only the<br/>
        /// latest version is supported for now, and earlier versions will be<br/>
        /// supported later.<br/>
        /// The console adds a few rules of its own when it creates an agent from a<br/>
        /// template: it sets `voice.speaking_language` and the summary language to<br/>
        /// the conversation language, switches `voice.engine` to `fish_tts` for a<br/>
        /// language Live 3 does not support, picks a voice for the language when the<br/>
        /// template names none, sets `first_message_mode` to `fixed` when there is a<br/>
        /// first message and no mode, and fills in `company_name`-like fields. This<br/>
        /// endpoint does not: write what you want in `config`. For example, a<br/>
        /// template used in `zh` without `voice.speaking_language` set in `config`<br/>
        /// makes an agent that listens and speaks in the default `en`. The<br/>
        /// template's test cases are not created either; take them from the template<br/>
        /// and create them with `POST /v1/agent/tests`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/agent/agents \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'Content-Type: application/json' \<br/>
        ///   --data '{<br/>
        ///     "name": "Receptionist",<br/>
        ///     "description": "Handles inbound calls.",<br/>
        ///     "config": {<br/>
        ///       "prompt": {<br/>
        ///         "system_prompt": "You are the receptionist for Fish Dental."<br/>
        ///       },<br/>
        ///       "voice": {<br/>
        ///         "voice_id": "&lt;voice-model-id&gt;",<br/>
        ///         "speaking_language": "en"<br/>
        ///       }<br/>
        ///     }<br/>
        ///   }'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsCreateResponse>> AgentsCreateAsResponseAsync(

            global::FishAudio.PublicAgentCreatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareAgentsCreateArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_AgentsCreateSecurityRequirements,
                operationName: "AgentsCreateAsync");

            using var __timeoutCancellationTokenSource = global::FishAudio.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::FishAudio.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::FishAudio.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::FishAudio.PathBuilder(
                                path: "/v1/agent/agents",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareAgentsCreateRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsCreate",
                                methodName: "AgentsCreateAsync",
                                pathTemplate: "\"/v1/agent/agents\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::FishAudio.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsCreate",
                                methodName: "AgentsCreateAsync",
                                pathTemplate: "\"/v1/agent/agents\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::FishAudio.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::FishAudio.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsCreate",
                                methodName: "AgentsCreateAsync",
                                pathTemplate: "\"/v1/agent/agents\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessAgentsCreateResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsCreate",
                                methodName: "AgentsCreateAsync",
                                pathTemplate: "\"/v1/agent/agents\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AgentsCreate",
                                methodName: "AgentsCreateAsync",
                                pathTemplate: "\"/v1/agent/agents\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // No permission -- see authorization schemes
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.AgentsCreateResponse2? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.AgentsCreateResponse2.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.AgentsCreateResponse2.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsCreateResponse2>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Request forbidden -- authorization will not help
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.AgentsCreateResponse3? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.AgentsCreateResponse3.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.AgentsCreateResponse3.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsCreateResponse3>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Request conflict
                            if ((int)__response.StatusCode == 409)
                            {
                                string? __content_409 = null;
                                global::System.Exception? __exception_409 = null;
                                global::FishAudio.AgentsCreateResponse4? __value_409 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.AgentsCreateResponse4.FromJson(__content_409, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_409 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_409 = __content_409 is not { Length: > 0 } ? null : global::FishAudio.AgentsCreateResponse4.FromJson(__content_409, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_409 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsCreateResponse4>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_409 is { Length: > 0 } ? __content_409 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_409,
                                    responseBody: __content_409,
                                    responseObject: __value_409,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::FishAudio.AgentsCreateResponse5? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::FishAudio.AgentsCreateResponse5.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::FishAudio.AgentsCreateResponse5.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.AgentsCreateResponse5>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessAgentsCreateResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::FishAudio.AgentsCreateResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsCreateResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::FishAudio.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::FishAudio.AgentsCreateResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsCreateResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::FishAudio.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Create Agent<br/>
        /// Create an agent, optionally with its full initial configuration inline —<br/>
        /// one call provisions a ready-to-publish agent. The agent starts as a draft:<br/>
        /// publish it before creating sessions with it.<br/>
        /// Send `template` to start from a published template (see<br/>
        /// `GET /v1/agent/templates`). The config is laid in this order, each layer<br/>
        /// over the one before it, the way `PATCH /v1/agent/agents/{agent_id}/config`<br/>
        /// applies a body: the platform defaults, the template's config in<br/>
        /// `template.language` (`en` when omitted), then the `config` of this request.<br/>
        /// A setting you send in `config` replaces the template's setting; a list<br/>
        /// replaces the whole list; `variables.defaults` replaces the whole map; the<br/>
        /// objects `llm.custom`, `llm.fallback` and `webhooks.conversation_init` are<br/>
        /// replaced whole. The values in `template.fields` are then written into<br/>
        /// `variables.defaults` one key at a time, over any default of the same name;<br/>
        /// an optional field you leave out is written as an empty string, so its<br/>
        /// `{{placeholder}}` renders as empty text instead of being read out as<br/>
        /// written. The result goes through the same checks as a `config` sent<br/>
        /// without a template, before anything is created. The agent records the<br/>
        /// template's key and current version, which every read of the agent returns<br/>
        /// as `template`.<br/>
        /// A create that fails leaves no agent behind. Errors: 422 when the template<br/>
        /// does not exist or is not published, has no content in the language (the<br/>
        /// message lists the languages it has), when `fields` has a key the template<br/>
        /// does not declare or leaves a required field out or blank, and when the<br/>
        /// laid config is not valid. 409 when `template.version` is sent and is not<br/>
        /// the template's current version (the message has the current one); only the<br/>
        /// latest version is supported for now, and earlier versions will be<br/>
        /// supported later.<br/>
        /// The console adds a few rules of its own when it creates an agent from a<br/>
        /// template: it sets `voice.speaking_language` and the summary language to<br/>
        /// the conversation language, switches `voice.engine` to `fish_tts` for a<br/>
        /// language Live 3 does not support, picks a voice for the language when the<br/>
        /// template names none, sets `first_message_mode` to `fixed` when there is a<br/>
        /// first message and no mode, and fills in `company_name`-like fields. This<br/>
        /// endpoint does not: write what you want in `config`. For example, a<br/>
        /// template used in `zh` without `voice.speaking_language` set in `config`<br/>
        /// makes an agent that listens and speaks in the default `en`. The<br/>
        /// template's test cases are not created either; take them from the template<br/>
        /// and create them with `POST /v1/agent/tests`.
        /// </summary>
        /// <param name="expectedWorkspaceId">
        /// Guard creation against a changed default workspace. A mismatch returns 409 before writing.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="importId">
        /// Optional random 32-character lowercase hex transfer ID. Reuse for retries. Only one agent can be created for this ID per team. Replays return 409. After a timeout, GET the first 32 hex digits of SHA-256 of the UTF-8 string agent-import-v1:{team_id}:{import_id} as the agent ID and verify the draft.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="template">
        /// Start from a published template. The agent's config is laid in this order, each layer over the one before: the platform defaults, the template's `config` in `template.language`, then this request's `config` (a setting you send replaces the template's setting, a list replaces the whole list, `variables.defaults` replaces the whole map, and `llm.custom`, `llm.fallback` and `webhooks.conversation_init` are replaced whole; a `null` means what it means in the config PATCH, which is to leave the template's value except where the PATCH clears the setting). The field values in `template.fields` are written into `variables.defaults` last, key by key. The result goes through the same checks as a `config` sent without a template, before anything is created. The agent records `{key, version}` and returns it as `template`. The console's own rules (speaking language, engine, voice, opener mode, summary language) are not added: write them in `config`. The template's test cases are not created.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="config">
        /// Optional initial draft configuration, applied atop the platform defaults (and atop the template's config, when `template` is sent); one call provisions a fully configured agent.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="avatar">
        /// Optional custom avatar for the agent: either a two-color gradient orb or an HTTPS image URL. Omit or send null for the default avatar.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AgentsCreateResponse> AgentsCreateAsync(
            string name,
            string? expectedWorkspaceId = default,
            string? importId = default,
            string? description = default,
            global::FishAudio.PublicAgentCreateTemplate? template = default,
            global::FishAudio.PublicAgentConfigPatchPayload? config = default,
            global::FishAudio.AvatarVariant17? avatar = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::FishAudio.PublicAgentCreatePayload
            {
                ExpectedWorkspaceId = expectedWorkspaceId,
                ImportId = importId,
                Name = name,
                Description = description,
                Template = template,
                Config = config,
                Avatar = avatar,
            };

            return await AgentsCreateAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}