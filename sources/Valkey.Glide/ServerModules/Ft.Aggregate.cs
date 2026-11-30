// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Diagnostics.CodeAnalysis;

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

public static partial class Ft
{
    #region Nested Enums

    /// <summary>
    /// Reducer functions for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public enum ReducerFunction
    {
        /// <summary>
        /// Counts the number of records in each group (<c>COUNT</c>).
        /// </summary>
        Count,

        /// <summary>
        /// Counts the number of distinct values of an expression (<c>COUNT_DISTINCT</c>).
        /// </summary>
        CountDistinct,

        /// <summary>
        /// Sums the values of an expression (<c>SUM</c>).
        /// </summary>
        Sum,

        /// <summary>
        /// Returns the minimum value of an expression (<c>MIN</c>).
        /// </summary>
        Min,

        /// <summary>
        /// Returns the maximum value of an expression (<c>MAX</c>).
        /// </summary>
        Max,

        /// <summary>
        /// Returns the average value of an expression (<c>AVG</c>).
        /// </summary>
        Avg,

        /// <summary>
        /// Returns the standard deviation of the values of an expression (<c>STDDEV</c>).
        /// </summary>
        Stddev,

        /// <summary>
        /// Returns all values of an expression as a list (<c>TOLIST</c>).
        /// </summary>
        ToList,

        /// <summary>
        /// Returns the value of an expression from a single record, optionally the first when ordered by
        /// another expression (<c>FIRST_VALUE</c>).
        /// </summary>
        FirstValue,

        /// <summary>
        /// Returns a random sample of the values of an expression (<c>RANDOM_SAMPLE</c>).
        /// </summary>
        RandomSample,
    }

    #endregion
    #region Nested Interfaces

    /// <summary>
    /// Base interface for all aggregate command clauses.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public interface IAggregateClause
    {
        /// <summary>
        /// Converts to command arguments.
        /// </summary>
        internal GlideString[] ToArgs();
    }

    #endregion
    #region Public Methods

    /// <summary>
    /// Runs an aggregate command against an index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to aggregate.</param>
    /// <param name="query">The search query expression.</param>
    /// <returns>An array of result row dictionaries</returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index",
    ///     [new Ft.CreateTextField("name"), new Ft.CreateTagField("category")],
    ///     new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget"), new("category", "electronics")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget"), new("category", "electronics")]);
    ///
    /// var rows = await Ft.AggregateAsync(client, "index", "*");
    ///
    /// Console.WriteLine($"Rows: {rows.Length}");                                                        // 2
    /// Console.WriteLine($"{rows[0]["name"]}: {rows[0]["category"]}");  // "Widget: electronics"
    /// Console.WriteLine($"{rows[1]["name"]}: {rows[1]["category"]}");  // "Gadget: electronics"
    /// </code>
    /// </example>
    public static Task<IDictionary<ValkeyValue, ValkeyValue>[]> AggregateAsync(BaseClient client, ValkeyKey index, ValkeyValue query)
        => client.Command(Request.FtAggregate(index, query));

    /// <summary>
    /// Runs an aggregate command against an index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to aggregate.</param>
    /// <param name="query">The search query expression.</param>
    /// <param name="options">Additional options for the aggregation command.</param>
    /// <returns>An array of result row dictionaries</returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index",
    ///     [new Ft.CreateTextField("name"), new Ft.CreateTagField("category")],
    ///     new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget"), new("category", "electronics")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget"), new("category", "electronics")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench"), new("category", "hardware")]);
    ///
    /// var rows = await Ft.AggregateAsync(client, "index", "*",
    ///     new Ft.AggregateOptions
    ///     {
    ///         Clauses =
    ///         [
    ///             new Ft.AggregateGroupBy
    ///             {
    ///                 Fields = ["@category"],
    ///                 Reducers = [Ft.AggregateReducer.Count().As("count")],
    ///             },
    ///             new Ft.AggregateSortBy { Expressions = [new Ft.AggregateSortExpression { Expression = "@count", Order = SortOrder.Descending }] },
    ///         ],
    ///     });
    ///
    /// Console.WriteLine($"Rows: {rows.Length}");                                                    // 2
    /// Console.WriteLine($"{rows[0]["category"]}: {rows[0]["count"]}");  // "electronics: 2"
    /// Console.WriteLine($"{rows[1]["category"]}: {rows[1]["count"]}");  // "hardware: 1"
    /// </code>
    /// </example>
    public static Task<IDictionary<ValkeyValue, ValkeyValue>[]> AggregateAsync(BaseClient client, ValkeyKey index, ValkeyValue query, AggregateOptions options)
        => client.Command(Request.FtAggregate(index, query, options));

