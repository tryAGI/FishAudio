#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class DoNotCallApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"do-not-call", @"Do Not Call endpoint commands.");
                         command.Subcommands.Add(DoNotCallCreateAgentDoNotCallCommandApiCommand.Create());
                         command.Subcommands.Add(DoNotCallCreateAgentDoNotCallRemoveCommandApiCommand.Create());
                         command.Subcommands.Add(DoNotCallDeleteAgentDoNotCallByEntryIdCommandApiCommand.Create());
                         command.Subcommands.Add(DoNotCallGetAgentDoNotCallCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}