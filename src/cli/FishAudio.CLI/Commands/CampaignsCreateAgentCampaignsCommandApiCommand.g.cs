#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsCreateAgentCampaignsCommandApiCommand
{
    private static Argument<string> NameOption { get; } = new(
        name: @"name")
    {
        Description = @"",
    };

    private static Option<string?> IdempotencyKey { get; } = new(
        name: @"--idempotency-key")
    {
        Description = @"Retry-safe replay key: the same key with the same body returns the campaign already created (24h window).",
    };

    private static Option<string> AgentId { get; } = new(
        name: @"--agent-id")
    {
        Description = @"",
        Required = true,
    };

    private static Option<global::System.Collections.Generic.IList<string>> PhoneNumberIds { get; } = new(
        name: @"--phone-number-ids")
    {
        Description = @"The number the campaign calls from. One for now.",
        Required = true,
    };

    private static Option<global::System.DateTime?> StartAt { get; } = new(
        name: @"--start-at")
    {
        Description = @"The earliest call. Null starts as soon as `start` is called.",
    };

    private static Option<global::System.DateTime?> EndAt { get; } = new(
        name: @"--end-at")
    {
        Description = @"No call is placed after it, and the campaign stops.",
    };

    private static Option<global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>?> Retries { get; } = new(
        name: @"--retries")
    {
        Description = @"The redials after the first call, in order. Omitted: 1 hour, 1 day and 3 days. An empty list: no redial.",
    };

    private static Option<int?> MaxConcurrency { get; } = new(
        name: @"--max-concurrency")
    {
        Description = @"Calls of this campaign in progress at once. Omitted: half of the team's lines.",
    };

    private static Option<global::FishAudio.CampaignCreatePayloadVoicemailMessageOn?> VoicemailMessageOn { get; } = new(
        name: @"--voicemail-message-on")
    {
        Description = @"",
    };

    private static Option<object?> DefaultDynamicVariables { get; } = new(
        name: @"--default-dynamic-variables")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.CampaignOutcomesInput?> Outcomes { get; } = new(
        name: @"--outcomes")
    {
        Description = @"Omitted: none, and no call is sorted.",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> ContactFields { get; } = new(
        name: @"--contact-fields")
    {
        Description = @"Fields of the agent's post-call analysis that the contact list returns for each contact, from its last call a person answered.",
    };
    private static readonly CallingHoursOptionSet CallingHoursOptions = CallingHoursOptionSet.Create(@"calling-hours");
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
      private static Option<bool> Wait { get; } = new("--wait")
      {
          Description = "Poll the generated wait helper until the resource reaches a terminal state.",
      };

      private static Option<string> PollInterval { get; } = new("--poll-interval")
      {
          Description = "Polling interval, for example 250ms, 2s, 30m, or 01:00:00.",
          DefaultValueFactory = _ => "2s",
      };

      private static Option<string> WaitTimeout { get; } = new("--wait-timeout")
      {
          Description = "Maximum time to wait before timing out, for example 30m or 00:30:00.",
          DefaultValueFactory = _ => "30m",
      };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.CreateAgentCampaignsResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.CreateAgentCampaignsResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-campaigns", @"Create Campaign
Create an outbound campaign as a draft. It calls nobody until it is
started. The campaign belongs to the workspace of its phone number,
and its agent has to be in that workspace.");
                        command.Arguments.Add(NameOption);
                        command.Options.Add(IdempotencyKey);
                        command.Options.Add(AgentId);
                        command.Options.Add(PhoneNumberIds);
                        command.Options.Add(StartAt);
                        command.Options.Add(EndAt);
                        command.Options.Add(Retries);
                        command.Options.Add(MaxConcurrency);
                        command.Options.Add(VoicemailMessageOn);
                        command.Options.Add(DefaultDynamicVariables);
                        command.Options.Add(Outcomes);
                        command.Options.Add(ContactFields);                        command.Options.Add(CallingHoursOptions.Timezone);
                        command.Options.Add(CallingHoursOptions.ContactTimezone);
                        command.Options.Add(CallingHoursOptions.ExcludedDates);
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
          command.Options.Add(Wait);
          command.Options.Add(PollInterval);
          command.Options.Add(WaitTimeout);
        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.CampaignCreatePayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var name = parseResult.GetRequiredValue(NameOption);
                        var idempotencyKey = parseResult.GetValue(IdempotencyKey);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var phoneNumberIds = parseResult.GetRequiredValue(PhoneNumberIds);
                        var startAt = CliRuntime.WasSpecified(parseResult, StartAt) ? parseResult.GetValue(StartAt) : (__requestBase is { } __StartAtBaseValue ? __StartAtBaseValue.StartAt : default);
                        var endAt = CliRuntime.WasSpecified(parseResult, EndAt) ? parseResult.GetValue(EndAt) : (__requestBase is { } __EndAtBaseValue ? __EndAtBaseValue.EndAt : default);
                        var retries = CliRuntime.WasSpecified(parseResult, Retries) ? parseResult.GetValue(Retries) : (__requestBase is { } __RetriesBaseValue ? __RetriesBaseValue.Retries : default);
                        var maxConcurrency = CliRuntime.WasSpecified(parseResult, MaxConcurrency) ? parseResult.GetValue(MaxConcurrency) : (__requestBase is { } __MaxConcurrencyBaseValue ? __MaxConcurrencyBaseValue.MaxConcurrency : default);
                        var voicemailMessageOn = CliRuntime.WasSpecified(parseResult, VoicemailMessageOn) ? parseResult.GetValue(VoicemailMessageOn) : (__requestBase is { } __VoicemailMessageOnBaseValue ? __VoicemailMessageOnBaseValue.VoicemailMessageOn : default);
                        var defaultDynamicVariables = CliRuntime.WasSpecified(parseResult, DefaultDynamicVariables) ? parseResult.GetValue(DefaultDynamicVariables) : (__requestBase is { } __DefaultDynamicVariablesBaseValue ? __DefaultDynamicVariablesBaseValue.DefaultDynamicVariables : default);
                        var outcomes = CliRuntime.WasSpecified(parseResult, Outcomes) ? parseResult.GetValue(Outcomes) : (__requestBase is { } __OutcomesBaseValue ? __OutcomesBaseValue.Outcomes : default);
                        var contactFields = CliRuntime.WasSpecified(parseResult, ContactFields) ? parseResult.GetValue(ContactFields) : (__requestBase is { } __ContactFieldsBaseValue ? __ContactFieldsBaseValue.ContactFields : default);

                        var __CallingHoursBase = __requestBase is { } __CallingHoursBaseValue ? __CallingHoursBaseValue.CallingHours : default;                        var callingHoursTimezone = parseResult.GetValue(CallingHoursOptions.Timezone);
                        var callingHoursContactTimezone = CliRuntime.WasSpecified(parseResult, CallingHoursOptions.ContactTimezone) ? parseResult.GetValue(CallingHoursOptions.ContactTimezone) : (__CallingHoursBase is { } __CallingHourscontactTimezoneBaseValue ? __CallingHourscontactTimezoneBaseValue.ContactTimezone : default);
                        var callingHoursExcludedDates = CliRuntime.WasSpecified(parseResult, CallingHoursOptions.ExcludedDates) ? parseResult.GetValue(CallingHoursOptions.ExcludedDates) : (__CallingHoursBase is { } __CallingHoursexcludedDatesBaseValue ? __CallingHoursexcludedDatesBaseValue.ExcludedDates : default);
                        var __CallingHoursSpecified = CliRuntime.WasSpecified(parseResult, CallingHoursOptions.Timezone) || CliRuntime.WasSpecified(parseResult, CallingHoursOptions.ContactTimezone) || CliRuntime.WasSpecified(parseResult, CallingHoursOptions.ExcludedDates);
                        var callingHours =
                            __CallingHoursSpecified || __CallingHoursBase is not null
                                ? new global::FishAudio.CallingHours
                                {
	                                Timezone = callingHoursTimezone!,
                                ContactTimezone = callingHoursContactTimezone,
                                ExcludedDates = callingHoursExcludedDates,

                                }
                                : __CallingHoursBase;          var wait = parseResult.GetValue(Wait);
          var pollInterval = wait ? CliRuntime.ParseDuration(parseResult.GetRequiredValue(PollInterval), PollInterval.Name) : default;
          var waitTimeout = wait ? CliRuntime.ParseDuration(parseResult.GetRequiredValue(WaitTimeout), WaitTimeout.Name) : default;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);

                                if (wait)
                                {
                                var createResponse = await client.Campaigns.CreateAgentCampaignsAsync(
                                    name: name,
                                    idempotencyKey: idempotencyKey,
                                    agentId: agentId,
                                    phoneNumberIds: phoneNumberIds,
                                    startAt: startAt,
                                    endAt: endAt,
                                    retries: retries,
                                    maxConcurrency: maxConcurrency,
                                    voicemailMessageOn: voicemailMessageOn,
                                    defaultDynamicVariables: defaultDynamicVariables,
                                    outcomes: outcomes,
                                    contactFields: contactFields,
                                    callingHours: callingHours!,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);
                                    var resourceId = global::System.Convert.ToString(
                                        createResponse.Id,
                                        global::System.Globalization.CultureInfo.InvariantCulture);
                                    if (string.IsNullOrWhiteSpace(resourceId))
                                    {
                                        throw new CliException("The create response did not contain a job id.");
                                    }

                                    var waitResponse = await CliRuntime.PollUntilTerminalAsync(
                                        fetchAsync: token => client.Campaigns.GetAgentCampaignsByCampaignIdAsync(
                                            campaignId: resourceId,
                                            cancellationToken: token),
                                        pollInterval: pollInterval,
                                        waitTimeout: waitTimeout,
                                        context: global::FishAudio.SourceGenerationContext.Default,
                                        cancellationToken: cancellationToken).ConfigureAwait(false);
                                    await CliRuntime.WriteResponseAsync(
                                        parseResult,
                                        waitResponse,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        cancellationToken: cancellationToken).ConfigureAwait(false);
                                    return;
                                }

                                var response = await client.Campaigns.CreateAgentCampaignsAsync(
                                    name: name,
                                    idempotencyKey: idempotencyKey,
                                    agentId: agentId,
                                    phoneNumberIds: phoneNumberIds,
                                    startAt: startAt,
                                    endAt: endAt,
                                    retries: retries,
                                    maxConcurrency: maxConcurrency,
                                    voicemailMessageOn: voicemailMessageOn,
                                    defaultDynamicVariables: defaultDynamicVariables,
                                    outcomes: outcomes,
                                    contactFields: contactFields,
                                    callingHours: callingHours!,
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