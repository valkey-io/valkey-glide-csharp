// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Diagnostics.CodeAnalysis;

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

public static partial class Ft
{
    #region Nested Enums

    /// <summary>
    /// Controls how a VSIM pre-filter (see <see cref="HybridVsimFilter"/>) is applied against the vector search.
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
    /// <returns>The result rows.</returns>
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
    ///     Vsim = new Ft.HybridVsimOptions { Field = "@vec", Vector = "$vec", K = 3 },
    ///     LoadFields = [new Ft.LoadField("title")],
    ///     Params = new Dictionary&lt;ValkeyValue, ValkeyValue&gt; { ["vec"] = ToBytes(0f, 0f) },
    /// });
    ///
    /// Console.WriteLine(rows.Length);  // 3
    /// Console.WriteLine(rows[0]["title"]);  // "hello world"
    /// </code>
    /// </example>
    public static Task<AggregateRow[]> HybridAsync(BaseClient client, ValkeyKey index, HybridOptions options)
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
    ///         Vsim = new Ft.HybridVsimOptions { Field = "@vec", Vector = "$vec", K = 3 },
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
    /// The fusion method of an FT.HYBRID command (<c>COMBINE</c>), which fuses the two scores into one ranking.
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

        /// <summary>
        /// Converts this fusion method to command arguments.
        /// </summary>
        internal abstract GlideString[] ToArgs();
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

