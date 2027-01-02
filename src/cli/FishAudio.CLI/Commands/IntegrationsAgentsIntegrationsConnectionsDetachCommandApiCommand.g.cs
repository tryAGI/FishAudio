#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class IntegrationsAgentsIntegrationsConnectionsDetachCommandApiCommand
{
    private static Argument<string> ConnectionId { get; } = new(
        name: @"connection-id")
    {
        Description = @"",
    };

    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-integrations-connections-detach", @"Detach Integration Connection from Agent
Remove a connection from an agent's draft. It is a 404 when the agent does
not have the connection attached (""Integration is not attached to this
agent""), or when the agent is not in the connection's workspace.

This writes the agent's draft: published versions keep the attachment until
you publish again. The draft's `config_hash` changes, so a publish that
still sends the earlier `expected_config_hash` gets a 409.");
                        command.Arguments.Add(ConnectionId);
                        command.Arguments.Add(AgentId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var connectionId = parseResult.GetRequiredValue(ConnectionId);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                await client.Integrations.AgentsIntegrationsConnectionsDetachAsync(
                                    connectionId: connectionId,
                                    agentId: agentId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteSuccessAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}