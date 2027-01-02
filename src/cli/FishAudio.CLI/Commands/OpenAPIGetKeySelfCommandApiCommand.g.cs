#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class OpenAPIGetKeySelfCommandApiCommand
{
    private static Option<bool?> IncludeAgentContext { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--include-agent-context",
        description: @"Resolve the team name and the key owner's effective workspace for creating agents. Requires agents:read, agents:write or any agents.<area> scope (such as agents.config:read) for these extra fields.");

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.GetKeySelfResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.GetKeySelfResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-key-self", @"Introspect the calling API key.
Accepts any valid Fish API key (classic or scoped) without requiring any
extra scope. Returns key metadata, granted scopes, and current-period
spend-limit state when a spend limit is configured.");
                        command.Options.Add(IncludeAgentContext);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var includeAgentContext = parseResult.GetValue(IncludeAgentContext);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.OpenAPI.GetKeySelfAsync(
                                    includeAgentContext: includeAgentContext,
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