#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentSessionsAgentsSessionsCreateCommandApiCommand
{
    private static Option<string?> Origin { get; } = new(
        name: @"--origin")
    {
        Description = @"",
    };

    private static Option<string> AgentId { get; } = new(
        name: @"--agent-id")
    {
        Description = @"",
        Required = true,
    };

    private static Option<string?> NameOption { get; } = new(
        name: @"--name")
    {
        Description = @"",
    };

    private static Option<string?> Timezone { get; } = new(
        name: @"--timezone")
    {
        Description = @"IANA timezone (like `Asia/Tokyo`) for the agent's sense of local date and time in this session. Overrides the agent's configured timezone, which defaults to UTC. Invalid names are rejected with 422.",
    };

    private static Option<string?> ClientTimezone { get; } = new(
        name: @"--client-timezone")
    {
        Description = @"The end user's device timezone as an IANA name (like `Asia/Tokyo`), used as a fallback hint: it applies only when neither `timezone` nor the agent's configured timezone is set, and invalid values are ignored rather than rejected. The Web SDK fills it automatically from the browser for public agents. When your backend creates the session, forward the value from your client.",
    };

    private static Option<global::FishAudio.AgentSessionContextPayload?> Context { get; } = new(
        name: @"--context")
    {
        Description = @"Per-session overrides of the agent's context switches (`context.current_time` in the agent config). A switch you leave out follows the agent.",
    };

    private static Option<object?> DynamicVariables { get; } = new(
        name: @"--dynamic-variables")
    {
        Description = @"",
    };

    private static Option<string?> EndUserId { get; } = new(
        name: @"--end-user-id")
    {
        Description = @"Your identifier for the end user, stored verbatim. Returned on session reads and webhooks, and filterable with `GET /v1/agent/sessions?end_user_id=`.",
    };

    private static Option<object?> Metadata { get; } = new(
        name: @"--metadata")
    {
        Description = @"",
    };

    private static Option<object?> LlmExtraBody { get; } = new(
        name: @"--llm-extra-body")
    {
        Description = @"",
    };

    private static Option<bool?> ToolEvents { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--tool-events",
        description: @"");

    private static Option<bool?> RecordAudio { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--record-audio",
        description: @"");
    private static readonly AgentSessionOverridesPayloadOptionSet OverridesOptions = AgentSessionOverridesPayloadOptionSet.Create(@"overrides");
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
      };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsSessionsCreateResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsSessionsCreateResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-sessions-create", @"Create Agent Session
Start a conversation session with an agent and receive a join token for the
session transport (currently LiveKit WebRTC). Authenticate with an API key to
start sessions with any agent in your team; without credentials only agents
published as public are reachable, and when the agent restricts origins the
request `Origin` must match its allowed origins.

This call only issues the join token. The conversation starts when a client
(the web SDK or the widget) joins with it, so create a session when a user
starts a call, one per call. A session that no client joins before
`expires_at` ends as `failed`.

`language` (and `overrides.language`) accepts `en`, `ja`, `zh`, `ko`, `es`,
`fr`, `de`, `pt`, `it`, `nl`; anything else is 422. Omit it to use the agent's configured
speaking language.

`overrides.asr.model` picks the speech recognition model for this session,
nested like the agent config's `asr` section and with the same values as
`asr.model`. It needs an API key.

`overrides.llm.fallback` replaces the agent's `llm.fallback` for this
session, with the same shape and rules; each `custom` model needs its
`api_key`. It needs an API key and `llm.fallback` in the agent's
`overrides_allowed`.