        /// <inheritdoc/>
        internal override GlideString[] ToArgs()
        {
            List<GlideString> args = [];

            if (Constant.HasValue)
            {
                args.AddRange([ValkeyLiterals.CONSTANT, Constant.Value.ToGlideString()]);
            }

            if (Window.HasValue)
            {
                args.AddRange([ValkeyLiterals.WINDOW, Window.Value.ToGlideString()]);
            }

            if (!YieldScoreAs.IsNull)
            {
                args.AddRange([ValkeyLiterals.YIELD_SCORE_AS, YieldScoreAs]);
            }

            return [ValkeyLiterals.COMBINE, ValkeyLiterals.RRF, args.Count.ToGlideString(), .. args];
        }
    }

    /// <summary>
    /// Fuses the two result lists linearly as <c>alpha * search_score + beta * vsim_score</c> (<c>LINEAR</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridLinear : HybridCombine
    {
        /// <summary>
        /// Creates a linear fusion method with the server's default weights.
        /// </summary>
        public HybridLinear() { }

        /// <summary>
        /// Creates a linear fusion method with the given weights (<c>ALPHA alpha BETA beta</c>).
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

        /// <inheritdoc/>
        internal override GlideString[] ToArgs()
        {
            List<GlideString> args = [];

            if (Alpha.HasValue && Beta.HasValue)
            {
                args.AddRange([ValkeyLiterals.ALPHA, Alpha.Value.ToGlideString(), ValkeyLiterals.BETA, Beta.Value.ToGlideString()]);
            }

            if (Window.HasValue)
            {
                args.AddRange([ValkeyLiterals.WINDOW, Window.Value.ToGlideString()]);
            }

            if (!YieldScoreAs.IsNull)
            {
                args.AddRange([ValkeyLiterals.YIELD_SCORE_AS, YieldScoreAs]);
            }

            return [ValkeyLiterals.COMBINE, ValkeyLiterals.LINEAR, args.Count.ToGlideString(), .. args];
        }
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

        /// <inheritdoc/>
        internal override GlideString[] ToArgs()
        {
            List<GlideString> args = [ValkeyLiterals.EXPR, Expression];

            if (Window.HasValue)
            {
                args.AddRange([ValkeyLiterals.WINDOW, Window.Value.ToGlideString()]);
            }

            if (!YieldScoreAs.IsNull)
            {
                args.AddRange([ValkeyLiterals.YIELD_SCORE_AS, YieldScoreAs]);
            }

            return [ValkeyLiterals.COMBINE, ValkeyLiterals.FUNCTION, args.Count.ToGlideString(), .. args];
        }
    }

    /// <summary>
    /// The query, vector search and options of an FT.HYBRID command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridOptions
    {
        #region Private Fields

        /// <inheritdoc cref="Timeout" path="/summary"/>
        private readonly ulong? _timeoutMs;

        #endregion
        #region Public Properties

        /// <summary>
        /// The text, tag or numeric query (<c>SEARCH</c>).
        /// </summary>
        public required HybridSearchOptions Search { get; init; }

        /// <summary>
        /// The vector similarity search (<c>VSIM</c>).
        /// </summary>
        public required HybridVsimOptions Vsim { get; init; }

        /// <summary>
        /// The fusion method (see <see cref="HybridCombine"/>),
        /// or <see langword="null"/> for the server default (<c>COMBINE</c>).
        /// </summary>
        public HybridCombine? Combine { get; init; }

        /// <summary>
        /// Fields to load, <see cref="LoadAll"/>, or <see cref="LoadNone"/>.
        /// Defaults to <see cref="LoadNone"/>.
        /// </summary>
        public IEnumerable<LoadField>? LoadFields { get; init; } = LoadNone;

        /// <summary>
        /// Values for the <c>$name</c> references in <see cref="HybridVsimOptions.Vector"/> and the query expressions (<c>PARAMS</c>).
        /// </summary>
        public IDictionary<ValkeyValue, ValkeyValue> Params { get; init; } = new Dictionary<ValkeyValue, ValkeyValue>();

        /// <summary>
        /// Timeout for the hybrid query, or <see langword="null"/> for the server default (<c>TIMEOUT</c>).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is negative.</exception>
        public TimeSpan? Timeout
        {
            get => _timeoutMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
            init => _timeoutMs = value.HasValue ? TimeUtils.ToULongMs(value.Value, nameof(Timeout)) : null;
        }

        // TODO #725: Change to IEnumerable<AggregateClause>.
        /// <summary>
        /// The aggregate clauses applied after fusion.
        /// </summary>
        public IEnumerable<IAggregateClause> Clauses { get; init; } = [];

        #endregion
        #region Internal Methods

        /// <summary>
        /// Converts these options to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
        {
            List<GlideString> args = [.. Search.ToArgs(), .. Vsim.ToArgs()];

            if (Combine is not null)
            {
                args.AddRange(Combine.ToArgs());
            }

            args.AddRange(LoadField.ToArgs(LoadFields));
            args.AddRange(Request.ToParams(Params));

            if (_timeoutMs.HasValue)
            {
                args.Add(ValkeyLiterals.TIMEOUT);
                args.Add(_timeoutMs.Value.ToGlideString());
            }

            args.AddRange(Clauses.SelectMany(clause => clause.ToArgs()));

            return [.. args];
        }

        #endregion
    }

    /// <summary>
    /// The text, tag or numeric query of an FT.HYBRID command (<c>SEARCH</c>), fused with the vector search.
    /// Vector queries belong in <see cref="HybridVsimOptions"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridSearchOptions
    {
        /// <summary>
        /// The text, tag or numeric query, in the FT.SEARCH query language. Must not be a vector query.
        /// </summary>
        public required ValkeyValue Query { get; init; }

        /// <summary>
        /// Exposes this query's score under the given name, or <see cref="ValkeyValue.Null"/> for none (<c>YIELD_SCORE_AS</c>).
        /// The name must differ from the fused score's name and from any column <see cref="HybridOptions.LoadFields"/> emits.
        /// </summary>
        public ValkeyValue YieldScoreAs { get; init; }

        /// <summary>
        /// Converts a <see cref="string"/> to a <see cref="HybridSearchOptions"/>.
        /// </summary>
        /// <param name="query">The query expression.</param>
        public static implicit operator HybridSearchOptions(string query)
            => new() { Query = query };

        /// <summary>
        /// Converts a <see cref="ValkeyValue"/> to a <see cref="HybridSearchOptions"/>.
        /// </summary>
        /// <param name="query">The query value.</param>
        public static implicit operator HybridSearchOptions(ValkeyValue query)
            => new() { Query = query };

        internal GlideString[] ToArgs() => YieldScoreAs.IsNull
            ? [ValkeyLiterals.SEARCH, Query]
            : [ValkeyLiterals.SEARCH, Query, ValkeyLiterals.YIELD_SCORE_AS, YieldScoreAs];
    }

    /// <summary>
    /// The vector similarity search of an FT.HYBRID command (<c>VSIM</c>), fused with the text, tag or numeric query.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridVsimOptions
    {
        #region Public Properties

        /// <summary>
        /// The vector attribute to search, as an attribute reference such as <c>@vec</c> (<c>VSIM @field</c>).
        /// </summary>
        public required ValkeyValue Field { get; init; }

        /// <summary>
        /// A reference to the query vector, such as <c>$vec</c> (<c>VSIM @field $param</c>).
        /// The vector itself must be added to <see cref="HybridOptions.Params"/> under the same name, without the <c>$</c>.
        /// </summary>
        public required ValkeyValue Vector { get; init; }

        /// <summary>
        /// The number of nearest neighbours the vector search retrieves for fusion,
        /// or <see langword="null"/> for the server default (<c>K</c>).
        /// </summary>
        public long? K { get; init; }

        /// <summary>
        /// The HNSW search-time effort, or <see langword="null"/>
        /// for the  HNSW field's value (<c>EF_RUNTIME</c>).
        /// </summary>
        public long? EfRuntime { get; init; }

        /// <summary>
        /// A pre-filter on the vector search, or <see langword="null"/> for none. See <see cref="HybridVsimFilter"/>.
        /// </summary>
        public HybridVsimFilter? Filter { get; init; }

        /// <summary>
        /// Exposes this search's similarity score under the given name, or <see cref="ValkeyValue.Null"/> for none (<c>YIELD_SCORE_AS</c>).
        /// The name must differ from the fused score's name and from any column <see cref="HybridOptions.LoadFields"/> emits.
        /// </summary>
        public ValkeyValue YieldScoreAs { get; init; }

        #endregion
        #region Internal Methods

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

        #endregion
    }

    /// <summary>
    /// A pre-filter applied to the vector search of <see cref="HybridVsimOptions"/>, written in the FT.SEARCH query language.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    /// <param name="expression">The filter expression.</param>
    [method: SetsRequiredMembers]
    public sealed class HybridVsimFilter(ValkeyValue expression)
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

    #endregion
}
