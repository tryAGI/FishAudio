#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentTestsCreateAgentAgentsByAgentIdTestsRunCommandApiCommand
{
    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

    private static Option<bool?> All { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--all",
        description: @"Set to `true` to run every test attached to the agent. `false` is not accepted. Cannot be combined with `test_ids` or `folder_id`.");

    private static Option<global::System.Collections.Generic.IList<string>?> TestIds { get; } = new(
        name: @"--test-ids")
    {
        Description = @"Run only these tests, which must be attached to the agent. Cannot be combined with `all` or `folder_id`.",
    };

    private static Option<string?> FolderId { get; } = new(
        name: @"--folder-id")
    {
        Description = @"Run only the tests of this test folder that are attached to the agent. Cannot be combined with `all` or `test_ids`.",
    };

    private static Option<int?> RepeatCount { get; } = new(
        name: @"--repeat-count")
    {
        Description = @"Run every selected test this many times in this batch, in place of each test's own repeat count.",
    };

    private static Option<string?> NameOption { get; } = new(
        name: @"--name")
    {
        Description = @"A name for the batch, shown in the run history. 1 to 120 characters after leading and trailing whitespace is removed. Left out or null, the batch has no name. It does not select tests and goes with any of `all`, `test_ids` and `folder_id`.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentAgentsTestsRunResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentAgentsTestsRunResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-agents-by-agent-id-tests-run", @"Run Tests
Start a batch that runs the agent's attached tests against its current
draft, one run per test and repeat. Say which tests with one of `all`,
`test_ids` and `folder_id`. `all` set to `true` runs every attached test,
`test_ids` runs the listed tests, and `folder_id` runs the attached tests
of one test folder. A request that names none of the three still runs
every attached test. That form is deprecated, send `all` set to `true`
instead. Which tests run is settled when the batch starts. A simulation
test repeats
`simulation.repeat_count` times, and a `repeat_count` in the body repeats
every selected test that many times instead. A batch starts at most 1000
runs. Runs are queued and finish in the background, simulations take
minutes. Poll
`GET /v1/agent/agents/{agent_id}/test-batches/{batch_id}?include_runs=false`
until `completed` is true, then gate on the batch's counts. To require
every run to pass, compare `passed` with `run_count`, or require `failed`,
`errors` and `cancelled` all to be 0. A gate on `pass_rate`, which leaves
out runs without a verdict, should also require `cancelled` to be 0. Stop
a batch with
`POST /v1/agent/agents/{agent_id}/test-batches/{batch_id}/cancel`.
A `name` in the body names the batch in the run history, and
`PATCH /v1/agent/agents/{agent_id}/test-batches/{batch_id}` changes it
later.

Each run that ends `passed` or `failed` is billed a platform fee per
agent reply plus the LLM tokens it used. A `next_reply` or `tool` run is
one reply, with the tokens of the agent and, on `next_reply`, of the
judge. A simulation run bills every agent reply, with the tokens of the
agent, the simulated user and the judge. `error` and `cancelled` runs are
not billed. A batch returns 402 when the team has no available Agent
credit and does not have an active, unsuspended contract or an Agent
overdraft exemption. A `folder_id` that is not a folder, or that holds no
test attached to the agent, is a 400.");
                        command.Arguments.Add(AgentId);
                        command.Options.Add(All);
                        command.Options.Add(TestIds);
                        command.Options.Add(FolderId);
                        command.Options.Add(RepeatCount);
                        command.Options.Add(NameOption);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.CreateAgentAgentsTestsRunRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var all = CliRuntime.WasSpecified(parseResult, All) ? parseResult.GetValue(All) : (__requestBase is { } __AllBaseValue ? __AllBaseValue.All : default);
                        var testIds = CliRuntime.WasSpecified(parseResult, TestIds) ? parseResult.GetValue(TestIds) : (__requestBase is { } __TestIdsBaseValue ? __TestIdsBaseValue.TestIds : default);
                        var folderId = CliRuntime.WasSpecified(parseResult, FolderId) ? parseResult.GetValue(FolderId) : (__requestBase is { } __FolderIdBaseValue ? __FolderIdBaseValue.FolderId : default);
                        var repeatCount = CliRuntime.WasSpecified(parseResult, RepeatCount) ? parseResult.GetValue(RepeatCount) : (__requestBase is { } __RepeatCountBaseValue ? __RepeatCountBaseValue.RepeatCount : default);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AgentTests.CreateAgentAgentsByAgentIdTestsRunAsync(
                                    agentId: agentId,
                                    all: all,
                                    testIds: testIds,
                                    folderId: folderId,
                                    repeatCount: repeatCount,
                                    name: name,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Runs",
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