#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AuthCreateAuthTokensCommandApiCommand
{
    private static Option<global::System.Collections.Generic.IList<string>> Scopes { get; } = new(
        name: @"--scopes")
    {
        Description = @"Requested ephemeral inference/session scopes. Must be a non-empty subset of both the parent API key's scopes and allowed ephemeral scopes (`tts:write`, `stt:write`, `voice_design:write`, `realtime:write`, `agents:session`).",
        Required = true,
    };

    private static Option<bool?> SingleUse { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--single-use",
        description: @"Whether the token is consumed atomically on its first connection. Phase 1 requires `true`.");

    private static Option<int?> TtlSeconds { get; } = new(
        name: @"--ttl-seconds")
    {
        Description = @"Time-to-live before the token must be redeemed, in seconds (30-900, default 900).",
    };

    private static Option<int?> MaxSessionDurationSeconds { get; } = new(
        name: @"--max-session-duration-seconds")
    {
        Description = @"Maximum duration of a WebSocket session established with this token, in seconds (60-14400, default 3600).",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> AllowedOrigins { get; } = new(
        name: @"--allowed-origins")
    {
        Description = @"Optional list of allowed browser `Origin` values (e.g. `https://app.example.com`). When set, redemption requires a matching `Origin`.",
    };

    private static Option<string?> EndUserId { get; } = new(
        name: @"--end-user-id")
    {
        Description = @"Optional customer-supplied end-user identifier for audit and attribution.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAuthTokensResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAuthTokensResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-auth-tokens", @"Mint a short-lived single-use ephemeral token (`ek-fish-...`).
Call this endpoint from your trusted backend using a **scoped** API key
with `tokens:mint` and the inference/session scopes you want to delegate
(classic API keys cannot mint ephemeral tokens). Hand the returned
`ek-fish-...` token to an untrusted client (browser, mobile, desktop) to
open a direct connection to Fish Audio inference endpoints such as
`wss://api.fish.audio/v1/asr/realtime`.");
                        command.Options.Add(Scopes);
                        command.Options.Add(SingleUse);
                        command.Options.Add(TtlSeconds);
                        command.Options.Add(MaxSessionDurationSeconds);
                        command.Options.Add(AllowedOrigins);
                        command.Options.Add(EndUserId);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.CreateEphemeralTokenRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var scopes = parseResult.GetRequiredValue(Scopes);
                        var singleUse = CliRuntime.WasSpecified(parseResult, SingleUse) ? parseResult.GetValue(SingleUse) : (__requestBase is { } __SingleUseBaseValue ? __SingleUseBaseValue.SingleUse : default);
                        var ttlSeconds = CliRuntime.WasSpecified(parseResult, TtlSeconds) ? parseResult.GetValue(TtlSeconds) : (__requestBase is { } __TtlSecondsBaseValue ? __TtlSecondsBaseValue.TtlSeconds : default);
                        var maxSessionDurationSeconds = CliRuntime.WasSpecified(parseResult, MaxSessionDurationSeconds) ? parseResult.GetValue(MaxSessionDurationSeconds) : (__requestBase is { } __MaxSessionDurationSecondsBaseValue ? __MaxSessionDurationSecondsBaseValue.MaxSessionDurationSeconds : default);
                        var allowedOrigins = CliRuntime.WasSpecified(parseResult, AllowedOrigins) ? parseResult.GetValue(AllowedOrigins) : (__requestBase is { } __AllowedOriginsBaseValue ? __AllowedOriginsBaseValue.AllowedOrigins : default);
                        var endUserId = CliRuntime.WasSpecified(parseResult, EndUserId) ? parseResult.GetValue(EndUserId) : (__requestBase is { } __EndUserIdBaseValue ? __EndUserIdBaseValue.EndUserId : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Auth.CreateAuthTokensAsync(
                                    scopes: scopes,
                                    singleUse: singleUse,
                                    ttlSeconds: ttlSeconds,
                                    maxSessionDurationSeconds: maxSessionDurationSeconds,
                                    allowedOrigins: allowedOrigins,
                                    endUserId: endUserId,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Scopes",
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