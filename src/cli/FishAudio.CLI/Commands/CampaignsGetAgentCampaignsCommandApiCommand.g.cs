#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsGetAgentCampaignsCommandApiCommand
{
    private static Option<string?> WorkspaceId { get; } = new(
        name: @"--workspace-id")
    {
        Description = @"Only the campaigns of this workspace.",
    };

    private static Option<string?> AgentId { get; } = new(
        name: @"--agent-id")
    {
        Description = @"Only the campaigns of this agent.",
    };

    private static Option<string?> PhoneNumberId { get; } = new(
        name: @"--phone-number-id")
    {
        Description = @"Only the campaigns calling from this number.",
    };

    private static Option<string?> Status { get; } = new(
        name: @"--status")
    {
        Description = @"Only campaigns in these statuses, comma separated.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.GetAgentCampaignsResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.GetAgentCampaignsResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-agent-campaigns", @"List Campaigns
Your team's campaigns with their counts, newest first.");
                        command.Options.Add(WorkspaceId);
                        command.Options.Add(AgentId);
                        command.Options.Add(PhoneNumberId);
                        command.Options.Add(Status);
                        command.Options.Add(PageSize);
                        command.Options.Add(Cursor);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var workspaceId = parseResult.GetValue(WorkspaceId);
                        var agentId = parseResult.GetValue(AgentId);
                        var phoneNumberId = parseResult.GetValue(PhoneNumberId);
                        var status = parseResult.GetValue(Status);
                        var pageSize = parseResult.GetValue(PageSize);
                        var cursor = parseResult.GetValue(Cursor);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Campaigns.GetAgentCampaignsAsync(
                                    workspaceId: workspaceId,
                                    agentId: agentId,
                                    phoneNumberId: phoneNumberId,
                                    status: status,
                                    pageSize: pageSize,
                                    cursor: cursor,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Campaigns",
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