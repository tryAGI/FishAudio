#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class IntegrationsAgentsIntegrationsConnectionsAttachCommandApiCommand
{
    private static Argument<string> ConnectionId { get; } = new(
        name: @"connection-id")
    {
        Description = @"",
    };

    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> EnabledTools { get; } = new(
        name: @"--enabled-tools")
    {
        Description = @"",
    };

    private static Option<bool?> ConfirmBeforeWrite { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--confirm-before-write",
        description: @"");

    private static Option<global::FishAudio.AgentIntegrationPreToolSpeech?> PreToolSpeech { get; } = new(
        name: @"--pre-tool-speech")
    {
        Description = @"What the caller hears as one of this attachment's tools starts, one setting for all of them. `auto` (the default for a new attachment): the platform decides for each call whether a line is worth saying, and the model writes the line when one is said. `off`: nothing (what an attachment made before this field reads as).",
    };

    private static Option<object?> Settings { get; } = new(
        name: @"--settings")
    {
        Description = @"",
    };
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsIntegrationsConnectionsAttachResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsIntegrationsConnectionsAttachResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-integrations-connections-attach", @"Attach Integration Connection to Agent
Attach a connection to an agent, or change the settings of an attachment
the agent already has. The agent must be in the connection's workspace,
otherwise it is a 404 ""Agent not found"".

A new attachment starts from defaults for the fields you leave out: the
provider's default tools enabled, `confirm_before_write` true and
`pre_tool_speech` `{""mode"": ""auto""}`. For an existing attachment only the
fields you send change; `settings` is merged into the stored settings.
Send `{}` to attach with all defaults. A null value is rejected (omit the
field to keep it), and so are unknown tool names and
`pre_tool_speech.mode: ""static""`.

This writes the agent's draft, like the config PATCH: calls use the
attachment after you publish the agent. The draft's `config_hash` changes,
so a publish that still sends the earlier `expected_config_hash` gets a
409. Read what an agent has attached from `tools.integrations` in its
config.");
                        command.Arguments.Add(ConnectionId);
                        command.Arguments.Add(AgentId);
                        command.Options.Add(EnabledTools);
                        command.Options.Add(ConfirmBeforeWrite);
                        command.Options.Add(PreToolSpeech);
                        command.Options.Add(Settings);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.PublicIntegrationAttachPayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var connectionId = parseResult.GetRequiredValue(ConnectionId);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var enabledTools = CliRuntime.WasSpecified(parseResult, EnabledTools) ? parseResult.GetValue(EnabledTools) : (__requestBase is { } __EnabledToolsBaseValue ? __EnabledToolsBaseValue.EnabledTools : default);
                        var confirmBeforeWrite = CliRuntime.WasSpecified(parseResult, ConfirmBeforeWrite) ? parseResult.GetValue(ConfirmBeforeWrite) : (__requestBase is { } __ConfirmBeforeWriteBaseValue ? __ConfirmBeforeWriteBaseValue.ConfirmBeforeWrite : default);
                        var preToolSpeech = CliRuntime.WasSpecified(parseResult, PreToolSpeech) ? parseResult.GetValue(PreToolSpeech) : (__requestBase is { } __PreToolSpeechBaseValue ? __PreToolSpeechBaseValue.PreToolSpeech : default);
                        var settings = CliRuntime.WasSpecified(parseResult, Settings) ? parseResult.GetValue(Settings) : (__requestBase is { } __SettingsBaseValue ? __SettingsBaseValue.Settings : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Integrations.AgentsIntegrationsConnectionsAttachAsync(
                                    connectionId: connectionId,
                                    agentId: agentId,
                                    enabledTools: enabledTools,
                                    confirmBeforeWrite: confirmBeforeWrite,
                                    preToolSpeech: preToolSpeech,
                                    settings: settings,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"EnabledTools",
                                        cancellationToken).ConfigureAwait(false))
                                {
                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::FishAudio.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
                                }
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}