#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentsAgentsPublishCommandApiCommand
{
    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

    private static Option<string?> VersionTitle { get; } = new(
        name: @"--version-title")
    {
        Description = @"Optional label shown in the version history.",
    };

    private static Option<string?> VersionDescription { get; } = new(
        name: @"--version-description")
    {
        Description = @"Optional longer note for audit and rollback context.",
    };

    private static Option<string?> ExpectedConfigHash { get; } = new(
        name: @"--expected-config-hash")
    {
        Description = @"Publish only while the draft has this config_hash. Otherwise 409 with reason `draft_changed` and nothing is written.",
    };

    private static Option<global::FishAudio.PublicAgentConfigPatchPayload?> Config { get; } = new(
        name: @"--config")
    {
        Description = @"Draft changes to apply before publishing, same shape as Update Draft Config. The write and the publish succeed or fail together.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsPublishResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsPublishResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"publish", @"Publish Agent
Freeze the current draft into an immutable version and make it the live
configuration for new sessions. Each new version gets the next
version_number. If the draft already matches the live version, no version
is created and the live version comes back with `created: false`. A publish
that creates a version is recorded, see List Deployments.

The response describes what was published:
- `version_number` and `config_hash` identify the version.
- `config` is the configuration exactly as published. Check your
  read-back against it, not against the request you sent.
- `created` tells whether this call made a new version.

Publishing copies the draft as it is stored. It does not change any field.
Writes do normalize some values, see Update Draft Config.

The body is optional:
- `expected_config_hash` publishes only while the draft still has that
  config_hash. Take it from Get Draft Config or Update Draft Config. On a
  mismatch the call returns 409 with `reason: ""draft_changed""` and the
  draft's current `config_hash`. Nothing is written.
- `config` applies draft changes first, in the same shape as Update Draft
  Config. The changes and the publish are one atomic step. If either fails,
  the draft stays as it was.
- With both, `expected_config_hash` is checked against the draft before
  `config` is applied.
- `version_title` and `version_description` label a new version.

An agent with `voice.additional_voices` publishes only when its speech
model, speech recognition model and each language's voice handle every
one of its languages (see Update Draft Config). Otherwise the call returns 422 with
`reason: ""incompatible_languages""` and `problems`, one entry per language
and what blocks it, so a language blocked by two of them has two entries:
`field` (`voice.speaking_language` or `voice.additional_voices`),
`language`, `blocked_by` (`engine`, `asr_model` or `voice`), `blocker`
(the engine, the `asr.model` the agent runs as Get Draft Config reads it,
or the voice name in the way) and a readable `message`. Nothing is
published and the draft, including changes sent in `config`, stays as it
was.

An agent whose `voice.engine` is `live3` with `voice.live3_fallback`
`none` is not published when live3 cannot run its draft: 422 with
`reason: ""live3_setup_unsupported""` when the language is not one live3
speaks, one of live3's own voices meets a language other than English,
or the voice is no Voice Library voice or clone of the workspace.
`mismatches` lists each one as `{reason, detail, message}`. Nothing is
written.");
                        command.Arguments.Add(AgentId);
                        command.Options.Add(VersionTitle);
                        command.Options.Add(VersionDescription);
                        command.Options.Add(ExpectedConfigHash);
                        command.Options.Add(Config);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.AgentsPublishRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var versionTitle = CliRuntime.WasSpecified(parseResult, VersionTitle) ? parseResult.GetValue(VersionTitle) : (__requestBase is { } __VersionTitleBaseValue ? __VersionTitleBaseValue.VersionTitle : default);
                        var versionDescription = CliRuntime.WasSpecified(parseResult, VersionDescription) ? parseResult.GetValue(VersionDescription) : (__requestBase is { } __VersionDescriptionBaseValue ? __VersionDescriptionBaseValue.VersionDescription : default);
                        var expectedConfigHash = CliRuntime.WasSpecified(parseResult, ExpectedConfigHash) ? parseResult.GetValue(ExpectedConfigHash) : (__requestBase is { } __ExpectedConfigHashBaseValue ? __ExpectedConfigHashBaseValue.ExpectedConfigHash : default);
                        var config = CliRuntime.WasSpecified(parseResult, Config) ? parseResult.GetValue(Config) : (__requestBase is { } __ConfigBaseValue ? __ConfigBaseValue.Config : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Agents.AgentsPublishAsync(
                                    agentId: agentId,
                                    versionTitle: versionTitle,
                                    versionDescription: versionDescription,
                                    expectedConfigHash: expectedConfigHash,
                                    config: config,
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