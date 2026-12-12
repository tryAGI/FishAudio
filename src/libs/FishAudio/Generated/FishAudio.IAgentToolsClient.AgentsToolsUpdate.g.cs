#nullable enable

namespace FishAudio
{
    public partial interface IAgentToolsClient
    {
        /// <summary>
        /// Update Tool<br/>
        /// Patch tool fields; omitted fields keep their value (null is rejected —<br/>
        /// send an empty string to clear a text field). `headers` replaces the header<br/>
        /// list wholesale, and a header left out is deleted. To change one header,<br/>
        /// take the `headers` that Get Tool returned, change that one and send the<br/>
        /// whole list back: write-only headers (credentials) come back with<br/>
        /// `value: null`, and sending that null keeps the stored value, matched by<br/>
        /// name (case-insensitive) and kind. To replace a credential give its new<br/>
        /// value; to clear it send an empty string. Sending null for a header with<br/>
        /// no stored value of that name and kind returns 422, as does null on a<br/>
        /// header that is not write-only. Attached agents' drafts pick up the change<br/>
        /// immediately; published versions stay frozen until re-published, except<br/>
        /// for credential values: a new authorization_bearer / authorization_basic<br/>
        /// value reaches published versions at their next session, as long as the<br/>
        /// header keeps its name and kind. Calls already in progress keep the value<br/>
        /// they started with.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsToolsUpdateResponse> AgentsToolsUpdateAsync(
            string toolId,

            global::FishAudio.PublicAgentToolUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Tool<br/>
        /// Patch tool fields; omitted fields keep their value (null is rejected —<br/>
        /// send an empty string to clear a text field). `headers` replaces the header<br/>
        /// list wholesale, and a header left out is deleted. To change one header,<br/>
        /// take the `headers` that Get Tool returned, change that one and send the<br/>
        /// whole list back: write-only headers (credentials) come back with<br/>
        /// `value: null`, and sending that null keeps the stored value, matched by<br/>
        /// name (case-insensitive) and kind. To replace a credential give its new<br/>
        /// value; to clear it send an empty string. Sending null for a header with<br/>
        /// no stored value of that name and kind returns 422, as does null on a<br/>
        /// header that is not write-only. Attached agents' drafts pick up the change<br/>
        /// immediately; published versions stay frozen until re-published, except<br/>
        /// for credential values: a new authorization_bearer / authorization_basic<br/>
        /// value reaches published versions at their next session, as long as the<br/>
        /// header keeps its name and kind. Calls already in progress keep the value<br/>
        /// they started with.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsToolsUpdateResponse>> AgentsToolsUpdateAsResponseAsync(
            string toolId,

            global::FishAudio.PublicAgentToolUpdatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Tool<br/>
        /// Patch tool fields; omitted fields keep their value (null is rejected —<br/>
        /// send an empty string to clear a text field). `headers` replaces the header<br/>
        /// list wholesale, and a header left out is deleted. To change one header,<br/>
        /// take the `headers` that Get Tool returned, change that one and send the<br/>
        /// whole list back: write-only headers (credentials) come back with<br/>
        /// `value: null`, and sending that null keeps the stored value, matched by<br/>
        /// name (case-insensitive) and kind. To replace a credential give its new<br/>
        /// value; to clear it send an empty string. Sending null for a header with<br/>
        /// no stored value of that name and kind returns 422, as does null on a<br/>
        /// header that is not write-only. Attached agents' drafts pick up the change<br/>
        /// immediately; published versions stay frozen until re-published, except<br/>
        /// for credential values: a new authorization_bearer / authorization_basic<br/>
        /// value reaches published versions at their next session, as long as the<br/>
        /// header keeps its name and kind. Calls already in progress keep the value<br/>
        /// they started with.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="name">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="description">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="arguments">
        /// Older shape of `parameters`: each entry becomes a required string parameter. Mutually exclusive with `parameters` in one request. Reads return both, `arguments` being the string parameters of the schema.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="parameters">
        /// Call parameters as a JSON Schema object (draft 2020-12): `type: object` (filled in when omitted), `properties`, `required`. Standard meaning throughout: `required` means the key must be present, `type: ["string", "null"]` allows null, `minLength: 1` makes a string non-empty, `enum` and `pattern` constrain the value, `default` fills a key the model left out. Mutually exclusive with `arguments` in one request. A tool created with `parameters` starts in `parameter_mode: strict`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="parameterMode">
        /// Whether the agent runtime checks each call's arguments against `parameters` before running the tool. `legacy` (the default for tools created with `arguments`, and every tool from before this field existed): no check, the model's arguments run as sent. `strict` (the default for tools created with `parameters`): a call that does not satisfy the schema is refused and the model is told to ask the caller for the missing information, and the LLM provider's constrained decoding is turned on where the model supports it (OpenAI models and a custom OpenAI-compatible endpoint receive the tool with `strict: true`, Gemini on the platform's native channel runs validated function calling). Changing `parameters` never changes the mode, and the mode can be changed on its own.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="method">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="url">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="contentType">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="bodyTemplate">
        /// Request body sent for non-GET calls. `{{argument}}`, `{{system.*}}` and custom session variable placeholders are filled in at call time; a missing or null value becomes empty, except outside a JSON string, as described next. When the body's content type is JSON (the default `application/json`, any `+json` type, or a `Content-Type` header saying so), a placeholder inside a JSON string, such as `{"note": "{{note}}"}`, is JSON-escaped, so quotes, backslashes and newlines in the value keep the body valid JSON. A placeholder outside a string, such as `{"count": {{count}}}`, is inserted as is, so it can carry a number, boolean or object; when its value is missing or null it becomes `null`, as in `{"count": null}`, so an optional parameter the agent leaves out keeps the body valid JSON; a template that is only one placeholder sends no body then. Other content types are filled in as is. The body is only this template: parameters are not added on their own. With an empty template a non-GET call sends no body, and a parameter that `url` and `headers` do not reference either never reaches the endpoint.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="headers">
        /// Replaces the whole header list; a header left out is deleted. Send back what Get Tool returned, changed where you want: a write-only header read back with `value: null` keeps its stored value.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="timeoutSeconds">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="errorHandling">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="mockResponses">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="expectsResponse">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="executionMode">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="preToolSpeech">
        /// What the caller hears as this tool starts, when the agent's own reply has not said anything yet. `auto` (the default for a new tool): the platform decides for each call whether a line is worth saying, and the model writes the line when one is said. `static`: the agent says `message` as written (required, one language). `off`: nothing (what a tool created before this field reads as). Applies to blocking webhook tools and to client tools with `expects_response: true`. It is stored but not used for other tools.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsToolsUpdateResponse> AgentsToolsUpdateAsync(
            string toolId,
            string? name = default,
            string? description = default,
            global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookArgumentPayload>? arguments = default,
            object? parameters = default,
            global::FishAudio.PublicAgentToolUpdatePayloadParameterMode? parameterMode = default,
            global::FishAudio.PublicAgentToolUpdatePayloadMethod? method = default,
            string? url = default,
            string? contentType = default,
            string? bodyTemplate = default,
            global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeaderInput>? headers = default,
            int? timeoutSeconds = default,
            global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling? errorHandling = default,
            global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookMockResponsePayload>? mockResponses = default,
            bool? expectsResponse = default,
            global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode? executionMode = default,
            global::FishAudio.AgentToolPreToolSpeech? preToolSpeech = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}