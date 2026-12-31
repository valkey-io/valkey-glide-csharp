// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

public static partial class Ft
{
    #region Public Methods

    /// <summary>
    /// Searches an index for documents matching a query.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to search.</param>
    /// <param name="query">The search query expression.</param>
    /// <returns>A <see cref="SearchResult"/> for the query.</returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index",
    ///     new Ft.CreateTextField("title"),
    ///     new Ft.CreateOptions { Prefixes = ["doc:"] });
    /// await client.HashSetAsync("doc:1", [new("title", "hello world")]);
    /// await client.HashSetAsync("doc:2", [new("title", "goodbye")]);
    ///
    /// var result = await Ft.SearchAsync(client, "index", "*");
    /// Console.WriteLine($"Total: {result.TotalResults}");  // 2
    /// </code>
    /// </example>
    public static Task<SearchResult> SearchAsync(BaseClient client, ValkeyKey index, ValkeyValue query)
        => client.Command(Request.FtSearch(index, query));

    /// <summary>
    /// Searches an index for documents matching a query.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to search.</param>
    /// <param name="query">The search query expression.</param>
    /// <param name="options">Additional options for the search command.</param>
    /// <returns>A <see cref="SearchResult"/> for the query.</returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index",
    ///     new Ft.CreateField[] { new Ft.CreateTextField("title"), new Ft.CreateNumericField("price") },
    ///     new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("title", "hello"), new("price", "10")]);
    /// await client.HashSetAsync("item:2", [new("title", "world"), new("price", "20")]);
    ///
    /// var result = await Ft.SearchAsync(client, "index", "*",
    ///     new Ft.SearchOptions
    ///     {
    ///         Limit = new Ft.SearchLimit { Count = 10 },
    ///         SortBy = new Ft.SearchSortBy { Field = "price", Order = SortOrder.Ascending },
    ///         Return = new Ft.SearchReturnField[] { "title", "price" },
    ///     });
    /// Console.WriteLine($"Total: {result.TotalResults}");  // 2
    /// </code>
    /// </example>
    public static Task<SearchResult> SearchAsync(BaseClient client, ValkeyKey index, ValkeyValue query, SearchOptions options)
        => client.Command(Request.FtSearch(index, query, options));

    #endregion
    #region Nested Types

    /// <summary>
    /// The options for a search operation.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
    public sealed class SearchOptions
    {
        #region Constants

        /// <summary>
        /// Requests document IDs without field content (<c>NOCONTENT</c>).
        /// </summary>
        public static readonly IEnumerable<SearchReturnField> NoContent = [];

        #endregion
        #region Private Fields

        /// <inheritdoc cref="Timeout" path="/summary"/>
        private readonly ulong? _timeoutMs;

        /// <inheritdoc cref="Return" path="/summary"/>
        // Copied to an array when set so that it only needs to be materialized once.
        private readonly SearchReturnField[]? _return;

        #endregion
        #region Public Properties

        /// <summary>
        /// Whether to allow partial results from available shards (<c>SOMESHARDS</c>).
        /// </summary>
        public bool SomeShards { get; init; }

        /// <summary>
        /// Whether to allow inconsistent results across shards (<c>INCONSISTENT</c>).
        /// </summary>
        public bool Inconsistent { get; init; }

        /// <summary>
        /// Restricts results to the given keys, or <see langword="null"/> for no restriction (<c>INKEYS</c>).
        /// </summary>
        public IEnumerable<ValkeyKey>? InKeys { get; init; }

        /// <summary>
        /// Whether proximity matching of text terms must be in order (<c>INORDER</c>).
        /// </summary>
        public bool InOrder { get; init; }

        /// <summary>
        /// Pagination offset and count, or <see langword="null"/> for server default (<c>LIMIT</c>).
        /// </summary>
        public SearchLimit? Limit { get; init; }

        /// <summary>
        /// Query parameter key/value pairs (<c>PARAMS</c>).
        /// </summary>
        public IDictionary<ValkeyValue, ValkeyValue> Params { get; init; } = new Dictionary<ValkeyValue, ValkeyValue>();

