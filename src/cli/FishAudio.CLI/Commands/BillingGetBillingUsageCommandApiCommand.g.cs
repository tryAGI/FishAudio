#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class BillingGetBillingUsageCommandApiCommand
{
    private static Option<string?> From { get; } = new(
        name: @"--from")
    {
        Description = @"Inclusive start UTC date (`YYYY-MM-DD`). Defaults to 29 days before `to` (a 30-day window). Lookback is limited to 730 days.",
    };

    private static Option<string?> To { get; } = new(
        name: @"--to")
    {
        Description = @"Inclusive end UTC date (`YYYY-MM-DD`). Defaults to today (UTC). Maximum range is 90 days.",
    };

    private static Option<global::FishAudio.GetBillingUsageGroupBy?> GroupBy { get; } = new(
        name: @"--group-by")
    {
        Description = @"Breakdown granularity within each day: `sku` (per model/SKU, default) or `product` (rolled up per product family).",
    };

    private static Option<string?> Product { get; } = new(
        name: @"--product")
    {
        Description = @"Optional comma-separated product filter, e.g. `tts,asr`.",
    };

    private static Option<string?> Model { get; } = new(
        name: @"--model")
    {
        Description = @"Optional comma-separated canonical model filter, e.g. `s3-pro,s2-pro`.",
    };

    private static Option<bool?> IncludeEmptyDays { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--include-empty-days",
        description: @"When true (default), emit a zero-cost day object for every UTC date in `[from, to]` with no usage.");

    private static Option<string?> TeamId { get; } = new(
        name: @"--team-id")
    {
        Description = @"Optional team assertion. An API key always reads its own team; passing a different `team_id` returns `403 team_mismatch`.",
    };

    private static Option<string?> XTeamId { get; } = new(
        name: @"--x-team-id")
    {
        Description = @"Optional team ID header for session callers; for API keys, if supplied it must match the key's team.",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.GetBillingUsageResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.GetBillingUsageResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-billing-usage", @"Get daily billing usage and cost breakdown
Returns account-wide daily UTC usage costs in USD dollars broken down by
model/SKU (or product) for the authenticated team across all API keys.

Requires an API key with the `billing:read` scope (or a classic key held by
an active `owner`, `admin`, or `billing` team member). `cost_usd` reflects
metered usage valued at effective rates (after refunds and contracted, tier,
or promotional discounts), before credit packages or prepaid balance, with
funding broken out into `covered_by_credits_usd`, `paid_from_balance_usd`,
`overage_usd`, and `net_of_credits_usd`.

Past days may be restated due to refunds, late usage settlement, or credit
adjustments; scheduled jobs should re-pull the trailing 7 days and use
`days[].last_changed_at` to detect updates. Invoices remain authoritative
for minimums, fixed fees, overage premiums, deferred invoice lines, and
adjustments.");
                        command.Options.Add(From);
                        command.Options.Add(To);
                        command.Options.Add(GroupBy);
                        command.Options.Add(Product);
                        command.Options.Add(Model);
                        command.Options.Add(IncludeEmptyDays);
                        command.Options.Add(TeamId);
                        command.Options.Add(XTeamId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var from = parseResult.GetValue(From);
                        var to = parseResult.GetValue(To);
                        var groupBy = parseResult.GetValue(GroupBy);
                        var product = parseResult.GetValue(Product);
                        var model = parseResult.GetValue(Model);
                        var includeEmptyDays = parseResult.GetValue(IncludeEmptyDays);
                        var teamId = parseResult.GetValue(TeamId);
                        var xTeamId = parseResult.GetValue(XTeamId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Billing.GetBillingUsageAsync(
                                    from: from,
                                    to: to,
                                    groupBy: groupBy,
                                    product: product,
                                    model: model,
                                    includeEmptyDays: includeEmptyDays,
                                    teamId: teamId,
                                    xTeamId: xTeamId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Days",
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