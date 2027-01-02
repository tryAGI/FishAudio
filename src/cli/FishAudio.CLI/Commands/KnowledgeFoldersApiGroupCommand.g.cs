#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class KnowledgeFoldersApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"knowledge-folders", @"Knowledge Folders endpoint commands.");
                         command.Subcommands.Add(KnowledgeFoldersAgentsKnowledgeFoldersCreateCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeFoldersAgentsKnowledgeFoldersDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeFoldersAgentsKnowledgeFoldersListCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeFoldersAgentsKnowledgeFoldersUpdateCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}