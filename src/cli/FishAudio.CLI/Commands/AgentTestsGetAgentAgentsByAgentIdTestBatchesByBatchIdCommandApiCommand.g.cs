#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentTestsGetAgentAgentsByAgentIdTestBatchesByBatchIdCommandApiCommand
{
    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

    private static Argument<string> BatchId { get; } = new(
        name: @"batch-id")
    {
        Description = @"",
    };

    private static Option<bool?> IncludeRuns { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--include-runs",
        description: @"false leaves the runs out. `runs` is then an empty list and the answer is the counts alone, which is all a poll needs.");

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.GetAgentAgentsTestBatchesResponse7 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.GetAgentAgentsTestBatchesResponse7 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-agent-agents-by-agent-id-test-batches-by-batch-id", @"Get Test Batch
One batch with its counts by run status and, unless `include_runs=false`,
its runs in full. `status` is `running` until every run has finished, then
`completed`. `run_count - queued - running` runs have finished so far.
Once it is completed, list the runs that did not pass with
`GET /v1/agent/test-runs?batch_id=&lt;batch_id&gt;` and `status=failed`,
`status=error` or `status=cancelled`.");
                        command.Arguments.Add(AgentId);
                        command.Arguments.Add(BatchId);
                        command.Options.Add(IncludeRuns);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var batchId = parseResult.GetRequiredValue(BatchId);
                        var includeRuns = parseResult.GetValue(IncludeRuns);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AgentTests.GetAgentAgentsByAgentIdTestBatchesByBatchIdAsync(
                                    agentId: agentId,
                                    batchId: batchId,
                                    includeRuns: includeRuns,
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