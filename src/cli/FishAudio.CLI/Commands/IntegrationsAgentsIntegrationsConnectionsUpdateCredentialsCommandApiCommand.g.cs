#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class IntegrationsAgentsIntegrationsConnectionsUpdateCredentialsCommandApiCommand
{
    private static Argument<string> ConnectionId { get; } = new(
        name: @"connection-id")
    {
        Description = @"",
    };

    private static Option<string> Credential { get; } = new(
        name: @"--credential")
    {
        Description = @"",
        Required = true,
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-integrations-connections-update-credentials", @"Replace Integration Connection Token
Swap the token of a Cal.com or Calendly connection in place. The
connection keeps its id and stays attached to its agents. Fish checks the
new token with the provider first, read-only: it must belong to the same
provider account, otherwise the call returns 422 with reason
`account_mismatch` and the old token stays. A Google Calendar connection
has no token to replace: it returns 422 with reason `oauth_connection`;
reconnect it in the dashboard. A connection of another team returns 404.

Each team can make 30 of these calls per minute; the 31st within the same
minute returns 429 and the count starts again the next minute.");
                        command.Arguments.Add(ConnectionId);
                        command.Options.Add(Credential);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var connectionId = parseResult.GetRequiredValue(ConnectionId);
                        var credential = parseResult.GetRequiredValue(Credential);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Integrations.AgentsIntegrationsConnectionsUpdateCredentialsAsync(
                                    connectionId: connectionId,
                                    credential: credential,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::FishAudio.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}