    /// <summary>
    /// Runs an aggregate command against an index and returns the results one page at a time.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to aggregate.</param>
    /// <param name="query">The search query expression.</param>
    /// <param name="cursorOptions">The paging options of the cursor to open.</param>
    /// <returns>
    /// The first page of rows and the cursor id to pass to <see cref="CursorReadAsync(BaseClient, ValkeyKey, long)"/> for the next page
    /// (<c>0</c> once the cursor is exhausted).
    /// </returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index", [new Ft.CreateTextField("name")], new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench")]);
    ///
    /// var page = await Ft.AggregateAsync(client, "index", "*", new Ft.CursorOptions { Count = 2 });
    ///
    /// Console.WriteLine(page.Rows.Length);  // 2
    /// Console.WriteLine(page.CursorId != 0);  // True
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration, because a cursor is a node-local resource.
    /// </remarks>
    public static Task<CursorResult> AggregateAsync(BaseClient client, ValkeyKey index, ValkeyValue query, CursorOptions cursorOptions)
        => client.Command(Request.FtAggregateWithCursor(index, query, null, cursorOptions));

    /// <summary>
    /// Runs an aggregate command against an index with additional options and returns the results one page at a time.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to aggregate.</param>
    /// <param name="query">The search query expression.</param>
    /// <param name="options">Additional options for the aggregation command.</param>
    /// <param name="cursorOptions">The paging options of the cursor to open.</param>
    /// <returns>
    /// The first page of rows and the cursor id to pass to <see cref="CursorReadAsync(BaseClient, ValkeyKey, long)"/> for the next page
    /// (<c>0</c> once the cursor is exhausted).
    /// </returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index", [new Ft.CreateTextField("name")], new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench")]);
    ///
    /// var page = await Ft.AggregateAsync(client, "index", "*",
    ///     new Ft.AggregateOptions { LoadFields = ["name"] },
    ///     new Ft.CursorOptions { Count = 2 });
    ///
    /// Console.WriteLine(page.Rows.Length);  // 2
    /// Console.WriteLine(page.Rows[0].ContainsKey("name"));  // True
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration, because a cursor is a node-local resource.
    /// </remarks>
    public static Task<CursorResult> AggregateAsync(BaseClient client, ValkeyKey index, ValkeyValue query, AggregateOptions options, CursorOptions cursorOptions)
        => client.Command(Request.FtAggregateWithCursor(index, query, options, cursorOptions));

    #endregion
    #region Private Methods

    private static GlideString ToLiteral(ReducerFunction function)
        => function switch
        {
            ReducerFunction.Count => ValkeyLiterals.COUNT,
            ReducerFunction.CountDistinct => ValkeyLiterals.COUNT_DISTINCT,
            ReducerFunction.Sum => ValkeyLiterals.SUM,
            ReducerFunction.Min => ValkeyLiterals.MIN,
            ReducerFunction.Max => ValkeyLiterals.MAX,
            ReducerFunction.Avg => ValkeyLiterals.AVG,
            ReducerFunction.Stddev => ValkeyLiterals.STDDEV,
            ReducerFunction.ToList => ValkeyLiterals.TOLIST,
            ReducerFunction.FirstValue => ValkeyLiterals.FIRST_VALUE,
            ReducerFunction.RandomSample => ValkeyLiterals.RANDOM_SAMPLE,
            _ => throw new ArgumentOutOfRangeException(nameof(function)),
        };

    #endregion
    #region Nested Classes

    /// <summary>
    /// Limit results for an aggregate command (<c>LIMIT</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateLimit : IAggregateClause
    {
        /// <summary>
        /// Number of results to return (<c>count</c>).
        /// </summary>
        public required long Count { get; init; }

        /// <summary>
        /// Number of results to skip (<c>offset</c>).
        /// </summary>
        public long Offset { get; init; } = 0;

        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs()
            => [ValkeyLiterals.LIMIT, Offset.ToGlideString(), Count.ToGlideString()];
    }

