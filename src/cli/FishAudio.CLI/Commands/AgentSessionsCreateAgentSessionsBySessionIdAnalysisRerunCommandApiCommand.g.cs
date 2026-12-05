#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentSessionsCreateAgentSessionsBySessionIdAnalysisRerunCommandApiCommand
{
    private static Argument<string> SessionId { get; } = new(
        name: @"session-id")
    {
        Description = @"",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentSessionsAnalysisRerunResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentSessionsAnalysisRerunResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-sessions-by-session-id-analysis-rerun", @"Rerun Session Analysis
Run the session's post-call analysis again when the first run did not give
you a usable result. There is no request body.

Only an analysis that ended in `error` or `skipped`, one that finished on a
transcript that was still incomplete, or one that is stuck can be rerun. An
analysis is stuck when it has been `queued` for more than 5 minutes, or
`running` for more than 15 minutes (its processing lease has expired). Any
other analysis returns 409. A session whose content has been deleted under the data
retention policy returns 410. A session with no analysis record returns
404 with `Analysis not found`.

The rerun uses the analysis settings that were pinned when the session
started, so changing the agent's analysis settings afterwards does not
change what a rerun produces. An analysis that completed on a full
transcript is rejected with 409.

The call returns 201 with the analysis as it stands right after it was
queued: `status` is usually `queued` and the results are empty. The run
finishes in the background, so poll `GET /v1/agent/sessions/{session_id}`
and read its `analysis` for the outcome. A finished rerun sends the
`call.analyzed` webhook again.

Each team can make 30 of these calls per minute; the 31st within the same
minute returns 429 and the count starts again the next minute.");
                        command.Arguments.Add(SessionId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var sessionId = parseResult.GetRequiredValue(SessionId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AgentSessions.CreateAgentSessionsBySessionIdAnalysisRerunAsync(
                                    sessionId: sessionId,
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