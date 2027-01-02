#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentSessionsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"agent-sessions", @"Agent Sessions endpoint commands.");
                         command.Subcommands.Add(AgentSessionsAgentsSessionsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(AgentSessionsAgentsSessionsEndCommandApiCommand.Create());
                         command.Subcommands.Add(AgentSessionsAgentsSessionsGetCommandApiCommand.Create());
                         command.Subcommands.Add(AgentSessionsAgentsSessionsGetRecordingCommandApiCommand.Create());
                         command.Subcommands.Add(AgentSessionsAgentsSessionsListCommandApiCommand.Create());
                         command.Subcommands.Add(AgentSessionsAgentsSessionsListenCommandApiCommand.Create());
                         command.Subcommands.Add(AgentSessionsAgentsSessionsRerunAnalysisCommandApiCommand.Create());
                         command.Subcommands.Add(AgentSessionsCreateAgentSessionsDeleteCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}