    /// <summary>
    /// Groups results by fields in an aggregate command (<c>GROUPBY</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateGroupBy : IAggregateClause
    {
        /// <summary>
        /// The fields to group by (<c>field</c>).
        /// </summary>
        public required IEnumerable<ValkeyValue> Fields { get; init; }

        /// <summary>
        /// Aggregate reducer functions applied to each group.
        /// </summary>
        public IEnumerable<AggregateReducer> Reducers { get; init; } = [];

        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs()
        {
            List<GlideString> args = [ValkeyLiterals.GROUPBY];

            args.Add(Fields.Count().ToGlideString());
            foreach (var field in Fields)
            {
                args.Add(field);
            }

            foreach (var reducer in Reducers)
            {
                args.AddRange(reducer.ToArgs());
            }

            return [.. args];
        }
    }

    /// <summary>
    /// A reducer function for an aggregation group. Build one with the static factory methods, for example
    /// <see cref="Count"/> or <see cref="Sum(ValkeyValue)"/>, and name its result with <see cref="As(ValkeyValue)"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateReducer
    {
        // TODO #685: Remove ReducerFunction and the public Function, Expressions and Name in the next major release.
        // TODO #686: Add the COUNT_DISTINCTISH and QUANTILE reducers.
        /// <summary>
        /// The reduction function to apply (<c>REDUCE</c>).
        /// </summary>
        public required ReducerFunction Function { get; init; }

        /// <summary>
        /// Arguments for the reducer function (<c>expression</c>).
        /// </summary>
        public IEnumerable<ValkeyValue> Expressions { get; init; } = [];

        /// <summary>
        /// An optional output property name (<c>AS</c>).
        /// </summary>
        public ValkeyValue Name { get; init; }

        /// <summary>
        /// Creates a reducer that counts the records in each group (<c>COUNT</c>).
        /// </summary>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Count()
            => Create(ReducerFunction.Count);

        /// <summary>
        /// Creates a reducer that counts the distinct values of an expression (<c>COUNT_DISTINCT</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer CountDistinct(ValkeyValue expression)
            => Create(ReducerFunction.CountDistinct, expression);

        /// <summary>
        /// Creates a reducer that sums the values of an expression (<c>SUM</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Sum(ValkeyValue expression)
            => Create(ReducerFunction.Sum, expression);

        /// <summary>
        /// Creates a reducer that returns the minimum value of an expression (<c>MIN</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Min(ValkeyValue expression)
            => Create(ReducerFunction.Min, expression);

        /// <summary>
        /// Creates a reducer that returns the maximum value of an expression (<c>MAX</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Max(ValkeyValue expression)
            => Create(ReducerFunction.Max, expression);

        /// <summary>
        /// Creates a reducer that returns the average value of an expression (<c>AVG</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Avg(ValkeyValue expression)
            => Create(ReducerFunction.Avg, expression);

        /// <summary>
        /// Creates a reducer that returns the standard deviation of the values of an expression (<c>STDDEV</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Stddev(ValkeyValue expression)
            => Create(ReducerFunction.Stddev, expression);

        /// <summary>
        /// Creates a reducer that returns all values of an expression as a list (<c>TOLIST</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer ToList(ValkeyValue expression)
            => Create(ReducerFunction.ToList, expression);

        /// <summary>
        /// Creates a reducer that returns the value of an expression from the first record encountered in each group (<c>FIRST_VALUE</c>).
        /// </summary>
        /// <param name="expression">The expression whose value is returned.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer FirstValue(ValkeyValue expression)
            => Create(ReducerFunction.FirstValue, expression);

        /// <summary>
        /// Creates a reducer that returns the value of an expression from the record that sorts first by another
        /// expression (<c>FIRST_VALUE ... BY</c>).
        /// </summary>
        /// <param name="expression">The expression whose value is returned.</param>
        /// <param name="by">The expression and direction that choose the record. Ties keep the first record encountered.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer FirstValue(ValkeyValue expression, AggregateSortExpression by)
        {
            List<ValkeyValue> expressions = [expression, ValkeyLiterals.BY, by.Expression];
            switch (by.Order)
            {
                case SortOrder.Ascending:
                    expressions.Add(ValkeyLiterals.ASC);
                    break;
                case SortOrder.Descending:
                    expressions.Add(ValkeyLiterals.DESC);
                    break;
                case SortOrder.Default:
                default:
                    break;
            }

            return Create(ReducerFunction.FirstValue, [.. expressions]);
        }

        /// <summary>
        /// Creates a reducer that returns a uniform random sample of the values of an expression (<c>RANDOM_SAMPLE</c>).
        /// </summary>
        /// <param name="expression">The expression to sample.</param>
        /// <param name="size">The maximum number of values to sample. The server rejects values outside the range 0 to 1000.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer RandomSample(ValkeyValue expression, long size)
            => Create(ReducerFunction.RandomSample, expression, size);

        /// <summary>
        /// Returns a copy of this reducer that stores its result in a property with the given name (<c>AS</c>).
        /// </summary>
        /// <param name="name">The name of the output property.</param>
        /// <returns>The reducer with the name set.</returns>
        public AggregateReducer As(ValkeyValue name)
            => new() { Function = Function, Expressions = Expressions, Name = name };

        /// <summary>
        /// Converts to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
        {
            List<GlideString> args = [ValkeyLiterals.REDUCE, ToLiteral(Function)];

            args.Add(Expressions.Count().ToGlideString());
            foreach (var expr in Expressions)
            {
                args.Add(expr);
            }

            if (!Name.IsNull)
            {
                args.Add(ValkeyLiterals.AS);
                args.Add(Name);
            }

            return [.. args];
        }

        private static AggregateReducer Create(ReducerFunction function, params ValkeyValue[] expressions)
            => new() { Function = function, Expressions = expressions };
    }

