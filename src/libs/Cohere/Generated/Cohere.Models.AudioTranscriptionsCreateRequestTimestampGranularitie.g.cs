
#nullable enable

namespace Cohere
{
    /// <summary>
    ///
    /// </summary>
    public enum AudioTranscriptionsCreateRequestTimestampGranularitie
    {
        /// <summary>
        ///
        /// </summary>
        Word,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AudioTranscriptionsCreateRequestTimestampGranularitieExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AudioTranscriptionsCreateRequestTimestampGranularitie value)
        {
            return value switch
            {
                AudioTranscriptionsCreateRequestTimestampGranularitie.Word => "word",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AudioTranscriptionsCreateRequestTimestampGranularitie? ToEnum(string value)
        {
            return value switch
            {
                "word" => AudioTranscriptionsCreateRequestTimestampGranularitie.Word,
                _ => null,
            };
        }
    }
}