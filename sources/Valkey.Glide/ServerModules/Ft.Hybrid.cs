// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Diagnostics.CodeAnalysis;

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

public static partial class Ft
{
    #region Nested Enums

    /// <summary>
    /// Controls how a VSIM pre-filter (see <see cref="HybridOptions.VsimFilter"/>) is applied against the vector search.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public enum HybridFilterPolicy
    {
        /// <summary>
        /// Applies the filter to each candidate as it is produced (<c>ADHOC</c>).
        /// </summary>
        Adhoc,

        /// <summary>
        /// Applies the filter to batches of candidates drawn from the vector index (<c>BATCHES</c>).
        /// </summary>
        Batches,
    }

    #endregion
    #region Public Methods

    /// <summary>
    /// Combines a text, tag or numeric query with a vector similarity search and returns the fused, ranked results.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to query.</param>
    /// <param name="options">The query, the vector search, and the options for the hybrid query.</param>
    /// <returns>
    /// An array of result row dictionaries. Without a <c>LOAD</c> clause, each row contains only the document key
    /// and the fused score.
    /// </returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index",
    ///     [
    ///         new Ft.CreateTextField("title"),
    ///         new Ft.CreateVectorFieldFlat { Identifier = "vec", Dimensions = 2, DistanceMetric = Ft.DistanceMetric.Euclidean },
    ///     ],
    ///     new Ft.CreateOptions { Prefixes = ["item:"] });
    /// byte[] ToBytes(params float[] values) => values.SelectMany(BitConverter.GetBytes).ToArray();
    /// await client.HashSetAsync("item:1", [new("title", "hello world"), new("vec", ToBytes(0f, 0f))]);
    /// await client.HashSetAsync("item:2", [new("title", "hello there"), new("vec", ToBytes(1f, 1f))]);
    /// await client.HashSetAsync("item:3", [new("title", "goodbye"), new("vec", ToBytes(5f, 5f))]);
    ///
    /// var rows = await Ft.HybridAsync(client, "index", new Ft.HybridOptions
    /// {
    ///     Search = "hello",
    ///     Vsim = new Ft.HybridOptions.VsimOptions { Field = "@vec", Vector = "$vec", K = 3 },
    ///     LoadFields = [new Ft.LoadField("title")],
    ///     Params = new Dictionary&lt;ValkeyValue, ValkeyValue&gt; { ["vec"] = ToBytes(0f, 0f) },
    /// });
    ///
    /// Console.WriteLine(rows.Length);  // 3
    /// Console.WriteLine(rows[0]["title"]);  // "hello world"
    /// </code>
    /// </example>
    public static Task<IDictionary<ValkeyValue, ValkeyValue>[]> HybridAsync(BaseClient client, ValkeyKey index, HybridOptions options)
        => client.Command(Request.FtHybrid(index, options));

    /// <summary>
    /// Combines a text, tag or numeric query with a vector similarity search and returns the fused results
    /// one page at a time.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to query.</param>
    /// <param name="options">The query, the vector search, and the options for the hybrid query.</param>
    /// <param name="cursorOptions">The paging options of the cursor to open.</param>
    /// <returns>
    /// The first page of rows and the cursor to pass to <see cref="CursorReadAsync(BaseClient, AggregateCursor)"/> for the next page
    /// (see <see cref="Cursor.IsFinished"/>).
    /// </returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index",
    ///     [
    ///         new Ft.CreateTextField("title"),
    ///         new Ft.CreateVectorFieldFlat { Identifier = "vec", Dimensions = 2, DistanceMetric = Ft.DistanceMetric.Euclidean },
    ///     ],
    ///     new Ft.CreateOptions { Prefixes = ["item:"] });
    /// byte[] ToBytes(params float[] values) => values.SelectMany(BitConverter.GetBytes).ToArray();
    /// await client.HashSetAsync("item:1", [new("title", "hello world"), new("vec", ToBytes(0f, 0f))]);
    /// await client.HashSetAsync("item:2", [new("title", "hello there"), new("vec", ToBytes(1f, 1f))]);
    /// await client.HashSetAsync("item:3", [new("title", "goodbye"), new("vec", ToBytes(5f, 5f))]);
    ///
    /// var page = await Ft.HybridAsync(client, "index",
    ///     new Ft.HybridOptions
    ///     {
    ///         Search = "hello",
    ///         Vsim = new Ft.HybridOptions.VsimOptions { Field = "@vec", Vector = "$vec", K = 3 },
    ///         Params = new Dictionary&lt;ValkeyValue, ValkeyValue&gt; { ["vec"] = ToBytes(0f, 0f) },
    ///     },
    ///     new Ft.CursorOptions { Count = 2 });
    ///
    /// Console.WriteLine(page.Rows.Length);  // 2
    /// Console.WriteLine(page.Cursor.IsFinished);  // False
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration.
    /// </remarks>
    public static Task<AggregateCursorResult> HybridAsync(BaseClient client, ValkeyKey index, HybridOptions options, CursorOptions cursorOptions)
        => client.Command(Request.FtHybridWithCursor(index, options, cursorOptions));

