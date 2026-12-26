#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsCreateAgentCampaignsByCampaignIdOutcomesRejudgeCommandApiCommand
{
    private static Argument<string> CampaignId { get; } = new(
        name: @"campaign-id")
    {
        Description = @"",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentCampaignsOutcomesRejudgeResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-campaigns-by-campaign-id-outcomes-rejudge", @"Sort Earlier Calls Again
After the campaign's outcomes change, the calls sorted before keep
their outcome, and the report's `outcomes.outdated` counts them.
This sorts them again under the outcomes as they are now and charges
for each of them. Returns what was charged. The campaign's
`outcomes_judging` is true while they are sorted. Asked twice for
the same outcomes, it charges once. 402 `insufficient_credit` when
the balance does not cover it, 409 `outcomes_changed` when the
outcomes changed while it ran, with nothing charged.");
                        command.Arguments.Add(CampaignId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var campaignId = parseResult.GetRequiredValue(CampaignId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Campaigns.CreateAgentCampaignsByCampaignIdOutcomesRejudgeAsync(
                                    campaignId: campaignId,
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