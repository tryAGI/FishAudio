#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentsCreateAgentAgentsByAgentIdLlmCustomTestCommandApiCommand
{
    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentAgentsLlmCustomTestResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentAgentsLlmCustomTestResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-agents-by-agent-id-llm-custom-test", @"Test Custom LLM Endpoint
Check that the agent's saved custom LLM works. Fish sends one streamed
chat-completions turn to the endpoint saved in the draft's `llm.custom`,
using its `base_url`, `model`, API key and headers, with the draft's
system prompt, a fixed user message and the draft's tools, and reports
what came back. There is no request body.

The test reads the draft, so a change saved with
`PATCH /v1/agent/agents/{agent_id}/config` can be tested right away. Calls use the published version: publish once the
test passes. To test a different endpoint, save it to `llm.custom` first.
An agent with no custom LLM, or one saved without an API key, returns 422.
Any request body field also returns 422.

Problems with your endpoint (unreachable or blocked host, timeout, a
non-2xx status, a reply that is not a server-sent-event stream) are not
HTTP errors: the call returns 200 and `error` says what went wrong. To
branch on the outcome, read `type` and `reason`: they use the same values
as `llm_endpoint_errors` in the session detail, so an error found here is
the one you would see on a call. `error` stays as a readable explanation.

The test itself has fixed limits. It sends one turn and does not retry.
Fish waits up to 10 seconds for the response headers and up to 10 seconds
for the first content, and gives up after 20 seconds in total. It reads at
most 256 KB of the response and does not follow redirects. The API key and
your custom headers are never written to logs or echoed back; where your
endpoint's reply quotes them, they are masked in `error`.

Each team can make 30 of these calls per minute; the 31st within the same
minute returns 429 and the count starts again the next minute.");
                        command.Arguments.Add(AgentId);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var agentId = parseResult.GetRequiredValue(AgentId);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Agents.CreateAgentAgentsByAgentIdLlmCustomTestAsync(
                                    agentId: agentId,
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