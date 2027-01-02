#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"agents", @"Agents endpoint commands.");
                         command.Subcommands.Add(AgentsAgentsCloneCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsConfigGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsConfigUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsDeploymentsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsGetWidgetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsPublishCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsTestCustomLlmCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsVersionsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsVersionsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsVersionsRollbackCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsAgentsVersionsUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsGetAgentAgentsByAgentIdDataRetentionCommandApiCommand.Create());
                         command.Subcommands.Add(AgentsPutAgentAgentsByAgentIdDataRetentionCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}