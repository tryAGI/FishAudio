#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AuditLogsGetAuditLogsCommandApiCommand
{
    private static Option<string?> Cursor { get; } = new(
        name: @"--cursor")
    {
        Description = @"The `next_cursor` of the previous call. Omit on the first call; mutually exclusive with `since`.",
    };

    private static Option<string?> Since { get; } = new(
        name: @"--since")
    {
        Description = @"First call only: ISO-8601 instant to start from (inclusive), at most 90 days ago. Defaults to 24 hours ago.",
    };

    private static Option<int?> Limit { get; } = new(
        name: @"--limit")
    {
        Description = @"Events per page (1-1000).",
    };

    private static Option<string?> Category { get; } = new(
        name: @"--category")
    {
        Description = @"Comma-separated categories, e.g. `auth,api_key`.",
    };

    private static Option<string?> ActionOption { get; } = new(
        name: @"--action")
    {
        Description = @"Comma-separated actions, e.g. `auth.sign_in`.",
    };

    private static Option<global::FishAudio.GetAuditLogsOutcome?> Outcome { get; } = new(
        name: @"--outcome")
    {
        Description = @"",
    };

    private static Option<string?> TeamId { get; } = new(
        name: @"--team-id")
    {
        Description = @"Optional: the team you expect the key to belong to. A key always reads its own team; a different value is refused.",
    };

    private static Option<string?> Product { get; } = new(
        name: @"--product")
    {
        Description = @"Optional comma-separated product slugs, e.g. `fish_audio,fish_ai`. Omit to receive events across all products for the team.",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.GetAuditLogsResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.GetAuditLogsResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-audit-logs", @"List audit events
A team's security audit events (sign-ins, API keys, voice models, team
members, self-host deployments) in the order they entered the log, for
a SIEM to poll. Requires an API key created with the `audit_log:read`
scope by an owner or admin of a team with audit logs enabled.

Store `next_cursor` and pass it as `cursor` on the next call; it is set
even when a page is empty. Call again at once while `has_more` is true.
Events appear about 5 minutes after they happen, and the same event can
be returned more than once: deduplicate on `id`.");
                        command.Options.Add(Cursor);
                        command.Options.Add(Since);
                        command.Options.Add(Limit);
                        command.Options.Add(Category);
                        command.Options.Add(ActionOption);
                        command.Options.Add(Outcome);
                        command.Options.Add(TeamId);
                        command.Options.Add(Product);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var cursor = parseResult.GetValue(Cursor);
                        var since = parseResult.GetValue(Since);
                        var limit = parseResult.GetValue(Limit);
                        var category = parseResult.GetValue(Category);
                        var action = parseResult.GetValue(ActionOption);
                        var outcome = parseResult.GetValue(Outcome);
                        var teamId = parseResult.GetValue(TeamId);
                        var product = parseResult.GetValue(Product);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AuditLogs.GetAuditLogsAsync(
                                    cursor: cursor,
                                    since: since,
                                    limit: limit,
                                    category: category,
                                    action: action,
                                    outcome: outcome,
                                    teamId: teamId,
                                    product: product,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Events",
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