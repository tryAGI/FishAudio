#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsDeleteAgentCampaignsByCampaignIdContactsByContactIdCommandApiCommand
{
    private static Argument<string> CampaignId { get; } = new(
        name: @"campaign-id")
    {
        Description = @"",
    };

    private static Argument<string> ContactId { get; } = new(
        name: @"contact-id")
    {
        Description = @"",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"delete-agent-campaigns-by-campaign-id-contacts-by-contact-id", @"Remove Contact
Place no more calls to a contact. A contact whose call is in
progress is removed when that call ends.");
                        command.Arguments.Add(CampaignId);
                        command.Arguments.Add(ContactId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var campaignId = parseResult.GetRequiredValue(CampaignId);
                        var contactId = parseResult.GetRequiredValue(ContactId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.Campaigns.DeleteAgentCampaignsByCampaignIdContactsByContactIdAsync(
                                    campaignId: campaignId,
                                    contactId: contactId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}