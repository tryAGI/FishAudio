#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class IntegrationsAgentsIntegrationsConnectionsUpdateCredentialsCommandApiCommand
{
    private static Argument<string> ConnectionId { get; } = new(
        name: @"connection-id")
    {
        Description = @"",
    };

    private static Option<string?> Credential { get; } = new(
        name: @"--credential")
    {
        Description = @"The token of a provider that takes a single one. The same as sending it in `credentials` under `token`. Send `credential` or `credentials`, not both.",
    };

    private static Option<global::System.Collections.Generic.Dictionary<string, string>?> Credentials { get; } = new(
        name: @"--credentials")
    {
        Description = @"The values of the provider's connect form by field key (the provider's `credential.fields`). Secret fields are stored encrypted and never returned. A field left out keeps the value the connection has.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-integrations-connections-update-credentials", @"Replace Integration Connection Token
Send `credentials` with the fields to change, or `credential` for a single
token. Omitted fields retain their values. The account, authentication
method, connection ID and attachments stay the same. Rejected credentials
leave the original connection intact, and the 422 carries `reason` and
`field` as Create Integration Connection does. A different account returns
422 with reason `account_mismatch`. Reconnect Google Calendar in the
dashboard.

Each team can make 30 of these calls per minute; the 31st within the same
minute returns 429 and the count starts again the next minute.");
                        command.Arguments.Add(ConnectionId);
                        command.Options.Add(Credential);
                        command.Options.Add(Credentials);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.IntegrationCredentialReplacePayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var connectionId = parseResult.GetRequiredValue(ConnectionId);
                        var credential = CliRuntime.WasSpecified(parseResult, Credential) ? parseResult.GetValue(Credential) : (__requestBase is { } __CredentialBaseValue ? __CredentialBaseValue.Credential : default);
                        var credentials = CliRuntime.WasSpecified(parseResult, Credentials) ? parseResult.GetValue(Credentials) : (__requestBase is { } __CredentialsBaseValue ? __CredentialsBaseValue.Credentials : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Integrations.AgentsIntegrationsConnectionsUpdateCredentialsAsync(
                                    connectionId: connectionId,
                                    credential: credential,
                                    credentials: credentials,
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