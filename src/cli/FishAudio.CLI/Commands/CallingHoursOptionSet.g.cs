#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal sealed record CallingHoursOptionSet(
    Option<string> Timezone,
                     Option<global::FishAudio.CallingHoursContactTimezone?> ContactTimezone,
                     Option<global::System.Collections.Generic.IList<global::System.DateTime>?> ExcludedDates)
{
    public static CallingHoursOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new CallingHoursOptionSet(
                        Timezone: new Option<string>($"--{normalizedPrefix}timezone")
                {
                    Description = @"The campaign's time zone, an IANA name.",
                    Required = true,
                },
                ContactTimezone: new Option<global::FishAudio.CallingHoursContactTimezone?>($"--{normalizedPrefix}contact-timezone")
                {
                    Description = @"Which clock each contact's calling hours are read on. `infer`: the contact's own `timezone`, else the zones its number can be in, else the campaign's. `provided`: the contact's own `timezone`, else the campaign's. `campaign`: the campaign's for everyone.",
                },
                ExcludedDates: new Option<global::System.Collections.Generic.IList<global::System.DateTime>?>($"--{normalizedPrefix}excluded-dates")
                {
                    Description = @"Dates no call is placed on, each written YYYY-MM-DD and read on the same clock as the windows.",
                }
        );
    }
}