
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: transcribe-stream-1
    /// </summary>
    public enum GetAsrRealtimeModel
    {
        /// <summary>
        ///
        /// </summary>
        TranscribeStream1,
        /// <summary>
        ///
        /// </summary>
        TranscribeStream2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetAsrRealtimeModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetAsrRealtimeModel value)
        {
            return value switch
            {
                GetAsrRealtimeModel.TranscribeStream1 => "transcribe-stream-1",
                GetAsrRealtimeModel.TranscribeStream2 => "transcribe-stream-2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetAsrRealtimeModel? ToEnum(string value)
        {
            return value switch
            {
                "transcribe-stream-1" => GetAsrRealtimeModel.TranscribeStream1,
                "transcribe-stream-2" => GetAsrRealtimeModel.TranscribeStream2,
                _ => null,
            };
        }
    }
}