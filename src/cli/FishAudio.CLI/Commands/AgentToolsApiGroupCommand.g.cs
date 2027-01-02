#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentToolsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"agent-tools", @"Agent Tools endpoint commands.");
                         command.Subcommands.Add(AgentToolsAgentsToolsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsDeletePreviousSigningSecretCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsDeleteSigningSecretCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsListAgentsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsRotateSigningSecretCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsTestCommandApiCommand.Create());
                         command.Subcommands.Add(AgentToolsAgentsToolsUpdateCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}