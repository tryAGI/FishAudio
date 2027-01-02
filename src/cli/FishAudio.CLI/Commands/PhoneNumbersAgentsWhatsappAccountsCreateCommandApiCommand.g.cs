#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class PhoneNumbersAgentsWhatsappAccountsCreateCommandApiCommand
{
    private static Option<string> AppId { get; } = new(
        name: @"--app-id")
    {
        Description = @"Id of your Meta app (the one whose webhook you will configure).",
        Required = true,
    };

    private static Option<string> AppSecret { get; } = new(
        name: @"--app-secret")
    {
        Description = @"Secret of your Meta app. Write-only: stored encrypted, used to verify Meta's webhook signatures, never returned.",
        Required = true,
    };

    private static Option<string> WabaId { get; } = new(
        name: @"--waba-id")
    {
        Description = @"Id of the WhatsApp Business Account (WABA) the number belongs to.",
        Required = true,
    };

    private static Option<string> PhoneNumberId { get; } = new(
        name: @"--phone-number-id")
    {
        Description = @"Meta's id of the phone number to connect.",
        Required = true,
    };

    private static Option<string> AccessToken { get; } = new(
        name: @"--access-token")
    {
        Description = @"System User access token issued for your Meta app, with the `whatsapp_business_management` and `whatsapp_business_messaging` permissions. Write-only: stored encrypted, never returned.",
        Required = true,
    };

    private static Option<string?> Label { get; } = new(
        name: @"--label")
    {
        Description = @"Label of the number. Defaults to the verified business name.",
    };

    private static Option<string?> AgentId { get; } = new(
        name: @"--agent-id")
    {
        Description = @"Agent to bind to the number. It must live in your default workspace, where the account is created.",
    };

    private static Option<string?> Pin { get; } = new(
        name: @"--pin")
    {
        Description = @"Six-digit two-step verification PIN. Send it only when the number still needs to be registered for the Cloud API.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsWhatsappAccountsCreateResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsWhatsappAccountsCreateResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-whatsapp-accounts-create", @"Connect WhatsApp Number
Connect one WhatsApp Business number through your own Meta app. The number
and its account are created in your default workspace, and any `agent_id`
you bind must live there too. Fish checks that the access token belongs to
your app and carries both WhatsApp permissions, reads the number from
Meta, subscribes your app to the WABA's webhooks and turns calling on. If
Meta refuses to turn calling on (for example before Business
Verification), the number is still connected with `calling_enabled: false`
and the reason in its `status_detail`. A second number of the same WABA
joins the existing account and replaces its stored credentials with the
ones you send.

The response is the account with its numbers. To finish, enter its
`webhook_callback_url` and `webhook_verify_token` in your Meta app's
WhatsApp webhook settings; once Meta has verified them,
`webhook_verified_at` becomes non-null (poll
`GET /v1/agent/whatsapp-accounts/{account_id}`). `app_secret` and
`access_token` are write-only and never returned.

Errors: 422 when the credentials are wrong (the app secret, a token that
belongs to another app, a missing WhatsApp permission or an expired token;
the message carries Meta's reason, never the token); 409 when the number is
already connected to the platform or the WABA is connected in another
workspace; 403 with `reason: phone_number_limit_reached` when your team
holds as many numbers as it may; 404 when `agent_id` is not an agent of
your default workspace; 502 when Meta cannot be reached, times out or
fails (also while it checks your credentials, so nothing is known about
them: retry later), or refuses a later step. Nothing is stored on any of
them.");
                        command.Options.Add(AppId);
                        command.Options.Add(AppSecret);
                        command.Options.Add(WabaId);
                        command.Options.Add(PhoneNumberId);
                        command.Options.Add(AccessToken);
                        command.Options.Add(Label);
                        command.Options.Add(AgentId);
                        command.Options.Add(Pin);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.PublicWhatsAppAccountConnectPayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var appId = parseResult.GetRequiredValue(AppId);
                        var appSecret = parseResult.GetRequiredValue(AppSecret);
                        var wabaId = parseResult.GetRequiredValue(WabaId);
                        var phoneNumberId = parseResult.GetRequiredValue(PhoneNumberId);
                        var accessToken = parseResult.GetRequiredValue(AccessToken);
                        var label = CliRuntime.WasSpecified(parseResult, Label) ? parseResult.GetValue(Label) : (__requestBase is { } __LabelBaseValue ? __LabelBaseValue.Label : default);
                        var agentId = CliRuntime.WasSpecified(parseResult, AgentId) ? parseResult.GetValue(AgentId) : (__requestBase is { } __AgentIdBaseValue ? __AgentIdBaseValue.AgentId : default);
                        var pin = CliRuntime.WasSpecified(parseResult, Pin) ? parseResult.GetValue(Pin) : (__requestBase is { } __PinBaseValue ? __PinBaseValue.Pin : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.PhoneNumbers.AgentsWhatsappAccountsCreateAsync(
                                    appId: appId,
                                    appSecret: appSecret,
                                    wabaId: wabaId,
                                    phoneNumberId: phoneNumberId,
                                    accessToken: accessToken,
                                    label: label,
                                    agentId: agentId,
                                    pin: pin,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"PhoneNumbers",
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