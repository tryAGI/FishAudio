#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsGetAgentCampaignsByCampaignIdExportCommandApiCommand
{
    private static Argument<string> CampaignId { get; } = new(
        name: @"campaign-id")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.GetAgentCampaignsExportStatus?> Status { get; } = new(
        name: @"--status")
    {
        Description = @"",
    };

    private static Option<string?> Outcome { get; } = new(
        name: @"--outcome")
    {
        Description = @"The id of one of the campaign's outcomes, `other` or `do_not_call`.",
    };

    private static Option<string?> FunnelStep { get; } = new(
        name: @"--funnel-step")
    {
        Description = @"The id of a funnel step: the contacts at that step or at a later one of its funnel.",
    };

                    private static string FormatResponse(ParseResult parseResult, string value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, string value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-agent-campaigns-by-campaign-id-export", @"Export Campaign
A CSV row per contact, every contact or the ones `status`, `outcome`
and `funnel_step` narrow it to: its number, status, calls, next call
and outcome, its own variables as `var.` columns, and the post-call
analysis of its last call a person answered (else of its last
answered call).");
                        command.Arguments.Add(CampaignId);
                        command.Options.Add(Status);
                        command.Options.Add(Outcome);
                        command.Options.Add(FunnelStep);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var campaignId = parseResult.GetRequiredValue(CampaignId);
                        var status = parseResult.GetValue(Status);
                        var outcome = parseResult.GetValue(Outcome);
                        var funnelStep = parseResult.GetValue(FunnelStep);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Campaigns.GetAgentCampaignsByCampaignIdExportAsync(
                                    campaignId: campaignId,
                                    status: status,
                                    outcome: outcome,
                                    funnelStep: funnelStep,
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