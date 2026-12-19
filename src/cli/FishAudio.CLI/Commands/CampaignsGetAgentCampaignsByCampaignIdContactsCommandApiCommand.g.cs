#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsGetAgentCampaignsByCampaignIdContactsCommandApiCommand
{
    private static Argument<string> CampaignId { get; } = new(
        name: @"campaign-id")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.GetAgentCampaignsContactsStatus?> Status { get; } = new(
        name: @"--status")
    {
        Description = @"",
    };

    private static Option<string?> ToNumber { get; } = new(
        name: @"--to-number")
    {
        Description = @"A whole number in E.164 or its first digits.",
    };

    private static Option<int?> PageSize { get; } = new(
        name: @"--page-size")
    {
        Description = @"",
    };

    private static Option<string?> Cursor { get; } = new(
        name: @"--cursor")
    {
        Description = @"`next_cursor` of the page before.",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.GetAgentCampaignsContactsResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.GetAgentCampaignsContactsResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-agent-campaigns-by-campaign-id-contacts", @"List Contacts
A campaign's contacts in the order they were added, each with its
last call.");
                        command.Arguments.Add(CampaignId);
                        command.Options.Add(Status);
                        command.Options.Add(ToNumber);
                        command.Options.Add(PageSize);
                        command.Options.Add(Cursor);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var campaignId = parseResult.GetRequiredValue(CampaignId);
                        var status = parseResult.GetValue(Status);
                        var toNumber = parseResult.GetValue(ToNumber);
                        var pageSize = parseResult.GetValue(PageSize);
                        var cursor = parseResult.GetValue(Cursor);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Campaigns.GetAgentCampaignsByCampaignIdContactsAsync(
                                    campaignId: campaignId,
                                    status: status,
                                    toNumber: toNumber,
                                    pageSize: pageSize,
                                    cursor: cursor,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Contacts",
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