    /// <summary>
    /// Sort options for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateSortBy : IAggregateClause
    {
        /// <summary>
        /// The sort expressions and their directions.
        /// </summary>
        public required IEnumerable<AggregateSortExpression> Expressions { get; init; }

        /// <summary>
        /// Optimizes sorting by only retaining the top <c>n</c> elements (<c>MAX num</c>).
        /// When <see langword="null"/>, the option is omitted.
        /// </summary>
        public long? Max { get; init; }

        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs()
        {
            int nargs = Expressions.Count() + Expressions.Count(e => e.Order != SortOrder.Default);
            List<GlideString> args = [ValkeyLiterals.SORTBY, nargs.ToGlideString()];

            foreach (var expr in Expressions)
            {
                args.Add(expr.Expression);
                switch (expr.Order)
                {
                    case SortOrder.Ascending:
                        args.Add(ValkeyLiterals.ASC);
                        break;
                    case SortOrder.Descending:
                        args.Add(ValkeyLiterals.DESC);
                        break;
                    case SortOrder.Default:
                    default:
                        break;
                }
            }

            if (Max.HasValue)
            {
                args.Add(ValkeyLiterals.MAX);
                args.Add(Max.Value.ToGlideString());
            }

            return [.. args];
        }
    }

    /// <summary>
    /// A sort expression for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateSortExpression
    {
        /// <summary>
        /// The expression to sort by (<c>expression</c>).
        /// </summary>
        public required ValkeyValue Expression { get; init; }

        /// <summary>
        /// The sort direction (<c>ASC</c>/<c>DESC</c>).
        /// </summary>
        public SortOrder Order { get; init; } = SortOrder.Default;

        /// <summary>
        /// Converts a <see cref="string"/> to an <see cref="AggregateSortExpression"/>.
        /// </summary>
        /// <param name="expression">The sort expression.</param>
        public static implicit operator AggregateSortExpression(string expression)
            => new() { Expression = expression };

        /// <summary>
        /// Converts a <see cref="ValkeyValue"/> to an <see cref="AggregateSortExpression"/>.
        /// </summary>
        /// <param name="expression">The sort expression.</param>
        public static implicit operator AggregateSortExpression(ValkeyValue expression)
            => new() { Expression = expression };
    }

