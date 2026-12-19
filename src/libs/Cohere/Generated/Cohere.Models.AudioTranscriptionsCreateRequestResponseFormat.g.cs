
#nullable enable

namespace Cohere
{
    /// <summary>
    /// The format of the response. `json` returns only the transcribed text. `verbose_json` also returns the audio duration, the language, and, when requested with `timestamp_granularities`, word-level timestamps. `verbose_json` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.<br/>
    /// Default Value: json
    /// </summary>
    public enum AudioTranscriptionsCreateRequestResponseFormat
    {
        /// <summary>
        ///
        /// </summary>
        Json,
        /// <summary>
        ///
        /// </summary>
        VerboseJson,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AudioTranscriptionsCreateRequestResponseFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AudioTranscriptionsCreateRequestResponseFormat value)
        {
            return value switch
            {
                AudioTranscriptionsCreateRequestResponseFormat.Json => "json",
                AudioTranscriptionsCreateRequestResponseFormat.VerboseJson => "verbose_json",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AudioTranscriptionsCreateRequestResponseFormat? ToEnum(string value)
        {
            return value switch
            {
                "json" => AudioTranscriptionsCreateRequestResponseFormat.Json,
                "verbose_json" => AudioTranscriptionsCreateRequestResponseFormat.VerboseJson,
                _ => null,
            };
        }
    }
}