#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentsPutAgentAgentsByAgentIdDataRetentionCommandApiCommand
{
    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

    private static Option<int?> Hours { get; } = new(
        name: @"--hours")
    {
        Description = @"Data retention duration in integer hours, bounded by `policy.min_hours` and `policy.max_hours`. Pass `0` to delete session content right after each call, or `null` to reset the agent to the team default.",
    };
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
      };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.PutAgentAgentsDataRetentionResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.PutAgentAgentsDataRetentionResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"put-agent-agents-by-agent-id-data-retention", @"Update Agent Data Retention
Set how long this agent's session content is kept, in integer hours. Pass
`0` to delete content right after each call (once post-call processing
finishes), or `null` to reset the agent to the team default. Values outside
`[policy.min_hours, policy.max_hours]` are rejected with 422.

Data retention is an agent-level compliance setting and is not versioned:
changes apply to new sessions immediately and do not move on publish or
rollback. Shortening the period also shortens the agent's existing unpurged
sessions (reported in `rescheduled_sessions`) and cannot be undone.
Lengthening the period or resetting to indefinite only applies to new
sessions.

Requires an API key with the `agents:write` scope (or a classic key)
created by an active team owner or admin. Calls made with a key whose
creator is not currently an active owner or admin of the team return 403.");
                        command.Arguments.Add(AgentId);
                        command.Options.Add(Hours);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.PublicAgentDataRetentionUpdatePayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var hours = CliRuntime.WasSpecified(parseResult, Hours) ? parseResult.GetValue(Hours) : (__requestBase is { } __HoursBaseValue ? __HoursBaseValue.Hours : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Agents.PutAgentAgentsByAgentIdDataRetentionAsync(
                                    agentId: agentId,
                                    hours: hours,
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