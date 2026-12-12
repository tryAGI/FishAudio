#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class PhoneNumbersAgentsWhatsappAccountsDeleteCommandApiCommand
{
    private static Argument<string> AccountId { get; } = new(
        name: @"account-id")
    {
        Description = @"",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-whatsapp-accounts-delete", @"Disconnect WhatsApp Account
Disconnect a WhatsApp account: every number under it is released at once
and the account is revoked (its WABA subscription is cancelled and both
stored secrets are erased). This cannot be undone: to use the numbers
again, connect them anew. The account and its numbers disappear from this
API immediately. 404 for an account that does not exist, belongs to
another team, or was already disconnected.");
                        command.Arguments.Add(AccountId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var accountId = parseResult.GetRequiredValue(AccountId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.PhoneNumbers.AgentsWhatsappAccountsDeleteAsync(
                                    accountId: accountId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}