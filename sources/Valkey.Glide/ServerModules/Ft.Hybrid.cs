// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Diagnostics.CodeAnalysis;

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

public static partial class Ft
{
    #region Nested Enums

    /// <summary>
    /// Controls how a VSIM pre-filter (see <see cref="HybridVsimFilter"/>) is applied against the
    /// vector search. Only meaningful inside a counted VSIM FILTER block.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public enum HybridFilterPolicy
    {
        /// <summary>
        /// Applies the filter to each candidate as it is produced.
        /// Cannot be combined with <see cref="HybridVsimArm.EfRuntime"/>.
        /// </summary>
        Adhoc,

        /// <summary>
        /// Applies the filter to batches of candidates drawn from the vector index.
        /// Required for <see cref="HybridVsimFilter.BatchSize"/> to be set.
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
    /// <param name="searchArm">The text, tag or numeric query.</param>
    /// <param name="vsimArm">The vector similarity search.</param>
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
    /// var rows = await Ft.HybridAsync(client, "index",
    ///     new Ft.HybridSearchArm { Query = "hello" },
    ///     new Ft.HybridVsimArm { Field = "vec", Vector = ToBytes(0f, 0f), K = 3 });
    ///
    /// Console.WriteLine(rows.Length);  // 3
    /// Console.WriteLine(rows[0].ContainsKey("__key"));  // True
    /// </code>
    /// </example>
    public static Task<IDictionary<ValkeyValue, ValkeyValue>[]> HybridAsync(BaseClient client, ValkeyKey index, HybridSearchArm searchArm, HybridVsimArm vsimArm)
        => client.Command(Request.FtHybrid(index, searchArm, vsimArm));

    /// <summary>
    /// Combines a text, tag or numeric query with a vector similarity search, using additional options,
    /// and returns the fused, ranked results.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to query.</param>
    /// <param name="searchArm">The text, tag or numeric query.</param>
    /// <param name="vsimArm">The vector similarity search.</param>
    /// <param name="options">Additional options for the hybrid query.</param>
    /// <returns>An array of result row dictionaries, with any clauses in <paramref name="options"/> applied.</returns>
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
    /// var rows = await Ft.HybridAsync(client, "index",
    ///     new Ft.HybridSearchArm { Query = "hello" },
    ///     new Ft.HybridVsimArm { Field = "vec", Vector = ToBytes(0f, 0f), K = 3 },
    ///     new Ft.HybridOptions { Combine = new Ft.HybridRrf { Constant = 60 }, LoadFields = ["title"] });
    ///
    /// Console.WriteLine(rows[0]["title"]);  // "hello world"
    /// </code>
    /// </example>
    public static Task<IDictionary<ValkeyValue, ValkeyValue>[]> HybridAsync(BaseClient client, ValkeyKey index, HybridSearchArm searchArm, HybridVsimArm vsimArm, HybridOptions options)
        => client.Command(Request.FtHybrid(index, searchArm, vsimArm, options));

    /// <summary>
    /// Combines a text, tag or numeric query with a vector similarity search and returns the fused results
    /// one page at a time.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to query.</param>
    /// <param name="searchArm">The text, tag or numeric query.</param>
    /// <param name="vsimArm">The vector similarity search.</param>
    /// <param name="cursorOptions">The paging options of the cursor to open.</param>
    /// <returns>
    /// The first page of rows and the cursor id to pass to <see cref="CursorReadAsync(BaseClient, ValkeyKey, long)"/> for the next page
    /// (<c>0</c> once the cursor is exhausted).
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
    ///     new Ft.HybridSearchArm { Query = "hello" },
    ///     new Ft.HybridVsimArm { Field = "vec", Vector = ToBytes(0f, 0f), K = 3 },
    ///     new Ft.CursorOptions { Count = 2 });
    ///
    /// Console.WriteLine(page.Rows.Length);  // 2
    /// Console.WriteLine(page.CursorId != 0);  // True
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration.
    /// </remarks>
    public static Task<CursorResult> HybridAsync(BaseClient client, ValkeyKey index, HybridSearchArm searchArm, HybridVsimArm vsimArm, CursorOptions cursorOptions)
        => client.Command(Request.FtHybridWithCursor(index, searchArm, vsimArm, null, cursorOptions));

    /// <summary>
    /// Combines a text, tag or numeric query with a vector similarity search, using additional options,
    /// and returns the fused results one page at a time.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to query.</param>
    /// <param name="searchArm">The text, tag or numeric query.</param>
    /// <param name="vsimArm">The vector similarity search.</param>
    /// <param name="options">Additional options for the hybrid query.</param>
    /// <param name="cursorOptions">The paging options of the cursor to open.</param>
    /// <returns>
    /// The first page of rows and the cursor id to pass to <see cref="CursorReadAsync(BaseClient, ValkeyKey, long)"/> for the next page
    /// (<c>0</c> once the cursor is exhausted).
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
    ///     new Ft.HybridSearchArm { Query = "hello" },
    ///     new Ft.HybridVsimArm { Field = "vec", Vector = ToBytes(0f, 0f), K = 3 },
    ///     new Ft.HybridOptions { LoadFields = ["title"] },
    ///     new Ft.CursorOptions { Count = 2 });
    ///
    /// Console.WriteLine(page.Rows.Length);  // 2
    /// Console.WriteLine(page.Rows[0]["title"]);  // "hello world"
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration.
    /// </remarks>
    public static Task<CursorResult> HybridAsync(BaseClient client, ValkeyKey index, HybridSearchArm searchArm, HybridVsimArm vsimArm, HybridOptions options, CursorOptions cursorOptions)
        => client.Command(Request.FtHybridWithCursor(index, searchArm, vsimArm, options, cursorOptions));

    #endregion
    #region Nested Types

    /// <summary>
    /// The SEARCH arm of an FT.HYBRID query: a non-vector text, tag or numeric query, fused with the VSIM arm.
    /// Vector queries belong in <see cref="HybridVsimArm"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridSearchArm
    {
        /// <summary>
        /// The text, tag or numeric query, in the FT.SEARCH query language. Must not be a vector query.
        /// </summary>
        public required ValkeyValue Query { get; init; }

        /// <summary>
        /// The scoring function used to rank this arm's results (<c>SCORER</c>),
        /// or <see langword="null"/> for the server default.
        /// </summary>
        public ValkeyValue Scorer { get; init; }

        /// <summary>
        /// Exposes this arm's score under the given column name, usable in aggregate clauses.
        /// Cannot be loaded through <see cref="HybridOptions.LoadFields"/>.
        /// </summary>
        public ValkeyValue YieldScoreAs { get; init; }

        /// <summary>
        /// Converts a <see cref="string"/> to a <see cref="HybridSearchArm"/>.
        /// </summary>
        /// <param name="query">The query expression.</param>
        public static implicit operator HybridSearchArm(string query)
            => new() { Query = query };

        /// <summary>
        /// Converts a <see cref="ValkeyValue"/> to a <see cref="HybridSearchArm"/>.
        /// </summary>
        /// <param name="query">The query value.</param>
        public static implicit operator HybridSearchArm(ValkeyValue query)
            => new() { Query = query };

        internal GlideString[] ToArgs()
        {
            List<GlideString> args = [ValkeyLiterals.SEARCH, Query];
            if (!Scorer.IsNull)
            {
                args.Add(ValkeyLiterals.SCORER);
                args.Add((GlideString)Scorer);
            }

            if (!YieldScoreAs.IsNull)
            {
                args.Add(ValkeyLiterals.YIELD_SCORE_AS);
                args.Add((GlideString)YieldScoreAs);
            }

            return [.. args];
        }
    }

    /// <summary>
    /// A pre-filter applied to the vector search of the VSIM arm, written in the FT.SEARCH query language.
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
        /// Controls how the filter is applied (<c>POLICY</c>).
        /// Setting this sends the counted VSIM FILTER form.
        /// </summary>
        public HybridFilterPolicy? Policy { get; init; }

        /// <summary>
        /// The number of candidates drawn per batch, or <see langword="null"/> for the server default.
        /// Requires <see cref="Policy"/> to be <see cref="HybridFilterPolicy.Batches"/>.
        /// </summary>
        public long? BatchSize { get; init; }

        internal GlideString[] ToArgs()
        {
            if (BatchSize.HasValue && Policy != HybridFilterPolicy.Batches)
            {
                throw new ArgumentException($"{nameof(BatchSize)} requires {nameof(Policy)}={nameof(HybridFilterPolicy)}.{nameof(HybridFilterPolicy.Batches)}.");
            }

            List<GlideString> subArgs = [];
            if (Policy.HasValue)
            {
                subArgs.Add(ValkeyLiterals.POLICY);
                subArgs.Add(Policy.Value == HybridFilterPolicy.Adhoc ? ValkeyLiterals.ADHOC : ValkeyLiterals.BATCHES);
            }

            if (BatchSize.HasValue)
            {
                subArgs.Add(ValkeyLiterals.BATCH_SIZE);
                subArgs.Add(BatchSize.Value.ToGlideString());
            }

            if (subArgs.Count == 0)
            {
                return [ValkeyLiterals.FILTER, Expression];
            }

            long tokenCount = 1 + subArgs.Count;
            return [ValkeyLiterals.FILTER, tokenCount.ToGlideString(), Expression, .. subArgs];
        }
    }

