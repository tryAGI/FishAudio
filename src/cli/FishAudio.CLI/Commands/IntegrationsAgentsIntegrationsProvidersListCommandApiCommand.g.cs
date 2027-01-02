#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class IntegrationsAgentsIntegrationsProvidersListCommandApiCommand
{


                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsIntegrationsProvidersListResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsIntegrationsProvidersListResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-integrations-providers-list", @"List Integration Providers
List the third-party providers an agent can connect to: how each one
authenticates, what the connect form asks for, the tools it adds to an
agent and the options it offers. `auth_kind` is how a new connection is
made. With `api_key`, `bearer_token`, `basic_auth` or
`oauth2_client_credentials` you send the values of a form in Create
Integration Connection. `credential.fields` lists them, and
`credential.alternatives` the other forms the provider takes. With
`oauth2_authorization_code` the user signs in at the provider, which you
start with Create Integration Authorization. A remote MCP server
(`auth_kind` `mcp`) connects in the dashboard, by its address, and lists
its own tools, so `tools` is empty for it here. A provider that moved from
a token to OAuth keeps its `credential`, for the connections that were
made with a token: they keep working and can still replace it. The
catalogue is short, so it comes back in one page: `has_more` is always
false.");



        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {

                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Integrations.AgentsIntegrationsProvidersListAsync(

                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Providers",
                                        cancellationToken).ConfigureAwait(false))
                                {
                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::FishAudio.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
                                }
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}