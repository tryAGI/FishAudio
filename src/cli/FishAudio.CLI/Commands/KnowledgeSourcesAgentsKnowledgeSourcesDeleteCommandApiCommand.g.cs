#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class KnowledgeSourcesAgentsKnowledgeSourcesDeleteCommandApiCommand
{
    private static Argument<string> SourceId { get; } = new(
        name: @"source-id")
    {
        Description = @"",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-knowledge-sources-delete", @"Delete Knowledge Source
Delete a knowledge source, shared or private. It is archived: reads of it
return 404, and it is taken off the draft of every agent that had it (a
private one, off its own agent's draft). Agents already published keep
using it until they are published again, so a live agent does not change
under you; to take it off a live agent right away, publish that agent
again (any other unpublished changes in its draft go live with it).
`GET /v1/agent/knowledge-sources/{source_id}/agents` lists the agents using
it before you delete.");
                        command.Arguments.Add(SourceId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var sourceId = parseResult.GetRequiredValue(SourceId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.KnowledgeSources.AgentsKnowledgeSourcesDeleteAsync(
                                    sourceId: sourceId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}