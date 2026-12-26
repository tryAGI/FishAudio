#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class KnowledgeSourcesApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"knowledge-sources", @"Knowledge Sources endpoint commands.");
                         command.Subcommands.Add(KnowledgeSourcesAgentsKnowledgeSourcesCreateCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeSourcesAgentsKnowledgeSourcesDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeSourcesAgentsKnowledgeSourcesGetCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeSourcesAgentsKnowledgeSourcesListCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeSourcesAgentsKnowledgeSourcesListAgentsCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeSourcesAgentsKnowledgeSourcesUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(KnowledgeSourcesCreateAgentKnowledgeSourcesBySourceIdRefreshCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}