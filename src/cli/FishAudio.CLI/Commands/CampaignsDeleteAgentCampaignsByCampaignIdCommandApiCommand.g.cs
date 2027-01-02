#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsDeleteAgentCampaignsByCampaignIdCommandApiCommand
{
    private static Argument<string> CampaignId { get; } = new(
        name: @"campaign-id")
    {
        Description = @"",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"delete-agent-campaigns-by-campaign-id", @"Delete Campaign
Delete a draft, completed or stopped campaign and its contacts. The
sessions of its calls stay.");
                        command.Arguments.Add(CampaignId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var campaignId = parseResult.GetRequiredValue(CampaignId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.Campaigns.DeleteAgentCampaignsByCampaignIdAsync(
                                    campaignId: campaignId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}