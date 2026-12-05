#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentsCreateAgentAgentsByAgentIdVersionsByVersionNumberRollbackCommandApiCommand
{
    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

    private static Argument<int> VersionNumber { get; } = new(
        name: @"version-number")
    {
        Description = @"",
    };

    private static Option<int?> ExpectedLiveVersion { get; } = new(
        name: @"--expected-live-version")
    {
        Description = @"Switch only while this is the live version number. Otherwise 409 with reason `live_changed` and nothing is written.",
    };

    private static Option<string?> Reason { get; } = new(
        name: @"--reason")
    {
        Description = @"Why the live version is moving. Kept on the deployment record.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentAgentsVersionsRollbackResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentAgentsVersionsRollbackResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-agents-by-agent-id-versions-by-version-number-rollback", @"Roll Back To Version
Make a published version the live one: the version new sessions run. The
target can be older or newer than the current live version, so the same
call switches back to the latest version after a rollback.

Nothing is created and the draft is not touched: it keeps its current
content, including unpublished edits (`GET /config` shows a `config_hash`
different from the live version's if they differ). Sessions in progress
keep the version they started on; new sessions and incoming calls use the
target at once. Agent-level settings (name, description, public access,
allowed origins, overridable fields) and data retention are not part of a
version and do not move.

Publishing after a rollback publishes the draft: if it differs from the
live version, a new version is created with the next version_number.

The response is `version` (the live version, `is_live: true`),
`previous_version_number` and `changed`. If the target is already live,
nothing is written and `changed` is `false`. Every change is recorded: see
List Deployments.

The body is optional:
- `expected_live_version` switches only while that is the live version
  number. Take it from List Agent Versions. Otherwise the call returns 409
  with `reason: ""live_changed""` and `live_version_number`. Nothing is
  written.
- `reason` is stored on the deployment record.

409 with `reason: ""missing_references""` means the target version uses
something that no longer exists: a knowledge source (deleted or archived,
or its pinned revision) or an integration connection (deleted). `missing`
lists each as `{type, id}`. Restore it or choose another version; the live
version stays.");
                        command.Arguments.Add(AgentId);
                        command.Arguments.Add(VersionNumber);
                        command.Options.Add(ExpectedLiveVersion);
                        command.Options.Add(Reason);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.CreateAgentAgentsVersionsRollbackRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var versionNumber = parseResult.GetRequiredValue(VersionNumber);
                        var expectedLiveVersion = CliRuntime.WasSpecified(parseResult, ExpectedLiveVersion) ? parseResult.GetValue(ExpectedLiveVersion) : (__requestBase is { } __ExpectedLiveVersionBaseValue ? __ExpectedLiveVersionBaseValue.ExpectedLiveVersion : default);
                        var reason = CliRuntime.WasSpecified(parseResult, Reason) ? parseResult.GetValue(Reason) : (__requestBase is { } __ReasonBaseValue ? __ReasonBaseValue.Reason : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Agents.CreateAgentAgentsByAgentIdVersionsByVersionNumberRollbackAsync(
                                    agentId: agentId,
                                    versionNumber: versionNumber,
                                    expectedLiveVersion: expectedLiveVersion,
                                    reason: reason,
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