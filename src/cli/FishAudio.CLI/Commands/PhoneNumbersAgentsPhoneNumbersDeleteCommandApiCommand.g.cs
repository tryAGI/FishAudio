#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class PhoneNumbersAgentsPhoneNumbersDeleteCommandApiCommand
{
    private static Argument<string> PhoneNumberId { get; } = new(
        name: @"phone-number-id")
    {
        Description = @"",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-phone-numbers-delete", @"Release Phone Number
Release a number back to the provider's inventory and stop its monthly
fee. What was already paid is not refunded. This is irreversible: anyone — including other platforms — can
buy the number afterwards, so callers who saved it may reach a stranger.
The number disappears from this API immediately. 409 while a SIP config
update of an imported number is still running, retry shortly.");
                        command.Arguments.Add(PhoneNumberId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var phoneNumberId = parseResult.GetRequiredValue(PhoneNumberId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.PhoneNumbers.AgentsPhoneNumbersDeleteAsync(
                                    phoneNumberId: phoneNumberId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}