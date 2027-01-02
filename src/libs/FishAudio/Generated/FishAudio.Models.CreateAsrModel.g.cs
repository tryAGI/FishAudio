
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: transcribe-2-pro
    /// </summary>
    public enum CreateAsrModel
    {
        /// <summary>
        /// requests naming `transcribe-1`, omitting the header, or passing a value that is not an exact match are served and billed as `transcribe-2-pro`, without an error. Send it for multipart and MessagePack requests alike; a `model` field in the body is ignored.
        /// </summary>
        Transcribe1,
        /// <summary>
        /// requests naming `transcribe-1`, omitting the header, or passing a value that is not an exact match are served and billed as `transcribe-2-pro`, without an error. Send it for multipart and MessagePack requests alike; a `model` field in the body is ignored.
        /// </summary>
        Transcribe1Pro,
        /// <summary>
        /// requests naming `transcribe-1`, omitting the header, or passing a value that is not an exact match are served and billed as `transcribe-2-pro`, without an error. Send it for multipart and MessagePack requests alike; a `model` field in the body is ignored.
        /// </summary>
        Transcribe2Pro,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateAsrModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateAsrModel value)
        {
            return value switch
            {
                CreateAsrModel.Transcribe1 => "transcribe-1",
                CreateAsrModel.Transcribe1Pro => "transcribe-1-pro",
                CreateAsrModel.Transcribe2Pro => "transcribe-2-pro",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateAsrModel? ToEnum(string value)
        {
            return value switch
            {
                "transcribe-1" => CreateAsrModel.Transcribe1,
                "transcribe-1-pro" => CreateAsrModel.Transcribe1Pro,
                "transcribe-2-pro" => CreateAsrModel.Transcribe2Pro,
                _ => null,
            };
        }
    }
}