    /// <summary>
    /// A filter expression for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <remarks>
    /// For FT.HYBRID, a <see cref="AggregateFilter"/> placed as the first clause after the VSIM arm
    /// is claimed by the server's VSIM parser as a VSIM pre-filter instead of an aggregate FILTER
    /// clause -- use <see cref="HybridOptions.Clauses"/> only after at least one other clause,
    /// or see <see cref="HybridVsimFilter"/> for an explicit VSIM pre-filter.
    /// </remarks>
    /// <param name="expression">The filter expression.</param>
    [method: SetsRequiredMembers]
    public sealed class AggregateFilter(ValkeyValue expression) : IAggregateClause
    {
        /// <summary>
        /// The filter expression (<c>expression</c>).
        /// </summary>
        public required ValkeyValue Expression { get; init; } = expression;

        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs()
            => [ValkeyLiterals.FILTER, Expression];
    }

    /// <summary>
    /// A transformation expression for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateApply : IAggregateClause
    {
        /// <summary>
        /// The transformation expression (<c>expression</c>).
        /// </summary>
        public required ValkeyValue Expression { get; init; }

        /// <summary>
        /// The output field name (<c>AS field</c>).
        /// </summary>
        public required ValkeyValue Name { get; init; }

        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs()
            => [ValkeyLiterals.APPLY, Expression, ValkeyLiterals.AS, Name];
    }

    /// <summary>
    /// A single entry in the <c>LOAD</c> clause of FT.AGGREGATE (or FT.HYBRID), optionally renaming
    /// the loaded field via <c>AS</c>. Modelled on <see cref="SearchReturnField"/> (the equivalent
    /// concept for FT.SEARCH's <c>RETURN</c> option).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <remarks>
    /// <c>AS alias</c> in the <c>LOAD</c> clause is a compatibility fix introduced in valkey-search 1.3.0,
    /// gated by the <c>ft_aggregate_load_as</c> compatibility flag. Below
    /// <c>search.emulate-release 1.3.0</c>, the legacy branch does not recognize <c>AS</c> as a rename
    /// keyword at all: it is consumed as just another LOAD field token (i.e. treated as the
    /// identifier of a field literally named <c>AS</c>) rather than a rename directive. Since no
    /// schema ever has a field actually named <c>AS</c>, this mechanism is what causes the server
    /// to reject the whole command outright ("field AS does not exist") rather than silently
    /// ignoring the alias. Requires <c>search.emulate-release</c> &gt;= 1.3.0 to take effect.
    /// </remarks>
    /// <remarks>
    /// Creates a new <see cref="LoadField"/> with the specified field identifier and optional alias.
    /// </remarks>
    /// <param name="fieldIdentifier">The identifier for the field to load.</param>
    /// <param name="alias">An optional alias to emit the field's column under.</param>
    [method: SetsRequiredMembers]
    /// <summary>
    /// A single entry in the <c>LOAD</c> clause of FT.AGGREGATE (or FT.HYBRID), optionally renaming
    /// the loaded field via <c>AS</c>. Modelled on <see cref="SearchReturnField"/> (the equivalent
    /// concept for FT.SEARCH's <c>RETURN</c> option).
    /// </summary>
    /// <param name="fieldIdentifier">The identifier for the field to load.</param>
    /// <param name="alias">The alias to emit the field's column under. Requires <c>search.emulate-release</c> &gt;= 1.3.0 to take effect.</param>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <remarks>
    /// <c>AS alias</c> in the <c>LOAD</c> clause is a compatibility fix introduced in valkey-search 1.3.0,
    /// gated by the <c>ft_aggregate_load_as</c> compatibility flag. Below
    /// <c>search.emulate-release 1.3.0</c>, the legacy branch does not recognize <c>AS</c> as a rename
    /// keyword at all: it is consumed as just another LOAD field token (i.e. treated as the
    /// identifier of a field literally named <c>AS</c>) rather than a rename directive. Since no
    /// schema ever has a field actually named <c>AS</c>, this mechanism is what causes the server
    /// to reject the whole command outright ("field AS does not exist") rather than silently
    /// ignoring the alias. Requires <c>search.emulate-release</c> &gt;= 1.3.0 to take effect.
    /// </remarks>
    public sealed class LoadField(ValkeyValue fieldIdentifier, ValkeyValue alias = default)
    {
        /// <summary>
        /// The identifier for the field to load.
        /// </summary>
        public required ValkeyValue FieldIdentifier { get; init; } = fieldIdentifier;

