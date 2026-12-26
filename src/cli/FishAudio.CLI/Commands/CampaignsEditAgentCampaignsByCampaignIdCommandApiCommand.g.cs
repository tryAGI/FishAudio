#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class CampaignsEditAgentCampaignsByCampaignIdCommandApiCommand
{
    private static Argument<string> CampaignId { get; } = new(
        name: @"campaign-id")
    {
        Description = @"",
    };

    private static Option<string?> NameOption { get; } = new(
        name: @"--name")
    {
        Description = @"",
    };

    private static Option<string?> AgentId { get; } = new(
        name: @"--agent-id")
    {
        Description = @"",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> PhoneNumberIds { get; } = new(
        name: @"--phone-number-ids")
    {
        Description = @"",
    };

    private static Option<global::System.DateTime?> StartAt { get; } = new(
        name: @"--start-at")
    {
        Description = @"",
    };

    private static Option<global::System.DateTime?> EndAt { get; } = new(
        name: @"--end-at")
    {
        Description = @"",
    };

    private static Option<global::System.Collections.Generic.IList<global::FishAudio.CampaignRetry>?> Retries { get; } = new(
        name: @"--retries")
    {
        Description = @"",
    };

    private static Option<int?> MaxConcurrency { get; } = new(
        name: @"--max-concurrency")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.CampaignUpdatePayloadVoicemailMessageOn?> VoicemailMessageOn { get; } = new(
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
        Description = @"Replaced whole. Calls sorted before the change keep their outcome, until `POST /v1/agent/campaigns/{campaign_id}/outcomes/rejudge` sorts them again. Calls a person answered while the campaign had no outcomes are sorted now, as far as their content is still kept.",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> ContactFields { get; } = new(
        name: @"--contact-fields")
    {
        Description = @"",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.PatchAgentCampaignsResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.PatchAgentCampaignsResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"edit-agent-campaigns-by-campaign-id", @"Update Campaign
Change the fields sent. A draft takes any of them. A scheduled,
running or completed campaign takes `name`, `max_concurrency`,
`voicemail_message_on` and `calling_hours.excluded_dates`. A paused
one also takes `agent_id`, `phone_number_ids`, `calling_hours` and
`default_dynamic_variables`.");
                        command.Arguments.Add(CampaignId);
                        command.Options.Add(NameOption);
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

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.CampaignUpdatePayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var campaignId = parseResult.GetRequiredValue(CampaignId);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var agentId = CliRuntime.WasSpecified(parseResult, AgentId) ? parseResult.GetValue(AgentId) : (__requestBase is { } __AgentIdBaseValue ? __AgentIdBaseValue.AgentId : default);
                        var phoneNumberIds = CliRuntime.WasSpecified(parseResult, PhoneNumberIds) ? parseResult.GetValue(PhoneNumberIds) : (__requestBase is { } __PhoneNumberIdsBaseValue ? __PhoneNumberIdsBaseValue.PhoneNumberIds : default);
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
                                : __CallingHoursBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Campaigns.EditAgentCampaignsByCampaignIdAsync(
                                    campaignId: campaignId,
                                    name: name,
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
                                    callingHours: callingHours,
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