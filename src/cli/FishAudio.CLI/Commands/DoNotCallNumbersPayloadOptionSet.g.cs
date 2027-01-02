#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal sealed record DoNotCallNumbersPayloadOptionSet(
    Option<global::System.Collections.Generic.IList<string>> PhoneNumbers)
{
    public static DoNotCallNumbersPayloadOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new DoNotCallNumbersPayloadOptionSet(
                        PhoneNumbers: new Option<global::System.Collections.Generic.IList<string>>($"--{normalizedPrefix}phone-numbers")
                {
                    Description = @"Numbers in E.164, e.g. +14155550123. Spaces, dashes, dots and parentheses are ignored.",
                    Required = true,
                }
        );
    }
}