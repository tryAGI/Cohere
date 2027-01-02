
#nullable enable

namespace Cohere
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class V2RerankRequest
    {
        /// <summary>
        /// The identifier of one of the available [Rerank models](https://docs.cohere.com/docs/rerank).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Model { get; set; }

        /// <summary>
        /// The search query
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("query")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Query { get; set; }

        /// <summary>
        /// A list of texts that will be compared to the `query`.<br/>
        /// For optimal performance we recommend against sending more than 1,000 documents in a single request.<br/>
        /// **Note**: long documents will automatically be truncated to the value of `max_tokens_per_doc`.<br/>
        /// **Note**: structured data should be formatted as YAML strings for best performance.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("documents")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Documents { get; set; }

        /// <summary>
        /// Limits the number of returned rerank results to the specified value. If not passed, all the rerank results will be returned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("top_n")]
        public int? TopN { get; set; }

        /// <summary>
        /// Defaults to `4096`. Long documents will be automatically truncated to the specified number of tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_tokens_per_doc")]
        public int? MaxTokensPerDoc { get; set; }

        /// <summary>
        /// When enabled, the API response will include the relevant spans of each document that contributed to its rank. This feature is only supported for [Rerank v5](https://docs.cohere.com/docs/rerank) and newer models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("relevant_spans")]
        public global::Cohere.RerankRelevantSpans? RelevantSpans { get; set; }

        /// <summary>
        /// Controls how early the request is handled. Lower numbers indicate higher priority (default: 0, the highest). When the system is under load, higher-priority requests are processed first and are the least likely to be dropped.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("priority")]
        public int? Priority { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="V2RerankRequest" /> class.
        /// </summary>
        /// <param name="model">
        /// The identifier of one of the available [Rerank models](https://docs.cohere.com/docs/rerank).
        /// </param>
        /// <param name="query">
        /// The search query
        /// </param>
        /// <param name="documents">
        /// A list of texts that will be compared to the `query`.<br/>
        /// For optimal performance we recommend against sending more than 1,000 documents in a single request.<br/>
        /// **Note**: long documents will automatically be truncated to the value of `max_tokens_per_doc`.<br/>
        /// **Note**: structured data should be formatted as YAML strings for best performance.
        /// </param>
        /// <param name="topN">
        /// Limits the number of returned rerank results to the specified value. If not passed, all the rerank results will be returned.
        /// </param>
        /// <param name="maxTokensPerDoc">
        /// Defaults to `4096`. Long documents will be automatically truncated to the specified number of tokens.
        /// </param>
        /// <param name="relevantSpans">
        /// When enabled, the API response will include the relevant spans of each document that contributed to its rank. This feature is only supported for [Rerank v5](https://docs.cohere.com/docs/rerank) and newer models.
        /// </param>
        /// <param name="priority">
        /// Controls how early the request is handled. Lower numbers indicate higher priority (default: 0, the highest). When the system is under load, higher-priority requests are processed first and are the least likely to be dropped.<br/>
        /// Default Value: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public V2RerankRequest(
            string model,
            string query,
            global::System.Collections.Generic.IList<string> documents,
            int? topN,
            int? maxTokensPerDoc,
            global::Cohere.RerankRelevantSpans? relevantSpans,
            int? priority)
        {
            this.Model = model ?? throw new global::System.ArgumentNullException(nameof(model));
            this.Query = query ?? throw new global::System.ArgumentNullException(nameof(query));
            this.Documents = documents ?? throw new global::System.ArgumentNullException(nameof(documents));
            this.TopN = topN;
            this.MaxTokensPerDoc = maxTokensPerDoc;
            this.RelevantSpans = relevantSpans;
            this.Priority = priority;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="V2RerankRequest" /> class.
        /// </summary>
        public V2RerankRequest()
        {
        }

    }
}