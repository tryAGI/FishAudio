#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class TemplatesApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"templates", @"Templates endpoint commands.");
                         command.Subcommands.Add(TemplatesAgentsTemplatesGetCommandApiCommand.Create());
                         command.Subcommands.Add(TemplatesAgentsTemplatesListCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}