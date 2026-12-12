#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class IntegrationsAgentsIntegrationsConnectionsDeleteCommandApiCommand
{
    private static Argument<string> ConnectionId { get; } = new(
        name: @"connection-id")
    {
        Description = @"",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-integrations-connections-delete", @"Delete Integration Connection
Delete a connection. It is refused with 409 while any agent's draft config
still has it attached; detach it from those agents first (the 409 names
them). A connection that only a published version still uses can be
deleted, but calls on that version can no longer use its tools, and
rolling back to it is refused with 409. The provider token is not revoked
for connections created with a pasted token; revoke it at the provider.
Deleting is permanent.");
                        command.Arguments.Add(ConnectionId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var connectionId = parseResult.GetRequiredValue(ConnectionId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.Integrations.AgentsIntegrationsConnectionsDeleteAsync(
                                    connectionId: connectionId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}