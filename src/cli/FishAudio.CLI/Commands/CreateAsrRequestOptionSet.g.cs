#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal sealed record CreateAsrRequestOptionSet(
    Option<string> Audioname,
                     Option<string?> Language,
                     Option<bool?> IgnoreTimestamps,
                     Option<bool?> TagAudioEvents,
                     Option<int?> NumSpeakers,
                     Option<int?> MinSpeakers,
                     Option<int?> MaxSpeakers,
                     Option<global::FishAudio.CreateAsrRequestTextFormat?> TextFormat,
                     Option<bool?> Verbatim)
{
    public static CreateAsrRequestOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new CreateAsrRequestOptionSet(
                        Audioname: new Option<string>($"--{normalizedPrefix}audioname")
                {
                    Description = @"The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. The Pro models accept WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video); `transcribe-1` accepts WAV, MP3, AAC, FLAC and Ogg. AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.",
                    Required = true,
                },
                Language: new Option<string?>($"--{normalizedPrefix}language")
                {
                    Description = @"Optional language hint, such as `en`, `ja` or `es`. An empty multipart value counts as unset. With `transcribe-1-pro`, send a lowercase ISO 639-1 code: the language is detected automatically either way, and the hint does not force the transcript into it. `transcribe-2-pro` passes the hint to the model as guidance and takes ISO 639-1 and ISO 639-3 codes, English language names and locales such as `pt-BR`, in any letter case. A hint that model does not recognize, such as `auto`, is ignored without an error. Send the language that is actually spoken: a wrong hint can change the transcript.",
                },
                IgnoreTimestamps: CliRuntime.CreateNullableBoolOption(name: $"--{normalizedPrefix}ignore-timestamps", description: @"`true` (the default): no timestamps. `false`: return word-level `segments` and, with the Pro models, `speaker_turns`; timestamps add processing time. In multipart forms, any value other than `true` (case-insensitive), including `1` or an empty value, is read as `false`. In MessagePack, send a boolean."),
                TagAudioEvents: CliRuntime.CreateNullableBoolOption(name: $"--{normalizedPrefix}tag-audio-events", description: @"Pro models only. `true` (the default): bracketed emotion and vocal-event cues such as `[laughter]` stay in `text` and in `speaker_turns`. `false`: the cues are removed. Timestamps, `duration` and billing do not change."),
                NumSpeakers: new Option<int?>($"--{normalizedPrefix}num-speakers")
                {
                    Description = @"Pro models only. The expected number of speakers. Cannot be combined with `min_speakers` or `max_speakers`, or sent with `diarize=false`. Speaker-count hints are best effort: they guide speaker identification on longer recordings and may have no effect on short ones. In multipart forms, digits only; in MessagePack, an integer, not a float or a string.",
                },
                MinSpeakers: new Option<int?>($"--{normalizedPrefix}min-speakers")
                {
                    Description = @"Pro models only. The lowest number of speakers to expect; must not exceed `max_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.",
                },
                MaxSpeakers: new Option<int?>($"--{normalizedPrefix}max-speakers")
                {
                    Description = @"Pro models only. The highest number of speakers to expect; must not be less than `min_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.",
                },
                TextFormat: new Option<global::FishAudio.CreateAsrRequestTextFormat?>($"--{normalizedPrefix}text-format")
                {
                    Description = @"`transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.",
                },
                Verbatim: CliRuntime.CreateNullableBoolOption(name: $"--{normalizedPrefix}verbatim", description: @"`transcribe-2-pro` only; `transcribe-1-pro` ignores it. `true` (the default): filler words, stutters, repetitions and false starts stay in the transcript. `false`: filler sounds, stutters, accidental repetitions and short false starts are left out; nothing is reworded, and meaningful words and short replies such as `Mm-hmm` stay. In multipart forms, `true` or `false` in any letter case; in MessagePack, a boolean.")
        );
    }
}