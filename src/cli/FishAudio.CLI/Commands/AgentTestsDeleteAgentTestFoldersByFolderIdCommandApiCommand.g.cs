#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentTestsDeleteAgentTestFoldersByFolderIdCommandApiCommand
{
    private static Argument<string> FolderId { get; } = new(
        name: @"folder-id")
    {
        Description = @"",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"delete-agent-test-folders-by-folder-id", @"Delete Test Folder
Delete a folder, empty or not. The tests inside it are not deleted. They
are taken out of the folder (`folder_id` becomes null) and stay attached
to their agents.");
                        command.Arguments.Add(FolderId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var folderId = parseResult.GetRequiredValue(FolderId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.AgentTests.DeleteAgentTestFoldersByFolderIdAsync(
                                    folderId: folderId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}