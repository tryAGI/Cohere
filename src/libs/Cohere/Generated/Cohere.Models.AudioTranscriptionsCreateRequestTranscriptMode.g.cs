
#nullable enable

namespace Cohere
{
    /// <summary>
    /// Controls whether disfluencies such as filler words and repetitions are kept. `verbatim` keeps them, `clean` removes them. Only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models. Earlier models such as `cohere-transcribe-03-2026` return an error when `clean` is set.<br/>
    /// Default Value: verbatim
    /// </summary>
    public enum AudioTranscriptionsCreateRequestTranscriptMode
    {
        /// <summary>
        ///
        /// </summary>
        Clean,
        /// <summary>
        ///
        /// </summary>
        Verbatim,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AudioTranscriptionsCreateRequestTranscriptModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AudioTranscriptionsCreateRequestTranscriptMode value)
        {
            return value switch
            {
                AudioTranscriptionsCreateRequestTranscriptMode.Clean => "clean",
                AudioTranscriptionsCreateRequestTranscriptMode.Verbatim => "verbatim",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AudioTranscriptionsCreateRequestTranscriptMode? ToEnum(string value)
        {
            return value switch
            {
                "clean" => AudioTranscriptionsCreateRequestTranscriptMode.Clean,
                "verbatim" => AudioTranscriptionsCreateRequestTranscriptMode.Verbatim,
                _ => null,
            };
        }
    }
}