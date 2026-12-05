#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AuditLogsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"audit-logs", @"Audit Logs endpoint commands.");
                         command.Subcommands.Add(AuditLogsGetAuditLogsCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}