    /// <summary>
    /// The VSIM arm of an FT.HYBRID query: a vector similarity search against a vector field, run
    /// alongside the SEARCH arm and fused with it.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridVsimArm
    {
        /// <summary>
        /// The vector field's identifier, without the leading <c>@</c> (added automatically).
        /// </summary>
        public required ValkeyValue Field { get; init; }

        /// <summary>
        /// The query vector, as raw bytes, or as a <c>$name</c> string referencing an entry in
        /// <see cref="HybridOptions.Params"/>. A string starting with <c>$</c> is always treated as a reference.
        /// </summary>
        public required ValkeyValue Vector { get; init; }

        /// <summary>
        /// The number of nearest neighbours to return, or <see langword="null"/> for the server default.
        /// </summary>
        public long? K { get; init; }

        /// <summary>
        /// HNSW search-time effort parameter.
        /// </summary>
        public long? EfRuntime { get; init; }

        /// <summary>
        /// Tunes how much of <see cref="K"/> each shard returns during a cluster fanout.
        /// </summary>
        public double? ShardKRatio { get; init; }

        /// <summary>
        /// Exposes this arm's score (the vector distance) under the given column name.
        /// Cannot be loaded through <see cref="HybridOptions.LoadFields"/>.
        /// </summary>
        public ValkeyValue YieldScoreAs { get; init; }

        /// <summary>
        /// A pre-filter on the vector search. See <see cref="HybridVsimFilter"/>.
        /// </summary>
        public HybridVsimFilter? Filter { get; init; }

        internal bool IsParamReference => Vector.Type == ValkeyValue.StorageType.String && Vector.ToString().StartsWith('$');

        internal GlideString[] ToArgs(GlideString paramRef)
        {
            if (EfRuntime.HasValue && Filter is { Policy: HybridFilterPolicy.Adhoc })
            {
                throw new ArgumentException(
                    $"{nameof(EfRuntime)} is not supported with {nameof(Filter)}.{nameof(HybridVsimFilter.Policy)}={nameof(HybridFilterPolicy)}.{nameof(HybridFilterPolicy.Adhoc)} " +
                        "(the server rejects this combination: \"EF_RUNTIME is irrelevant for POLICY ADHOC\").");
            }

            GlideString fieldRef = $"@{Field}";
            List<GlideString> args = [ValkeyLiterals.VSIM, fieldRef, paramRef];

            if (K.HasValue || EfRuntime.HasValue || ShardKRatio.HasValue)
            {
                List<GlideString> subArgs = [];
                if (K.HasValue)
                {
                    subArgs.Add(ValkeyLiterals.K);
                    subArgs.Add(K.Value.ToGlideString());
                }

                if (EfRuntime.HasValue)
                {
                    subArgs.Add(ValkeyLiterals.EF_RUNTIME);
                    subArgs.Add(EfRuntime.Value.ToGlideString());
                }

                if (ShardKRatio.HasValue)
                {
                    subArgs.Add(ValkeyLiterals.SHARD_K_RATIO);
                    subArgs.Add(ShardKRatio.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
                }

                args.Add(ValkeyLiterals.KNN);
                args.Add(subArgs.Count.ToGlideString());
                args.AddRange(subArgs);
            }

            if (!YieldScoreAs.IsNull)
            {
                args.Add(ValkeyLiterals.YIELD_SCORE_AS);
                args.Add((GlideString)YieldScoreAs);
            }

            if (Filter is not null)
            {
                args.AddRange(Filter.ToArgs());
            }

            return [.. args];
        }
    }

    /// <summary>
    /// Base class for the COMBINE clause of FT.HYBRID, which fuses the two arms' scores into one ranking.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public abstract class HybridCombine
    {
        internal abstract GlideString[] ToArgs();
    }

    /// <summary>
    /// Fuses the two arms' results using Reciprocal Rank Fusion (RRF).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridRrf : HybridCombine
    {
        /// <summary>
        /// The RRF constant. Must not be negative.
        /// </summary>
        public double? Constant { get; init; }

        /// <summary>
        /// How many of each arm's results take part in fusion.
        /// </summary>
        public long? Window { get; init; }

        /// <summary>
        /// Exposes the fused score under the given column name instead of the default <c>__score</c>.
        /// </summary>
        public ValkeyValue YieldScoreAs { get; init; }

        internal override GlideString[] ToArgs()
        {
            if (Constant is < 0)
            {
                throw new ArgumentException($"{nameof(Constant)} must not be negative.");
            }

            List<GlideString> subArgs = [];
            if (Constant.HasValue)
            {
                subArgs.Add(ValkeyLiterals.CONSTANT);
                subArgs.Add(Constant.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }

            if (Window.HasValue)
            {
                subArgs.Add(ValkeyLiterals.WINDOW);
                subArgs.Add(Window.Value.ToGlideString());
            }

            if (!YieldScoreAs.IsNull)
            {
                subArgs.Add(ValkeyLiterals.YIELD_SCORE_AS);
                subArgs.Add((GlideString)YieldScoreAs);
            }

            return [ValkeyLiterals.COMBINE, ValkeyLiterals.RRF, subArgs.Count.ToGlideString(), .. subArgs];
        }
    }

    /// <summary>
    /// Fuses the two arms' results linearly as <c>alpha * search_score + beta * vsim_score</c>.
    /// <see cref="Alpha"/> and <see cref="Beta"/> must both be set, or both be unset.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridLinear : HybridCombine
    {
        /// <summary>
        /// The SEARCH arm's weight, or <see langword="null"/> for the server default.
        /// </summary>
        public double? Alpha { get; init; }

        /// <summary>
        /// The VSIM arm's weight, or <see langword="null"/> for the server default.
        /// </summary>
        public double? Beta { get; init; }

        /// <summary>
        /// How many of each arm's results take part in fusion.
        /// </summary>
        public long? Window { get; init; }

        /// <summary>
        /// Exposes the fused score under the given column name instead of the default <c>__score</c>.
        /// </summary>
        public ValkeyValue YieldScoreAs { get; init; }

        internal override GlideString[] ToArgs()
        {
            if (Alpha.HasValue != Beta.HasValue)
            {
                throw new ArgumentException($"{nameof(Alpha)} and {nameof(Beta)} must both be set, or both left unset -- the server rejects writing exactly one of them.");
            }

            List<GlideString> subArgs = [];
            if (Alpha.HasValue)
            {
                subArgs.Add(ValkeyLiterals.ALPHA);
                subArgs.Add(Alpha.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }

            if (Beta.HasValue)
            {
                subArgs.Add(ValkeyLiterals.BETA);
                subArgs.Add(Beta.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }

            if (Window.HasValue)
            {
                subArgs.Add(ValkeyLiterals.WINDOW);
                subArgs.Add(Window.Value.ToGlideString());
            }

            if (!YieldScoreAs.IsNull)
            {
                subArgs.Add(ValkeyLiterals.YIELD_SCORE_AS);
                subArgs.Add((GlideString)YieldScoreAs);
            }

            return [ValkeyLiterals.COMBINE, ValkeyLiterals.LINEAR, subArgs.Count.ToGlideString(), .. subArgs];
        }
    }

    /// <summary>
    /// Fuses the two arms' results using a caller-supplied expression, written in the same language as
    /// <see cref="AggregateApply.Expression"/>. Each arm's score is reachable through its
    /// <see cref="HybridSearchArm.YieldScoreAs"/> alias, if one is set.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridFunction : HybridCombine
    {
        /// <summary>
        /// The fusion expression, as a raw string such as <c>"@__search_score + @__vector_score"</c>.
        /// </summary>
        public required ValkeyValue Expr { get; init; }

        /// <summary>
        /// How many of each arm's results take part in fusion, or <see langword="null"/> for the server default.
        /// </summary>
        public long? Window { get; init; }

        /// <summary>
        /// Exposes the fused score under the given column name instead of the default <c>__score</c>.
        /// </summary>
        public ValkeyValue YieldScoreAs { get; init; }

        internal override GlideString[] ToArgs()
        {
            List<GlideString> subArgs = [ValkeyLiterals.EXPR, (GlideString)Expr];
            if (Window.HasValue)
            {
                subArgs.Add(ValkeyLiterals.WINDOW);
                subArgs.Add(Window.Value.ToGlideString());
            }

            if (!YieldScoreAs.IsNull)
            {
                subArgs.Add(ValkeyLiterals.YIELD_SCORE_AS);
                subArgs.Add((GlideString)YieldScoreAs);
            }

            return [ValkeyLiterals.COMBINE, ValkeyLiterals.FUNCTION, subArgs.Count.ToGlideString(), .. subArgs];
        }
    }

    /// <summary>
    /// Options for the FT.HYBRID command, including its score fusion method and aggregate clauses.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class HybridOptions
    {
        /// <summary>
        /// The score fusion method (<see cref="HybridRrf"/>, <see cref="HybridLinear"/> or
        /// <see cref="HybridFunction"/>), or <see langword="null"/> for the server default.
        /// </summary>
        public HybridCombine? Combine { get; init; }

        /// <summary>
        /// Whether to load every field declared in the index. Takes priority over <see cref="LoadFields"/> when set.
        /// </summary>
        public bool LoadAll { get; init; }

        /// <summary>
        /// Fields to load, using the same <see cref="LoadField"/> entries as FT.AGGREGATE.
        /// Cannot include either arm's <c>YieldScoreAs</c> alias.
        /// </summary>
        public IEnumerable<LoadField>? LoadFields { get; init; }

        /// <summary>
        /// The FILTER, LIMIT, GROUPBY, SORTBY and APPLY clauses applied after fusion.
        /// FT.HYBRID applies a LIMIT of 10 rows when no <see cref="AggregateLimit"/> clause is given.
        /// </summary>
        public IEnumerable<IAggregateClause> Clauses { get; init; } = [];

        /// <summary>
        /// Whether to restrict the query to the local shard instead of fanning out across the cluster.
        /// </summary>
        public bool LocalOnly { get; init; }

        /// <summary>
        /// Overrides the timeout parameter of the module, in milliseconds.
        /// </summary>
        public TimeSpan? Timeout { get; init; }

        /// <summary>
        /// Key/value pairs for <c>$name</c> references in the VSIM vector and aggregate clause expressions.
        /// Each entry is sent as a PARAMS entry. An entry whose name collides with a generated vector
        /// parameter throws <see cref="ArgumentException"/>.
        /// </summary>
        public IDictionary<ValkeyValue, ValkeyValue> Params { get; init; } = new Dictionary<ValkeyValue, ValkeyValue>();

        /// <summary>
        /// The query dialect version, or <see langword="null"/> for the server default.
        /// Only dialect <c>2</c> is accepted by FT.HYBRID.
        /// </summary>
        public int? Dialect { get; init; }
    }

    #endregion
}
