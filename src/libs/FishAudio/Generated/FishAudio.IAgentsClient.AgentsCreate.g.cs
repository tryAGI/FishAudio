#nullable enable

namespace FishAudio
{
    public partial interface IAgentsClient
    {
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
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsCreateResponse> AgentsCreateAsync(

            global::FishAudio.PublicAgentCreatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.AgentsCreateResponse>> AgentsCreateAsResponseAsync(

            global::FishAudio.PublicAgentCreatePayload request,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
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
        global::System.Threading.Tasks.Task<global::FishAudio.AgentsCreateResponse> AgentsCreateAsync(
            string name,
            string? expectedWorkspaceId = default,
            string? importId = default,
            string? description = default,
            global::FishAudio.PublicAgentCreateTemplate? template = default,
            global::FishAudio.PublicAgentConfigPatchPayload? config = default,
            global::FishAudio.AvatarVariant17? avatar = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}