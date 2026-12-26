#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class DoNotCallCreateAgentDoNotCallRemoveCommandApiCommand
{
    private static Option<string?> WorkspaceId { get; } = new(
        name: @"--workspace-id")
    {
        Description = @"The workspace whose list to use. Required when your team has more than one workspace.",
    };
    private static readonly DoNotCallNumbersPayloadOptionSet DoNotCallNumbersPayloadOptionSetOptions = DoNotCallNumbersPayloadOptionSet.Create();

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentDoNotCallRemoveResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentDoNotCallRemoveResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-do-not-call-remove", @"Remove Do-Not-Call Numbers
Take up to 10,000 numbers off the list by number. They can be called
again.");
                        command.Options.Add(WorkspaceId);                        command.Options.Add(DoNotCallNumbersPayloadOptionSetOptions.PhoneNumbers);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var workspaceId = parseResult.GetValue(WorkspaceId);                        var phoneNumbers = parseResult.GetRequiredValue(DoNotCallNumbersPayloadOptionSetOptions.PhoneNumbers);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.DoNotCall.CreateAgentDoNotCallRemoveAsync(
                                    workspaceId: workspaceId,
                                    phoneNumbers: phoneNumbers,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Invalid",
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