
#nullable enable

namespace Cohere
{
    /// <summary>
    /// Returned when `response_format` is `verbose_json`.
    /// </summary>
    public sealed partial class AudioTranscriptionsCreateVerboseResponse
    {
        /// <summary>
        /// The transcribed text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// The duration of the input audio in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Duration { get; set; }

        /// <summary>
        /// The `language` value from the request, for example `auto`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Language { get; set; }

        /// <summary>
        /// Always an empty list. Segment-level timestamps are not supported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("segments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<object> Segments { get; set; }

        /// <summary>
        /// The start and end time of each word. Returned when `timestamp_granularities` includes `word`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("words")]
        public global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionWord>? Words { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AudioTranscriptionsCreateVerboseResponse" /> class.
        /// </summary>
        /// <param name="text">
        /// The transcribed text.
        /// </param>
        /// <param name="duration">
        /// The duration of the input audio in seconds.
        /// </param>
        /// <param name="language">
        /// The `language` value from the request, for example `auto`.
        /// </param>
        /// <param name="segments">
        /// Always an empty list. Segment-level timestamps are not supported.
        /// </param>
        /// <param name="words">
        /// The start and end time of each word. Returned when `timestamp_granularities` includes `word`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AudioTranscriptionsCreateVerboseResponse(
            string text,
            double duration,
            string language,
            global::System.Collections.Generic.IList<object> segments,
            global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionWord>? words)
        {
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Duration = duration;
            this.Language = language ?? throw new global::System.ArgumentNullException(nameof(language));
            this.Segments = segments ?? throw new global::System.ArgumentNullException(nameof(segments));
            this.Words = words;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AudioTranscriptionsCreateVerboseResponse" /> class.
        /// </summary>
        public AudioTranscriptionsCreateVerboseResponse()
        {
        }

    }
}