#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"campaigns", @"Campaigns endpoint commands.");
                         command.Subcommands.Add(CampaignsCreateAgentCampaignsCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsCreateAgentCampaignsByCampaignIdContactsCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsCreateAgentCampaignsByCampaignIdOutcomesRejudgeCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsCreateAgentCampaignsByCampaignIdPauseCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsCreateAgentCampaignsByCampaignIdResumeCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsCreateAgentCampaignsByCampaignIdStartCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsCreateAgentCampaignsByCampaignIdStopCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsDeleteAgentCampaignsByCampaignIdCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsDeleteAgentCampaignsByCampaignIdContactsCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsDeleteAgentCampaignsByCampaignIdContactsByContactIdCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsEditAgentCampaignsByCampaignIdCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsGetAgentCampaignsCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsGetAgentCampaignsByCampaignIdCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsGetAgentCampaignsByCampaignIdContactsCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsGetAgentCampaignsByCampaignIdContactsByContactIdCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsGetAgentCampaignsByCampaignIdExportCommandApiCommand.Create());
                         command.Subcommands.Add(CampaignsGetAgentCampaignsByCampaignIdReportCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}