    #endregion
    #region Internal Methods

    /// <summary>
    /// Converts the given <see cref="HybridFilterPolicy"/> to the corresponding command arguments.
    /// </summary>
    /// <param name="policy">The filter policy to convert.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="policy"/> is not a supported <see cref="HybridFilterPolicy"/> value.</exception>
    internal static GlideString[] ToArgs(this HybridFilterPolicy policy) => policy switch
    {
        HybridFilterPolicy.Adhoc => [ValkeyLiterals.ADHOC],
        HybridFilterPolicy.Batches => [ValkeyLiterals.BATCHES],
        _ => throw new ArgumentOutOfRangeException(nameof(policy)),
    };

    #endregion
    #region Nested Types

    /// <summary>
    /// Base class for the COMBINE clause of FT.HYBRID, which fuses the two scores into one ranking.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public abstract class HybridCombine
    {
        private protected HybridCombine() { }

        /// <summary>
        /// How many of each side's top results take part in fusion, or <see langword="null"/> for the server default (<c>WINDOW</c>).
        /// </summary>
        public long? Window { get; init; }

        /// <summary>
        /// Exposes the fused score under the given name instead of <c>__score</c>, or <see cref="ValkeyValue.Null"/>
        /// for the default (<c>YIELD_SCORE_AS</c>).
        /// </summary>
        public ValkeyValue YieldScoreAs { get; init; }

        private protected abstract GlideString Method { get; }

        internal GlideString[] ToArgs()
        {
            List<GlideString> subArgs = [.. MethodArgs()];
            if (Window.HasValue)
            {
                subArgs.AddRange([ValkeyLiterals.WINDOW, Window.Value.ToGlideString()]);
            }

            if (!YieldScoreAs.IsNull)
            {
                subArgs.AddRange([ValkeyLiterals.YIELD_SCORE_AS, YieldScoreAs]);
            }

            return [ValkeyLiterals.COMBINE, Method, subArgs.Count.ToGlideString(), .. subArgs];
        }

        private protected abstract IEnumerable<GlideString> MethodArgs();
    }

    /// <summary>
    /// Fuses the two result lists using Reciprocal Rank Fusion (<c>RRF</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridRrf : HybridCombine
    {
        /// <summary>
        /// The RRF constant, or <see langword="null"/> for the server default (<c>CONSTANT</c>).
        /// </summary>
        public double? Constant { get; init; }

        private protected override GlideString Method => ValkeyLiterals.RRF;

        private protected override IEnumerable<GlideString> MethodArgs()
            => Constant.HasValue ? [ValkeyLiterals.CONSTANT, Constant.Value.ToGlideString()] : [];
    }

    /// <summary>
    /// Fuses the two result lists linearly as <c>alpha * search_score + beta * vsim_score</c> (<c>LINEAR</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridLinear : HybridCombine
    {
        /// <summary>
        /// Creates a linear fusion with the server's default weights.
        /// </summary>
        public HybridLinear() { }

        /// <summary>
        /// Creates a linear fusion with the given weights (<c>ALPHA alpha BETA beta</c>).
        /// </summary>
        /// <param name="alpha">The weight of the text, tag or numeric query's score.</param>
        /// <param name="beta">The weight of the vector search's score.</param>
        public HybridLinear(double alpha, double beta)
        {
            Alpha = alpha;
            Beta = beta;
        }

        /// <summary>
        /// The weight of the text, tag or numeric query's score, or <see langword="null"/> for the server default.
        /// </summary>
        public double? Alpha { get; }

        /// <summary>
        /// The weight of the vector search's score, or <see langword="null"/> for the server default.
        /// </summary>
        public double? Beta { get; }

        private protected override GlideString Method => ValkeyLiterals.LINEAR;

        private protected override IEnumerable<GlideString> MethodArgs()
            => Alpha.HasValue && Beta.HasValue
                ? [ValkeyLiterals.ALPHA, Alpha.Value.ToGlideString(), ValkeyLiterals.BETA, Beta.Value.ToGlideString()]
                : [];
    }

