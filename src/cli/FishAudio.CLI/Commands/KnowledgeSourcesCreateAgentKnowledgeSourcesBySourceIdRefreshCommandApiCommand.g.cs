#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class KnowledgeSourcesCreateAgentKnowledgeSourcesBySourceIdRefreshCommandApiCommand
{
    private static Argument<string> SourceId { get; } = new(
        name: @"source-id")
    {
        Description = @"",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentKnowledgeSourcesRefreshResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-knowledge-sources-by-source-id-refresh", @"Refresh Knowledge Source
Read the web page of a source imported with `url` again and store its
text. `last_fetched_at` moves every time. `revision_number` goes up only
when the page's text changed: then every attached agent's draft picks the
new revision up, and published versions keep the revision they pinned
until the agent is published again, exactly as after replacing a file.
The exception is a published version whose config has `follows_latest` true
for this source: its new sessions use the new revision without a publish.
When the text is the same, nothing else changes.

400 for a source made from a file (it has no page to read), and 400 with
the reason when the page cannot be read now, in which case the source
keeps the content it had. A refresh that works also clears
`refresh_error` and restarts a paused automatic refresh. Page imports and
refreshes together are limited to 120 a minute per team (429).");
                        command.Arguments.Add(SourceId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var sourceId = parseResult.GetRequiredValue(SourceId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.KnowledgeSources.CreateAgentKnowledgeSourcesBySourceIdRefreshAsync(
                                    sourceId: sourceId,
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