
#nullable enable

namespace Cohere
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AudioTranscriptionsCreateRequest
    {
        /// <summary>
        /// ID of one of the available [Cohere Transcribe models](https://docs.cohere.com/docs/transcribe).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// The language of the input audio, supplied in [ISO-639-1](https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes) format. Set to `auto` to let the model detect the language. `auto` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Language { get; set; }

        /// <summary>
        /// The sampling temperature, between 0 and 1. Higher values like 0.8 make the output more random, while lower values like 0.2 make it more focused and deterministic.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("temperature")]
        public double? Temperature { get; set; }

        /// <summary>
        /// The format of the response. `json` returns only the transcribed text. `verbose_json` also returns the audio duration, the language, and, when requested with `timestamp_granularities`, word-level timestamps. `verbose_json` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.<br/>
        /// Default Value: json
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cohere.JsonConverters.AudioTranscriptionsCreateRequestResponseFormatJsonConverter))]
        public global::Cohere.AudioTranscriptionsCreateRequestResponseFormat? ResponseFormat { get; set; }

        /// <summary>
        /// The timestamp granularities to populate for this transcription. `response_format` must be set to `verbose_json` to use timestamp granularities. Only `word` is supported. Only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp_granularities")]
        public global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>? TimestampGranularities { get; set; }

        /// <summary>
        /// Controls whether disfluencies such as filler words and repetitions are kept. `verbatim` keeps them, `clean` removes them. Only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models. Earlier models such as `cohere-transcribe-03-2026` return an error when `clean` is set.<br/>
        /// Default Value: verbatim
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cohere.JsonConverters.AudioTranscriptionsCreateRequestTranscriptModeJsonConverter))]
        public global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode? TranscriptMode { get; set; }

        /// <summary>
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] File { get; set; }

        /// <summary>
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AudioTranscriptionsCreateRequest" /> class.
        /// </summary>
        /// <param name="model">
        /// ID of one of the available [Cohere Transcribe models](https://docs.cohere.com/docs/transcribe).
        /// </param>
        /// <param name="language">
        /// The language of the input audio, supplied in [ISO-639-1](https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes) format. Set to `auto` to let the model detect the language. `auto` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
        /// </param>
        /// <param name="file">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="filename">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="temperature">
        /// The sampling temperature, between 0 and 1. Higher values like 0.8 make the output more random, while lower values like 0.2 make it more focused and deterministic.
        /// </param>
        /// <param name="responseFormat">
        /// The format of the response. `json` returns only the transcribed text. `verbose_json` also returns the audio duration, the language, and, when requested with `timestamp_granularities`, word-level timestamps. `verbose_json` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.<br/>
        /// Default Value: json
        /// </param>
        /// <param name="timestampGranularities">
        /// The timestamp granularities to populate for this transcription. `response_format` must be set to `verbose_json` to use timestamp granularities. Only `word` is supported. Only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
        /// </param>
        /// <param name="transcriptMode">
        /// Controls whether disfluencies such as filler words and repetitions are kept. `verbatim` keeps them, `clean` removes them. Only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models. Earlier models such as `cohere-transcribe-03-2026` return an error when `clean` is set.<br/>
        /// Default Value: verbatim
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AudioTranscriptionsCreateRequest(
            string model,
            string language,
            byte[] file,
            string filename,
            double? temperature,
            global::Cohere.AudioTranscriptionsCreateRequestResponseFormat? responseFormat,
            global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>? timestampGranularities,
            global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode? transcriptMode)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Language = language ?? throw new global::System.ArgumentNullException(nameof(language));
            this.Temperature = temperature;
            this.ResponseFormat = responseFormat;
            this.TimestampGranularities = timestampGranularities;
            this.TranscriptMode = transcriptMode;
            this.File = file ?? throw new global::System.ArgumentNullException(nameof(file));
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AudioTranscriptionsCreateRequest" /> class.
        /// </summary>
        public AudioTranscriptionsCreateRequest()
        {
        }

    }
}