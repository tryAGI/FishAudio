#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class IntegrationsAgentsIntegrationsConnectionsCreateCommandApiCommand
{
    private static Option<string?> NameOption { get; } = new(
        name: @"--name")
    {
        Description = @"",
    };

    private static Option<string> Credential { get; } = new(
        name: @"--credential")
    {
        Description = @"",
        Required = true,
    };

    private static Option<object?> OptionsOption { get; } = new(
        name: @"--options")
    {
        Description = @"",
    };

    private static Option<string> ProviderKey { get; } = new(
        name: @"--provider-key")
    {
        Description = @"A provider whose `auth_kind` in List Integration Providers is `api_key` or `bearer_token`, such as `calendly`. One that connects through OAuth, such as `google_calendar` and `calcom`, is started with Create Integration Authorization.",
        Required = true,
    };

    private static Option<string?> WorkspaceId { get; } = new(
        name: @"--workspace-id")
    {
        Description = @"The workspace the connection is created in. Defaults to the default workspace of the API key's owner.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsIntegrationsConnectionsCreateResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsIntegrationsConnectionsCreateResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-integrations-connections-create", @"Create Integration Connection
Connect a provider with a token you paste, such as Calendly. Fish checks
the token with the provider first, read-only, and stores it encrypted only
if the check passes. The connection is created in `workspace_id`, or in the
default workspace of the API key's owner when you leave it out, and comes
back without the token. A `workspace_id` that is not one of your team's
returns 404.

Only a provider whose `auth_kind` in List Integration Providers is
`api_key` or `bearer_token` can be created here. Google Calendar and
Cal.com connect through OAuth: start them with Create Integration
Authorization (asking for one here returns 422 with reason
`oauth_provider`). A Cal.com connection that was made with an API key
keeps working, and Replace Integration Connection Token still takes a new
key for it.
A `provider_key` Fish does not know also returns 422, as does a token the
provider refuses: the response carries `reason` (for example
`not_connected` or `missing_scope`) and a `message` you can show.

Each team can make 30 of these calls per minute; the 31st within the same
minute returns 429 and the count starts again the next minute.");
                        command.Options.Add(NameOption);
                        command.Options.Add(Credential);
                        command.Options.Add(OptionsOption);
                        command.Options.Add(ProviderKey);
                        command.Options.Add(WorkspaceId);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.PublicIntegrationConnectionCreate>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var credential = parseResult.GetRequiredValue(Credential);
                        var options = CliRuntime.WasSpecified(parseResult, OptionsOption) ? parseResult.GetValue(OptionsOption) : (__requestBase is { } __OptionsBaseValue ? __OptionsBaseValue.Options : default);
                        var providerKey = parseResult.GetRequiredValue(ProviderKey);
                        var workspaceId = CliRuntime.WasSpecified(parseResult, WorkspaceId) ? parseResult.GetValue(WorkspaceId) : (__requestBase is { } __WorkspaceIdBaseValue ? __WorkspaceIdBaseValue.WorkspaceId : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Integrations.AgentsIntegrationsConnectionsCreateAsync(
                                    name: name,
                                    credential: credential,
                                    options: options,
                                    providerKey: providerKey,
                                    workspaceId: workspaceId,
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