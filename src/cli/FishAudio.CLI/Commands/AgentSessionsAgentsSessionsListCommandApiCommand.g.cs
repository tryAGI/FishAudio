#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentSessionsAgentsSessionsListCommandApiCommand
{
    private static Option<string?> AgentId { get; } = new(
        name: @"--agent-id")
    {
        Description = @"",
    };

    private static Option<string?> Status { get; } = new(
        name: @"--status")
    {
        Description = @"Comma-separated status filter (pending/active/completed/failed/unknown). Default: every status.",
    };

    private static Option<string?> EndReason { get; } = new(
        name: @"--end-reason")
    {
        Description = @"Comma-separated end reason filter (user_hangup/api_hangup/agent_hangup/escalated/conversation_timeout/heartbeat_timeout/agent_join_timeout/internal_error/llm_endpoint_failure/stt_failure/tts_failure/room_join_timeout/cancelled/dial_failed/call_rejected/out_of_credit).",
    };

    private static Option<string?> RejectionReason { get; } = new(
        name: @"--rejection-reason")
    {
        Description = @"Comma-separated rejection reason filter for call_rejected sessions (missing_dynamic_variables/agent_not_published/number_unassigned/number_not_active/out_of_credit/concurrency_limit_exceeded).",
    };

    private static Option<string?> ConversationStatus { get; } = new(
        name: @"--conversation-status")
    {
        Description = @"Comma-separated filter on how the conversation went (active/resolved/escalated/missed/error); a session matches when it is any of the listed ones. Combines with the other filters: a session must match all of them. Each row reports its own `conversation_status`.",
    };

    private static Option<string?> Direction { get; } = new(
        name: @"--direction")
    {
        Description = @"Filter by call direction (inbound/outbound). Sessions predating the field count as inbound.",
    };

    private static Option<string?> CallerNumber { get; } = new(
        name: @"--caller-number")
    {
        Description = @"Exact-match caller E.164 (phone sessions only).",
    };

    private static Option<string?> SipCallId { get; } = new(
        name: @"--sip-call-id")
    {
        Description = @"Exact-match SIP Call-ID of the call's INVITE, for looking up the session behind a carrier CDR entry (phone sessions only).",
    };

    private static Option<string?> EndUserId { get; } = new(
        name: @"--end-user-id")
    {
        Description = @"Exact-match end_user_id set at session creation.",
    };

    private static Option<string?> CallSid { get; } = new(
        name: @"--call-sid")
    {
        Description = @"Exact-match carrier call id (Twilio's CallSid on calls through a Twilio number), the call_sid the conversation_init request carries, for finding the session behind that request.",
    };

    private static Option<string?> CampaignId { get; } = new(
        name: @"--campaign-id")
    {
        Description = @"The calls one outbound campaign placed.",
    };

    private static Option<string?> CreatedAfter { get; } = new(
        name: @"--created-after")
    {
        Description = @"",
    };

    private static Option<string?> CreatedBefore { get; } = new(
        name: @"--created-before")
    {
        Description = @"",
    };

    private static Option<string?> Cursor { get; } = new(
        name: @"--cursor")
    {
        Description = @"",
    };

    private static Option<int?> Page { get; } = new(
        name: @"--page")
    {
        Description = @"1-based page number (offset pagination). Returns total; mutually exclusive with cursor, which deep scans must use.",
    };

    private static Option<bool?> IncludeTotal { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--include-total",
        description: @"Also count the filtered set on the cursor path.");

    private static Option<int?> PageSize { get; } = new(
        name: @"--page-size")
    {
        Description = @"",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsSessionsListResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsSessionsListResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-sessions-list", @"List Agent Sessions
List your team's sessions, newest first. Filter by agent, status,
conversation status, end reason, rejection reason, caller number, SIP
Call-ID, end user ID, call_sid, or creation time. Paginate with `cursor`
(recommended; follow `next_cursor` while `has_more` is true) or with
`page` for offset pagination with a `total` count. The two are mutually
exclusive.");
                        command.Options.Add(AgentId);
                        command.Options.Add(Status);
                        command.Options.Add(EndReason);
                        command.Options.Add(RejectionReason);
                        command.Options.Add(ConversationStatus);
                        command.Options.Add(Direction);
                        command.Options.Add(CallerNumber);
                        command.Options.Add(SipCallId);
                        command.Options.Add(EndUserId);
                        command.Options.Add(CallSid);
                        command.Options.Add(CampaignId);
                        command.Options.Add(CreatedAfter);
                        command.Options.Add(CreatedBefore);
                        command.Options.Add(Cursor);
                        command.Options.Add(Page);
                        command.Options.Add(IncludeTotal);
                        command.Options.Add(PageSize);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var agentId = parseResult.GetValue(AgentId);
                        var status = parseResult.GetValue(Status);
                        var endReason = parseResult.GetValue(EndReason);
                        var rejectionReason = parseResult.GetValue(RejectionReason);
                        var conversationStatus = parseResult.GetValue(ConversationStatus);
                        var direction = parseResult.GetValue(Direction);
                        var callerNumber = parseResult.GetValue(CallerNumber);
                        var sipCallId = parseResult.GetValue(SipCallId);
                        var endUserId = parseResult.GetValue(EndUserId);
                        var callSid = parseResult.GetValue(CallSid);
                        var campaignId = parseResult.GetValue(CampaignId);
                        var createdAfter = parseResult.GetValue(CreatedAfter);
                        var createdBefore = parseResult.GetValue(CreatedBefore);
                        var cursor = parseResult.GetValue(Cursor);
                        var page = parseResult.GetValue(Page);
                        var includeTotal = parseResult.GetValue(IncludeTotal);
                        var pageSize = parseResult.GetValue(PageSize);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AgentSessions.AgentsSessionsListAsync(
                                    agentId: agentId,
                                    status: status,
                                    endReason: endReason,
                                    rejectionReason: rejectionReason,
                                    conversationStatus: conversationStatus,
                                    direction: direction,
                                    callerNumber: callerNumber,
                                    sipCallId: sipCallId,
                                    endUserId: endUserId,
                                    callSid: callSid,
                                    campaignId: campaignId,
                                    createdAfter: createdAfter,
                                    createdBefore: createdBefore,
                                    cursor: cursor,
                                    page: page,
                                    includeTotal: includeTotal,
                                    pageSize: pageSize,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Sessions",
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