#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentTestsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"agent-tests", @"Agent Tests endpoint commands.");
                         command.Subcommands.Add(AgentTestsAgentsTestsAttachCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsBatchesCancelCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsBatchesCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsBatchesGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsBatchesListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsBatchesUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsDetachCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsFoldersCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsFoldersDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsFoldersListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsFoldersUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsRunsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsRunsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsSettingsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsSettingsUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsToolsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentTestsAgentsTestsUpdateCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}