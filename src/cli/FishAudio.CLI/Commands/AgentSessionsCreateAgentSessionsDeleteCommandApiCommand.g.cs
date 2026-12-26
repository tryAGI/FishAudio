#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentSessionsCreateAgentSessionsDeleteCommandApiCommand
{
    private static Option<global::System.Collections.Generic.IList<string>> SessionIds { get; } = new(
        name: @"--session-ids")
    {
        Description = @"IDs of the sessions to delete, between 1 and 100. One ID deletes one session. An ID listed more than once is handled once.",
        Required = true,
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentSessionsDeleteResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentSessionsDeleteResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-sessions-delete", @"Delete Agent Sessions
Delete sessions of your team together with their transcript, recording
and post-call analysis. Send between 1 and 100 session IDs: one ID deletes
one session, several delete a batch. Deletion cannot be undone.

The call returns 200 with one result per ID, in `results`. Each result
carries an `outcome`: `deleted` (also for a session deleted earlier),
`not_found` (your team has no session with this ID), `in_progress` (the
call, or the work that follows it, is still running: end the session
first or try again shortly) or `failed` (the session was left unchanged,
try again). One session that cannot be deleted does not stop the others.

A deleted session stays in `GET /v1/agent/sessions` and in its `total`.
The list and `GET /v1/agent/sessions/{session_id}` return it with
`conversation_status` `deleted` and `deleted_at` set. It keeps
`session_id`, `agent_id`, `agent_name`, `status`, `source`, `direction`,
`created_at` and `campaign`, and every other field is null or empty. Its recording
and an analysis rerun answer 410. A list filter on a field the deleted
session no longer shows (`conversation_status`, `end_reason`,
`rejection_reason`, `caller_number`, `end_user_id`, `sip_call_id`,
`call_sid`) does not match it. Billing and usage records are kept:
deleting a session does not change what the call cost.");
                        command.Options.Add(SessionIds);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var sessionIds = parseResult.GetRequiredValue(SessionIds);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AgentSessions.CreateAgentSessionsDeleteAsync(
                                    sessionIds: sessionIds,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Results",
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