        /// <summary>
        /// The alias to emit the field's column under. Requires <c>search.emulate-release</c> &gt;= 1.3.0 to take effect.
        /// </summary>
        public ValkeyValue Alias { get; init; } = alias;

        /// <summary>
        /// Converts a <see cref="string"/> to a <see cref="LoadField"/>.
        /// </summary>
        /// <param name="fieldIdentifier">The field identifier.</param>
        public static implicit operator LoadField(string fieldIdentifier)
            => new(fieldIdentifier);

        /// <summary>
        /// Converts a <see cref="ValkeyValue"/> to a <see cref="LoadField"/>.
        /// </summary>
        /// <param name="fieldIdentifier">The field identifier.</param>
        public static implicit operator LoadField(ValkeyValue fieldIdentifier)
            => new(fieldIdentifier);

        internal GlideString[] ToArgs()
            => Alias.IsNull ? [FieldIdentifier] : [FieldIdentifier, ValkeyLiterals.AS, Alias];
    }

    /// <summary>
    /// Options for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateOptions
    {
        #region Constants

        /// <summary>
        /// Indicates that no fields should be loaded (<c>LOAD 0</c>).
        /// </summary>
        public static readonly IEnumerable<ValkeyValue> LoadNone = [];

        /// <summary>
        /// Indicates that all fields should be loaded (<c>LOAD *</c>).
        /// </summary>
        public static readonly IEnumerable<ValkeyValue>? LoadAll = null;

        #endregion
        #region Public Properties

        /// <summary>
        /// Requires proximity matching of text terms to be in order (<c>INORDER</c>).
        /// </summary>
        public bool InOrder { get; init; }

        /// <summary>
        /// Fields to load from the document hash.
        /// </summary>
        public IEnumerable<ValkeyValue>? LoadFields { get; init; } = LoadNone;

        /// <summary>
        /// Fields to load from the document hash, optionally renamed via <see cref="LoadField.Alias"/>
        /// (valkey-search 1.3.0). Takes priority over <see cref="LoadFields"/> when set.
        /// </summary>
        public IEnumerable<LoadField>? LoadFieldEntries { get; init; }

        /// <summary>
        /// Key/value pairs referenced from within the query expression (<c>PARAMS</c>).
        /// </summary>
        public IDictionary<ValkeyValue, ValkeyValue> Params { get; init; }
            = new Dictionary<ValkeyValue, ValkeyValue>();

        /// <summary>
        /// Sets the slop value for proximity matching of text terms (<c>SLOP</c>).
        /// </summary>
        public long? Slop { get; init; }

        /// <summary>
        /// Timeout for the aggregate operation,
        /// or <see langword="null"/> to use the server default.
        /// </summary>
        public TimeSpan? Timeout { get; init; }

        /// <summary>
        /// Disables stemming on text terms in the query (<c>VERBATIM</c>).
        /// </summary>
        public bool Verbatim { get; init; }

        /// <summary>
        /// The aggregate clauses to apply.
        /// </summary>
        public IEnumerable<IAggregateClause> Clauses { get; init; } = [];

        /// <summary>
        /// The query dialect version to use, or <see langword="null"/> for server default.
        /// The only supported dialect is <c>2</c>.
        /// </summary>
        public int? Dialect { get; init; }

        /// <summary>
        /// Whether to expose the relevance score as a pipeline field named <c>__score</c>
        /// (<c>ADDSCORES</c>) (valkey-search 1.3.0). <c>__score</c> can then be referenced like any
        /// other pipeline field in a <see cref="LoadField"/>, <see cref="AggregateApply"/> expression,
        /// or an <see cref="AggregateSortExpression"/>.
        /// </summary>
        public bool AddScores { get; init; }

        /// <summary>
        /// The scoring function used to compute <c>__score</c> and rank results, or
        /// <see langword="null"/> for server default (valkey-search 1.3.0). <c>"BM25STD"</c> is the
        /// only value currently registered and selectable; any other value is rejected by the server.
        /// Has no visible effect unless combined with <see cref="AddScores"/>.
        /// </summary>
        public ValkeyValue Scorer { get; init; }

        #endregion
    }

    #endregion
}
