#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class PhoneNumbersApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"phone-numbers", @"Phone Numbers endpoint commands.");
                         command.Subcommands.Add(PhoneNumbersAgentsPhoneNumbersAvailableListCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsPhoneNumbersCreateCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsPhoneNumbersDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsPhoneNumbersGetCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsPhoneNumbersListCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsPhoneNumbersUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsPhoneNumbersUpdateSipConfigCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsWhatsappAccountsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsWhatsappAccountsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsWhatsappAccountsGetCommandApiCommand.Create());
                         command.Subcommands.Add(PhoneNumbersAgentsWhatsappAccountsListCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}