    /// <summary>
    /// Fuses the two result lists using a caller-supplied expression (<c>FUNCTION</c>), written in the same language as
    /// <see cref="AggregateApply.Expression"/>. Each score is reachable through its <c>YieldScoreAs</c> name, if one is set.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridFunction : HybridCombine
    {
        /// <summary>
        /// The fusion expression, such as <c>@search_score + @vsim_score</c> (<c>EXPR</c>).
        /// </summary>
        public required ValkeyValue Expression { get; init; }

        private protected override GlideString Method => ValkeyLiterals.FUNCTION;

        private protected override IEnumerable<GlideString> MethodArgs() => [ValkeyLiterals.EXPR, Expression];
    }

    /// <summary>
    /// The query, vector search and options of an FT.HYBRID command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridOptions
    {
        /// <summary>
        /// The text, tag or numeric query (<c>SEARCH</c>).
        /// </summary>
        public required SearchOptions Search { get; init; }

        /// <summary>
        /// The vector similarity search (<c>VSIM</c>).
        /// </summary>
        public required VsimOptions Vsim { get; init; }

        /// <summary>
        /// The score fusion method (<see cref="HybridRrf"/>, <see cref="HybridLinear"/> or
        /// <see cref="HybridFunction"/>), or <see langword="null"/> for the server default (<c>COMBINE</c>).
        /// </summary>
        public HybridCombine? Combine { get; init; }

        /// <summary>
        /// Fields to load, using the same <see cref="LoadField"/> entries as FT.AGGREGATE,
        /// <see cref="LoadAll"/>, or <see cref="LoadNone"/> (the default).
        /// </summary>
        public IEnumerable<LoadField>? LoadFields { get; init; } = LoadNone;

        /// <summary>
        /// Values for the <c>$name</c> references in <see cref="VsimOptions.Vector"/> and the query expressions (<c>PARAMS</c>).
        /// </summary>
        public IDictionary<ValkeyValue, ValkeyValue> Params { get; init; } = new Dictionary<ValkeyValue, ValkeyValue>();

        /// <summary>
        /// Timeout for the hybrid query, or <see langword="null"/> for the server default (<c>TIMEOUT</c>).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is negative.</exception>
        public TimeSpan? Timeout
        {
            get => TimeoutMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
            init => TimeoutMs = value.HasValue ? TimeUtils.ToULongMs(value.Value, nameof(Timeout)) : null;
        }

        /// <summary>
        /// The FILTER, LIMIT, GROUPBY, SORTBY and APPLY clauses applied after fusion.
        /// FT.HYBRID applies a LIMIT of 10 rows when no <see cref="AggregateLimit"/> clause is given.
        /// </summary>
        public IEnumerable<IAggregateClause> Clauses { get; init; } = [];

        internal ulong? TimeoutMs { get; private init; }

        /// <summary>
        /// The text, tag or numeric query of an FT.HYBRID command (<c>SEARCH</c>), fused with the vector search.
        /// Vector queries belong in <see cref="VsimOptions"/>.
        /// </summary>
        /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
        public sealed class SearchOptions
        {
            /// <summary>
            /// The text, tag or numeric query, in the FT.SEARCH query language. Must not be a vector query.
            /// </summary>
            public required ValkeyValue Query { get; init; }

            /// <summary>
            /// Exposes this query's score under the given name, or <see cref="ValkeyValue.Null"/> for none (<c>YIELD_SCORE_AS</c>).
            /// The name must differ from the fused score's name and from any column <see cref="LoadFields"/> emits.
            /// </summary>
            public ValkeyValue YieldScoreAs { get; init; }

            /// <summary>
            /// Converts a <see cref="string"/> to a <see cref="SearchOptions"/>.
            /// </summary>
            /// <param name="query">The query expression.</param>
            public static implicit operator SearchOptions(string query)
                => new() { Query = query };

            /// <summary>
            /// Converts a <see cref="ValkeyValue"/> to a <see cref="SearchOptions"/>.
            /// </summary>
            /// <param name="query">The query value.</param>
            public static implicit operator SearchOptions(ValkeyValue query)
                => new() { Query = query };

            internal GlideString[] ToArgs() => YieldScoreAs.IsNull
                ? [ValkeyLiterals.SEARCH, Query]
                : [ValkeyLiterals.SEARCH, Query, ValkeyLiterals.YIELD_SCORE_AS, YieldScoreAs];
        }

        /// <summary>
        /// A pre-filter applied to the vector search of <see cref="VsimOptions"/>, written in the FT.SEARCH query language.
        /// </summary>
        /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
        /// <param name="expression">The filter expression.</param>
        [method: SetsRequiredMembers]
        public sealed class VsimFilter(ValkeyValue expression)
        {
            /// <summary>
            /// The filter expression, in the FT.SEARCH query language.
            /// </summary>
            public required ValkeyValue Expression { get; init; } = expression;

            /// <summary>
            /// Controls how the filter is applied, or <see langword="null"/> for the server default (<c>POLICY</c>).
            /// </summary>
            public HybridFilterPolicy? Policy { get; init; }

            internal GlideString[] ToArgs() => Policy.HasValue
                ? [ValkeyLiterals.FILTER, 3.ToGlideString(), Expression, ValkeyLiterals.POLICY, .. Policy.Value.ToArgs()]
                : [ValkeyLiterals.FILTER, Expression];
        }

        /// <summary>
        /// The vector similarity search of an FT.HYBRID command (<c>VSIM</c>), fused with the text, tag or numeric query.
        /// </summary>
        /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
        public sealed class VsimOptions
        {
            /// <summary>
            /// The vector attribute to search, as an attribute reference such as <c>@vec</c> (<c>VSIM @field</c>).
            /// </summary>
            public required ValkeyValue Field { get; init; }

            /// <summary>
            /// A reference to the query vector, such as <c>$vec</c> (<c>VSIM @field $param</c>).
            /// The vector itself must be added to <see cref="Params"/> under the same name, without the <c>$</c>.
            /// </summary>
            public required ValkeyValue Vector { get; init; }

            /// <summary>
            /// The number of nearest neighbours to return, or <see langword="null"/> for the server default (<c>K</c>).
            /// </summary>
            public long? K { get; init; }

            /// <summary>
            /// The HNSW search-time effort, or <see langword="null"/> for the server default (<c>EF_RUNTIME</c>).
            /// </summary>
            public long? EfRuntime { get; init; }

            /// <summary>
            /// A pre-filter on the vector search, or <see langword="null"/> for none. See <see cref="VsimFilter"/>.
            /// </summary>
            public VsimFilter? Filter { get; init; }

            /// <summary>
            /// Exposes this search's similarity score under the given name, or <see cref="ValkeyValue.Null"/> for none (<c>YIELD_SCORE_AS</c>).
            /// The name must differ from the fused score's name and from any column <see cref="LoadFields"/> emits.
            /// </summary>
            public ValkeyValue YieldScoreAs { get; init; }

            internal GlideString[] ToArgs()
            {
                List<GlideString> args = [ValkeyLiterals.VSIM, Field, Vector];

                List<GlideString> knnArgs = [];
                if (K.HasValue)
                {
                    knnArgs.AddRange([ValkeyLiterals.K, K.Value.ToGlideString()]);
                }

                if (EfRuntime.HasValue)
                {
                    knnArgs.AddRange([ValkeyLiterals.EF_RUNTIME, EfRuntime.Value.ToGlideString()]);
                }

                if (knnArgs.Count > 0)
                {
                    args.AddRange([ValkeyLiterals.KNN, knnArgs.Count.ToGlideString(), .. knnArgs]);
                }

                if (Filter is not null)
                {
                    args.AddRange(Filter.ToArgs());
                }

                if (!YieldScoreAs.IsNull)
                {
                    args.AddRange([ValkeyLiterals.YIELD_SCORE_AS, YieldScoreAs]);
                }

                return [.. args];
            }
        }
    }

    #endregion
}
