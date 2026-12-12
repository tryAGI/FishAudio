#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentDisclosureClipsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"agent-disclosure-clips", @"Agent Disclosure Clips endpoint commands.");
                         command.Subcommands.Add(AgentDisclosureClipsCreateAgentDisclosureClipsCommandApiCommand.Create());
                         command.Subcommands.Add(AgentDisclosureClipsDeleteAgentDisclosureClipsByAssetIdCommandApiCommand.Create());
                         command.Subcommands.Add(AgentDisclosureClipsGetAgentDisclosureClipsCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}