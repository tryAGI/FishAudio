#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentTestsCreateAgentAgentsByAgentIdTestBatchesByBatchIdCancelCommandApiCommand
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentAgentsTestBatchesCancelResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-agents-by-agent-id-test-batches-by-batch-id-cancel", @"Cancel Test Batch
Cancel the runs of a batch that have not started. Send no body. Runs in
status `queued` end as `cancelled`, with the time of the cancel as their
`finished_at`, and are not billed. Runs in progress are not interrupted.
They finish with their result and are billed, and the batch turns
`completed` once they have. The answer is the batch with its counts after
the cancel and an empty `runs`. Cancelling a batch that has completed, or
that has no queued run left, changes nothing and answers 200.

Cancelled runs are counted in the batch's `cancelled`, not in `errors`,
so a gate on a batch's counts has to look at `cancelled` as well. A
batch that was cancelled before anything failed has `failed` and
`errors` both 0.");
                        command.Arguments.Add(AgentId);
                        command.Arguments.Add(BatchId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var batchId = parseResult.GetRequiredValue(BatchId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AgentTests.CreateAgentAgentsByAgentIdTestBatchesByBatchIdCancelAsync(
                                    agentId: agentId,
                                    batchId: batchId,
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