When every concurrent line of your team is in use the answer is 429 with
`code: concurrency_limit_exceeded`, a `retry_after` in seconds and a
`Retry-After` header. The limit of a pay as you go team grows with its
total top-ups, and burst admits sessions above it.");
                        command.Options.Add(Origin);
                        command.Options.Add(AgentId);
                        command.Options.Add(NameOption);
                        command.Options.Add(Timezone);
                        command.Options.Add(ClientTimezone);
                        command.Options.Add(Context);
                        command.Options.Add(DynamicVariables);
                        command.Options.Add(EndUserId);
                        command.Options.Add(Metadata);
                        command.Options.Add(LlmExtraBody);
                        command.Options.Add(ToolEvents);
                        command.Options.Add(RecordAudio);                        command.Options.Add(OverridesOptions.FirstMessage);
                        command.Options.Add(OverridesOptions.FirstMessagePrompt);
                        command.Options.Add(OverridesOptions.FirstMessageMaxWaitMs);
                        command.Options.Add(OverridesOptions.FirstMessageInterruptible);
                        command.Options.Add(OverridesOptions.SystemPrompt);
                        command.Options.Add(OverridesOptions.VoiceId);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.AgentSessionCreatePayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var origin = parseResult.GetValue(Origin);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var timezone = CliRuntime.WasSpecified(parseResult, Timezone) ? parseResult.GetValue(Timezone) : (__requestBase is { } __TimezoneBaseValue ? __TimezoneBaseValue.Timezone : default);
                        var clientTimezone = CliRuntime.WasSpecified(parseResult, ClientTimezone) ? parseResult.GetValue(ClientTimezone) : (__requestBase is { } __ClientTimezoneBaseValue ? __ClientTimezoneBaseValue.ClientTimezone : default);
                        var context = CliRuntime.WasSpecified(parseResult, Context) ? parseResult.GetValue(Context) : (__requestBase is { } __ContextBaseValue ? __ContextBaseValue.Context : default);
                        var dynamicVariables = CliRuntime.WasSpecified(parseResult, DynamicVariables) ? parseResult.GetValue(DynamicVariables) : (__requestBase is { } __DynamicVariablesBaseValue ? __DynamicVariablesBaseValue.DynamicVariables : default);
                        var endUserId = CliRuntime.WasSpecified(parseResult, EndUserId) ? parseResult.GetValue(EndUserId) : (__requestBase is { } __EndUserIdBaseValue ? __EndUserIdBaseValue.EndUserId : default);
                        var metadata = CliRuntime.WasSpecified(parseResult, Metadata) ? parseResult.GetValue(Metadata) : (__requestBase is { } __MetadataBaseValue ? __MetadataBaseValue.Metadata : default);
                        var llmExtraBody = CliRuntime.WasSpecified(parseResult, LlmExtraBody) ? parseResult.GetValue(LlmExtraBody) : (__requestBase is { } __LlmExtraBodyBaseValue ? __LlmExtraBodyBaseValue.LlmExtraBody : default);
                        var toolEvents = CliRuntime.WasSpecified(parseResult, ToolEvents) ? parseResult.GetValue(ToolEvents) : (__requestBase is { } __ToolEventsBaseValue ? __ToolEventsBaseValue.ToolEvents : default);
                        var recordAudio = CliRuntime.WasSpecified(parseResult, RecordAudio) ? parseResult.GetValue(RecordAudio) : (__requestBase is { } __RecordAudioBaseValue ? __RecordAudioBaseValue.RecordAudio : default);

                        var __OverridesBase = __requestBase is { } __OverridesBaseValue ? __OverridesBaseValue.Overrides : default;                        var overridesFirstMessage = CliRuntime.WasSpecified(parseResult, OverridesOptions.FirstMessage) ? parseResult.GetValue(OverridesOptions.FirstMessage) : (__OverridesBase is { } __OverridesfirstMessageBaseValue ? __OverridesfirstMessageBaseValue.FirstMessage : default);
                        var overridesFirstMessagePrompt = CliRuntime.WasSpecified(parseResult, OverridesOptions.FirstMessagePrompt) ? parseResult.GetValue(OverridesOptions.FirstMessagePrompt) : (__OverridesBase is { } __OverridesfirstMessagePromptBaseValue ? __OverridesfirstMessagePromptBaseValue.FirstMessagePrompt : default);
                        var overridesFirstMessageMaxWaitMs = CliRuntime.WasSpecified(parseResult, OverridesOptions.FirstMessageMaxWaitMs) ? parseResult.GetValue(OverridesOptions.FirstMessageMaxWaitMs) : (__OverridesBase is { } __OverridesfirstMessageMaxWaitMsBaseValue ? __OverridesfirstMessageMaxWaitMsBaseValue.FirstMessageMaxWaitMs : default);
                        var overridesFirstMessageInterruptible = CliRuntime.WasSpecified(parseResult, OverridesOptions.FirstMessageInterruptible) ? parseResult.GetValue(OverridesOptions.FirstMessageInterruptible) : (__OverridesBase is { } __OverridesfirstMessageInterruptibleBaseValue ? __OverridesfirstMessageInterruptibleBaseValue.FirstMessageInterruptible : default);
                        var overridesSystemPrompt = CliRuntime.WasSpecified(parseResult, OverridesOptions.SystemPrompt) ? parseResult.GetValue(OverridesOptions.SystemPrompt) : (__OverridesBase is { } __OverridessystemPromptBaseValue ? __OverridessystemPromptBaseValue.SystemPrompt : default);
                        var overridesVoiceId = CliRuntime.WasSpecified(parseResult, OverridesOptions.VoiceId) ? parseResult.GetValue(OverridesOptions.VoiceId) : (__OverridesBase is { } __OverridesvoiceIdBaseValue ? __OverridesvoiceIdBaseValue.VoiceId : default);
                        var __OverridesSpecified = CliRuntime.WasSpecified(parseResult, OverridesOptions.FirstMessage) || CliRuntime.WasSpecified(parseResult, OverridesOptions.FirstMessagePrompt) || CliRuntime.WasSpecified(parseResult, OverridesOptions.FirstMessageMaxWaitMs) || CliRuntime.WasSpecified(parseResult, OverridesOptions.FirstMessageInterruptible) || CliRuntime.WasSpecified(parseResult, OverridesOptions.SystemPrompt) || CliRuntime.WasSpecified(parseResult, OverridesOptions.VoiceId);
                        var overrides =
                            __OverridesSpecified || __OverridesBase is not null
                                ? new global::FishAudio.AgentSessionOverridesPayload
                                {
	                                FirstMessage = overridesFirstMessage,
                                FirstMessagePrompt = overridesFirstMessagePrompt,
                                FirstMessageMaxWaitMs = overridesFirstMessageMaxWaitMs,
                                FirstMessageInterruptible = overridesFirstMessageInterruptible,
                                SystemPrompt = overridesSystemPrompt,
                                VoiceId = overridesVoiceId,

                                }
                                : __OverridesBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AgentSessions.AgentsSessionsCreateAsync(
                                    origin: origin,
                                    agentId: agentId,
                                    name: name,
                                    timezone: timezone,
                                    clientTimezone: clientTimezone,
                                    context: context,
                                    dynamicVariables: dynamicVariables,
                                    endUserId: endUserId,
                                    metadata: metadata,
                                    llmExtraBody: llmExtraBody,
                                    toolEvents: toolEvents,
                                    recordAudio: recordAudio,
                                    overrides: overrides,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::FishAudio.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}