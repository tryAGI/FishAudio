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

    private static Option<string?> Credential { get; } = new(
        name: @"--credential")
    {
        Description = @"The token of a provider that takes a single one. The same as sending it in `credentials` under `token`. Send `credential` or `credentials`, not both.",
    };

    private static Option<global::System.Collections.Generic.Dictionary<string, string>?> Credentials { get; } = new(
        name: @"--credentials")
    {
        Description = @"The values of the provider's connect form by field key (the provider's `credential.fields`). Secret fields are stored encrypted and never returned.",
    };

    private static Option<string?> AuthKind { get; } = new(
        name: @"--auth-kind")
    {
        Description = @"Which of the provider's forms the values are for, when it has `credential.alternatives`. Left out: the provider's own.",
    };

    private static Option<object?> OptionsOption { get; } = new(
        name: @"--options")
    {
        Description = @"",
    };

    private static Option<string> ProviderKey { get; } = new(
        name: @"--provider-key")
    {
        Description = @"A provider whose `auth_kind` in List Integration Providers is `api_key`, `bearer_token`, `basic_auth` or `oauth2_client_credentials`, such as `calendly` or `freshdesk`. One that connects through OAuth, such as `google_calendar` and `calcom`, is started with Create Integration Authorization.",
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
Connect a provider with a token you paste, such as Calendly or Cursor, or
with the several fields of its form, such as Freshdesk. Fish checks them
with the provider first, read-only, and stores the secret ones encrypted
only if the check passes. The connection is created in `workspace_id`, or
in the default workspace of the API key's owner when you leave it out, and
comes back without its secrets. A `workspace_id` that is not one of your
team's returns 404.

Send a single token as `credential`. Send several fields as `credentials`,
by the keys in the provider's `credential.fields`: Freshdesk takes `domain`
and `api_key`. For a form in `credential.alternatives`, add its
`auth_kind`. Send `credential` or `credentials`, not both. The values that
are not secret come back in the connection's `fields`.

A provider whose `auth_kind` in List Integration Providers is
`oauth2_authorization_code` cannot be created here. Google Calendar and
Cal.com connect through OAuth: start them with Create Integration
Authorization (asking for one here returns 422 with reason
`oauth_provider`). A Cal.com connection that was made with an API key
keeps working, and Replace Integration Connection Token still takes a new
key for it.
A `provider_key` Fish does not know also returns 422, as do credentials the
provider refuses: the response carries `reason` (for example
`not_connected` or `permission_denied`), a `message` you can show and, when
one input is to blame, its key in `field`. A Freshdesk address that does
not exist is reason `address_not_found` with field `domain`.

Each team can make 30 of these calls per minute; the 31st within the same
minute returns 429 and the count starts again the next minute.");
                        command.Options.Add(NameOption);
                        command.Options.Add(Credential);
                        command.Options.Add(Credentials);
                        command.Options.Add(AuthKind);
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
                        var credential = CliRuntime.WasSpecified(parseResult, Credential) ? parseResult.GetValue(Credential) : (__requestBase is { } __CredentialBaseValue ? __CredentialBaseValue.Credential : default);
                        var credentials = CliRuntime.WasSpecified(parseResult, Credentials) ? parseResult.GetValue(Credentials) : (__requestBase is { } __CredentialsBaseValue ? __CredentialsBaseValue.Credentials : default);
                        var authKind = CliRuntime.WasSpecified(parseResult, AuthKind) ? parseResult.GetValue(AuthKind) : (__requestBase is { } __AuthKindBaseValue ? __AuthKindBaseValue.AuthKind : default);
                        var options = CliRuntime.WasSpecified(parseResult, OptionsOption) ? parseResult.GetValue(OptionsOption) : (__requestBase is { } __OptionsBaseValue ? __OptionsBaseValue.Options : default);
                        var providerKey = parseResult.GetRequiredValue(ProviderKey);
                        var workspaceId = CliRuntime.WasSpecified(parseResult, WorkspaceId) ? parseResult.GetValue(WorkspaceId) : (__requestBase is { } __WorkspaceIdBaseValue ? __WorkspaceIdBaseValue.WorkspaceId : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Integrations.AgentsIntegrationsConnectionsCreateAsync(
                                    name: name,
                                    credential: credential,
                                    credentials: credentials,
                                    authKind: authKind,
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