        /// <summary>
        /// Fields to return, <see cref="NoContent"/> for IDs only,
        /// or <see langword="null"/> for all fields (<c>RETURN</c>/<c>NOCONTENT</c>).
        /// </summary>
        public IEnumerable<SearchReturnField>? Return
        {
            get => _return;
            init => _return = value?.ToArray();
        }

        /// <summary>
        /// The slop value for proximity matching,
        /// or <see langword="null"/> for server default (<c>SLOP</c>).
        /// </summary>
        public long? Slop { get; init; }

        /// <summary>
        /// Sort options for the search results, or <see langword="null"/> for unsorted (<c>SORTBY</c>).
        /// </summary>
        public SearchSortBy? SortBy { get; init; }

        /// <summary>
        /// Module timeout override, or <see langword="null"/> for server default (<c>TIMEOUT</c>).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is negative.</exception>
        public TimeSpan? Timeout
        {
            get => _timeoutMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
            init => _timeoutMs = value.HasValue ? TimeUtils.ToULongMs(value.Value, nameof(Timeout)) : null;
        }

        /// <summary>
        /// Whether to disable stemming on query terms (<c>VERBATIM</c>).
        /// </summary>
        public bool Verbatim { get; init; }

        /// <summary>
        /// Whether to return each document's relevance score (<c>WITHSCORES</c>).
        /// The score is populated in <see cref="SearchDocument.Score"/>.
        /// </summary>
        public bool WithScores { get; init; }

        #endregion
        #region Internal Methods

        /// <summary>
        /// Converts these options to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
        {
            List<GlideString> args = [];

            var isNoContent = _return is { Length: 0 };

            if (SomeShards)
            {
                args.Add(ValkeyLiterals.SOMESHARDS);
            }

            if (Inconsistent)
            {
                args.Add(ValkeyLiterals.INCONSISTENT);
            }

            if (InKeys is not null)
            {
                args.AddRange(Request.ToKeywordCountArgs(ValkeyLiterals.INKEYS, InKeys.ToGlideStrings()));
            }

            if (InOrder)
            {
                args.Add(ValkeyLiterals.INORDER);
            }

            if (Limit is not null)
            {
                args.Add(ValkeyLiterals.LIMIT);
                args.Add(Limit.Offset.ToGlideString());
                args.Add(Limit.Count.ToGlideString());
            }

            if (isNoContent)
            {
                args.Add(ValkeyLiterals.NOCONTENT);
            }

            args.AddRange(Request.ToParams(Params));

            if (_return is { Length: > 0 })
            {
                GlideString[] fieldArgs = [.. _return.SelectMany(field => field.ToArgs())];
                args.AddRange(Request.ToKeywordCountArgs(ValkeyLiterals.RETURN, fieldArgs));
            }

            if (Slop.HasValue)
            {
                args.Add(ValkeyLiterals.SLOP);
                args.Add(Slop.Value.ToGlideString());
            }

            if (SortBy is not null)
            {
                args.Add(ValkeyLiterals.SORTBY);
                args.Add(SortBy.Field);
                args.AddRange(SortBy.Order.ToArgs());
            }

            if (_timeoutMs.HasValue)
            {
                args.Add(ValkeyLiterals.TIMEOUT);
                args.Add(_timeoutMs.Value.ToGlideString());
            }

            if (Verbatim)
            {
                args.Add(ValkeyLiterals.VERBATIM);
            }

            if (WithScores)
            {
                args.Add(ValkeyLiterals.WITHSCORES);
            }

            // TODO valkey-io/valkey-glide#7968: Send WITHSORTKEYS under NOCONTENT once glide-core parses that reply shape.
            if (SortBy is { WithSortKeys: true } && !isNoContent)
            {
                args.Add(ValkeyLiterals.WITHSORTKEYS);
            }

            return [.. args];
        }

        #endregion
    }

    /// <summary>
    /// Limit options for a search operation.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
    public sealed class SearchLimit
    {
        /// <summary>
        /// Number of results to return (<c>num</c>).
        /// </summary>
        public required long Count { get; init; }

