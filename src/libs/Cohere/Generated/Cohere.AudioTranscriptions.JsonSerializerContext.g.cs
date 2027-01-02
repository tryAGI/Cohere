
#nullable enable

namespace Cohere
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateRequestResponseFormat), TypeInfoPropertyName = "AudioTranscriptionsCreateRequestResponseFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie), TypeInfoPropertyName = "AudioTranscriptionsCreateRequestTimestampGranularitie2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode), TypeInfoPropertyName = "AudioTranscriptionsCreateRequestTranscriptMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.NotFoundErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.UnauthorizedErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.BadRequestErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.UnprocessableEntityErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.GatewayTimeoutErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.ForbiddenErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.InternalServerErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.ServiceUnavailableErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.NotImplementedErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.TooManyRequestsErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.InvalidTokenErrorBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>), TypeInfoPropertyName = "OneOfAudioTranscriptionsCreateVerboseResponseAudioTranscriptionsCreateJsonResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateVerboseResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Cohere.AudioTranscriptionWord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionWord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateJsonResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateRequestResponseFormat?), TypeInfoPropertyName = "NullableAudioTranscriptionsCreateRequestResponseFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie?), TypeInfoPropertyName = "NullableAudioTranscriptionsCreateRequestTimestampGranularitie2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode?), TypeInfoPropertyName = "NullableAudioTranscriptionsCreateRequestTranscriptMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Cohere.OneOf<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>?), TypeInfoPropertyName = "NullableOneOfAudioTranscriptionsCreateVerboseResponseAudioTranscriptionsCreateJsonResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Cohere.AudioTranscriptionWord>))]
    internal sealed partial class AudioTranscriptionsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AudioTranscriptionsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static AudioTranscriptionsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private AudioTranscriptionsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Cohere.JsonConverters.OneOfJsonConverter<global::Cohere.AudioTranscriptionsCreateVerboseResponse, global::Cohere.AudioTranscriptionsCreateJsonResponse>());
            options.Converters.Add(new global::Cohere.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestResponseFormat)

                    || typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestResponseFormat?)

                    || typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie)

                    || typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie?)

                    || typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode)

                    || typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestResponseFormat))
                {
                    return new global::Cohere.JsonConverters.AudioTranscriptionsCreateRequestResponseFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestResponseFormat?))
                {
                    return new global::Cohere.JsonConverters.AudioTranscriptionsCreateRequestResponseFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie))
                {
                    return new global::Cohere.JsonConverters.AudioTranscriptionsCreateRequestTimestampGranularitieJsonConverter();
                }

                if (typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestTimestampGranularitie?))
                {
                    return new global::Cohere.JsonConverters.AudioTranscriptionsCreateRequestTimestampGranularitieNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode))
                {
                    return new global::Cohere.JsonConverters.AudioTranscriptionsCreateRequestTranscriptModeJsonConverter();
                }

                if (typeToConvert == typeof(global::Cohere.AudioTranscriptionsCreateRequestTranscriptMode?))
                {
                    return new global::Cohere.JsonConverters.AudioTranscriptionsCreateRequestTranscriptModeNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new AudioTranscriptionsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}