#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class DoNotCallDeleteAgentDoNotCallByEntryIdCommandApiCommand
{
    private static Argument<string> EntryId { get; } = new(
        name: @"entry-id")
    {
        Description = @"",
    };

    private static Option<string?> WorkspaceId { get; } = new(
        name: @"--workspace-id")
    {
        Description = @"The workspace whose list to use. Required when your team has more than one workspace.",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"delete-agent-do-not-call-by-entry-id", @"Remove Do-Not-Call Entry
Take one entry off the list. Its number can be called again.");
                        command.Arguments.Add(EntryId);
                        command.Options.Add(WorkspaceId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var entryId = parseResult.GetRequiredValue(EntryId);
                        var workspaceId = parseResult.GetValue(WorkspaceId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.DoNotCall.DeleteAgentDoNotCallByEntryIdAsync(
                                    entryId: entryId,
                                    workspaceId: workspaceId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}