        /// <summary>
        /// Number of results to skip (<c>offset</c>).
        /// No results are skipped by default.
        /// </summary>
        public long Offset { get; init; } = 0;
    }

    /// <summary>
    /// A field to include in the results from a search operation.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
    public sealed class SearchReturnField
    {
        /// <summary>
        /// The field name to return (<c>field</c>).
        /// </summary>
        public required ValkeyValue Field { get; init; }

        /// <summary>
        /// An optional alias for the field in results (<c>AS name</c>).
        /// </summary>
        public ValkeyValue Name { get; init; }

        /// <summary>
        /// Converts a <see cref="string"/> to a <see cref="SearchReturnField"/>.
        /// </summary>
        /// <param name="field">The field name.</param>
        public static implicit operator SearchReturnField(string field)
            => new() { Field = field };

        /// <summary>
        /// Converts a <see cref="ValkeyValue"/> to a <see cref="SearchReturnField"/>.
        /// </summary>
        /// <param name="field">The field value.</param>
        public static implicit operator SearchReturnField(ValkeyValue field)
            => new() { Field = field };

        /// <summary>
        /// Converts this field to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
            => Name.IsNull ? [Field] : [Field, ValkeyLiterals.AS, Name];
    }

    /// <summary>
    /// Sort options for results from a search operation.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
    public sealed class SearchSortBy
    {
        /// <summary>
        /// The field name to sort by (<c>field</c>).
        /// </summary>
        public required ValkeyValue Field { get; init; }

        /// <summary>
        /// The sort direction (<c>ASC</c>/<c>DESC</c>).
        /// Defaults to <see cref="SortOrder.Default"/>.
        /// </summary>
        public SortOrder Order { get; init; } = SortOrder.Default;

        /// <summary>
        /// Whether to include the sort key value in each result (<c>WITHSORTKEYS</c>).
        /// </summary>
        public bool WithSortKeys { get; init; }

        /// <summary>
        /// Converts a <see cref="string"/> to a <see cref="SearchSortBy"/>.
        /// </summary>
        /// <param name="field">The field name.</param>
        public static implicit operator SearchSortBy(string field)
            => new() { Field = field };

        /// <summary>
        /// Converts a <see cref="ValkeyValue"/> to a <see cref="SearchSortBy"/>.
        /// </summary>
        /// <param name="field">The field value.</param>
        public static implicit operator SearchSortBy(ValkeyValue field)
            => new() { Field = field };
    }

    /// <summary>
    /// Results from a search operation.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
    public sealed class SearchResult
    {
        internal SearchResult(long totalResults, SearchDocument[] documents)
        {
            TotalResults = totalResults;
            Documents = documents;
        }

        /// <summary>
        /// The total number of documents matching the query across the entire index.
        /// </summary>
        public long TotalResults { get; }

        /// <summary>
        /// Search result documents.
        /// </summary>
        public SearchDocument[] Documents { get; }
    }

    /// <summary>
    /// A document returned from a search operation.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
    public sealed class SearchDocument
    {
        internal SearchDocument(
            ValkeyKey key,
            IDictionary<ValkeyValue, ValkeyValue> fields,
            ValkeyValue sortKey = default,
            double? score = null)
        {
            Key = key;
            Fields = fields;
            SortKey = sortKey;
            Score = score;
        }

        /// <summary>
        /// The document key (e.g. the Valkey key name).
        /// </summary>
        public ValkeyKey Key { get; }

        /// <summary>
        /// The document's field data as key-value pairs.
        /// </summary>
        public IDictionary<ValkeyValue, ValkeyValue> Fields { get; }

        /// <summary>
        /// The document's sort key,
        /// or <see cref="ValkeyValue.Null"/> if not reported by the server.
        /// </summary>
        public ValkeyValue SortKey { get; }

        /// <summary>
        /// The document's relevance score,
        /// or <see langword="null"/> if not reported by the server.
        /// </summary>
        public double? Score { get; }
    }

    #endregion
}
