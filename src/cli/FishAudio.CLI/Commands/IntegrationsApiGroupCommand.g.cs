#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class IntegrationsApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"integrations", @"Integrations endpoint commands.");
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsConnectionsAttachCommandApiCommand.Create());
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsConnectionsCreateCommandApiCommand.Create());
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsConnectionsDeleteCommandApiCommand.Create());
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsConnectionsDetachCommandApiCommand.Create());
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsConnectionsGetCommandApiCommand.Create());
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsConnectionsListCommandApiCommand.Create());
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsConnectionsUpdateCommandApiCommand.Create());
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsConnectionsUpdateCredentialsCommandApiCommand.Create());
                         command.Subcommands.Add(IntegrationsAgentsIntegrationsProvidersListCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}