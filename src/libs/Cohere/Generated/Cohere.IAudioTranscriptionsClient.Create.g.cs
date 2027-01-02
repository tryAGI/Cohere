#nullable enable

namespace Cohere
{
    public partial interface IAudioTranscriptionsClient
    {
        /// <summary>
        /// Create a transcription<br/>
        /// Transcribe an audio file.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cohere.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>> CreateAsync(

            global::Cohere.AudioTranscriptionsCreateRequest request,
            global::Cohere.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a transcription<br/>
        /// Transcribe an audio file.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cohere.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cohere.AutoSDKHttpResponse<global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>>> CreateAsResponseAsync(

            global::Cohere.AudioTranscriptionsCreateRequest request,
            global::Cohere.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a transcription<br/>
        /// Transcribe an audio file.
        /// </summary>
        /// <param name="model">
        /// ID of one of the available [Cohere Transcribe models](https://docs.cohere.com/docs/transcribe).
        /// </param>
        /// <param name="language">
        /// The language of the input audio, supplied in [ISO-639-1](https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes) format. Set to `auto` to let the model detect the language. `auto` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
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
        /// <param name="file">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="filename">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>> CreateAsync(
            string model,
            string language,
            byte[] file,
            string filename,
            double? temperature = default,
            global::Cohere.AudioTranscriptionsCreateRequestResponseFormat? responseFormat = default,
            global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>? timestampGranularities = default,
            global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode? transcriptMode = default,
            global::Cohere.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a transcription<br/>
        /// Transcribe an audio file.
        /// </summary>
        /// <param name="model">
        /// ID of one of the available [Cohere Transcribe models](https://docs.cohere.com/docs/transcribe).
        /// </param>
        /// <param name="language">
        /// The language of the input audio, supplied in [ISO-639-1](https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes) format. Set to `auto` to let the model detect the language. `auto` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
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
        /// <param name="file">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="filename">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cohere.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>> CreateAsync(
            string model,
            string language,
            global::System.IO.Stream file,
            string filename,
            double? temperature = default,
            global::Cohere.AudioTranscriptionsCreateRequestResponseFormat? responseFormat = default,
            global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>? timestampGranularities = default,
            global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode? transcriptMode = default,
            global::Cohere.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a transcription<br/>
        /// Transcribe an audio file.
        /// </summary>
        /// <param name="model">
        /// ID of one of the available [Cohere Transcribe models](https://docs.cohere.com/docs/transcribe).
        /// </param>
        /// <param name="language">
        /// The language of the input audio, supplied in [ISO-639-1](https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes) format. Set to `auto` to let the model detect the language. `auto` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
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
        /// <param name="file">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="filename">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cohere.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cohere.AutoSDKHttpResponse<global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>>> CreateAsResponseAsync(
            string model,
            string language,
            global::System.IO.Stream file,
            string filename,
            double? temperature = default,
            global::Cohere.AudioTranscriptionsCreateRequestResponseFormat? responseFormat = default,
            global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>? timestampGranularities = default,
            global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode? transcriptMode = default,
            global::Cohere.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create a transcription<br/>
        /// Transcribe an audio file.
        /// </summary>
        /// <param name="model">
        /// ID of one of the available [Cohere Transcribe models](https://docs.cohere.com/docs/transcribe).
        /// </param>
        /// <param name="language">
        /// The language of the input audio, supplied in [ISO-639-1](https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes) format. Set to `auto` to let the model detect the language. `auto` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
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
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cohere.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>> CreateAsync(
            string model,
            string language,
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            double? temperature = default,
            global::Cohere.AudioTranscriptionsCreateRequestResponseFormat? responseFormat = default,
            global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>? timestampGranularities = default,
            global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode? transcriptMode = default,
            global::Cohere.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a transcription<br/>
        /// Transcribe an audio file.
        /// </summary>
        /// <param name="model">
        /// ID of one of the available [Cohere Transcribe models](https://docs.cohere.com/docs/transcribe).
        /// </param>
        /// <param name="language">
        /// The language of the input audio, supplied in [ISO-639-1](https://en.wikipedia.org/wiki/List_of_ISO_639_language_codes) format. Set to `auto` to let the model detect the language. `auto` is only supported by `cohere-transcribe-2.0`, `cohere-transcribe-2.0-nano`, and newer models.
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
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The audio file object to transcribe. Supported file extensions are flac, mp3, mpeg, mpga, ogg, and wav.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cohere.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>> CreateAsync(
            string model,
            string language,
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            double? temperature = default,
            global::Cohere.AudioTranscriptionsCreateRequestResponseFormat? responseFormat = default,
            global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>? timestampGranularities = default,
            global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode? transcriptMode = default,
            global::Cohere.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}