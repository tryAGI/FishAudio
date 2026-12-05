#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"agents", @"Agents endpoint commands.");
                         command.Subcommands.Add(AgentsCreateAgentAgentsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentAgentsByAgentIdCloneCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentAgentsByAgentIdLlmCustomTestCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentAgentsByAgentIdPublishCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsCreateAgentAgentsByAgentIdVersionsByVersionNumberRollbackCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsDeleteAgentAgentsByAgentIdCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsEditAgentAgentsByAgentIdCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsEditAgentAgentsByAgentIdConfigCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsEditAgentAgentsByAgentIdVersionsByVersionNumberCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAgentsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAgentsByAgentIdCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAgentsByAgentIdConfigCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAgentsByAgentIdDeploymentsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAgentsByAgentIdVersionsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAgentsByAgentIdVersionsByVersionNumberCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAgentsByAgentIdWidgetCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}