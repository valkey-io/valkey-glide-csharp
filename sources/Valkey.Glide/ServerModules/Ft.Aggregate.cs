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

    // TODO #725: Replace with an abstract AggregateClause base class.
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
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to aggregate.</param>
    /// <param name="query">The search query expression.</param>
    /// <param name="cursorOptions">The paging options of the cursor to open.</param>
    /// <returns>
    /// The first page of rows and the cursor to pass to <see cref="CursorReadAsync(BaseClient, AggregateCursor)"/> for the next page
    /// (see <see cref="Cursor.IsFinished"/>).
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
    /// Console.WriteLine(page.Cursor.IsFinished);  // False
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration.
    /// </remarks>
    public static Task<AggregateCursorResult> AggregateAsync(BaseClient client, ValkeyKey index, ValkeyValue query, CursorOptions cursorOptions)
        => client.Command(Request.FtAggregateWithCursor(index, query, null, cursorOptions));

    /// <summary>
    /// Runs an aggregate command against an index with additional options and returns the results one page at a time.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index to aggregate.</param>
    /// <param name="query">The search query expression.</param>
    /// <param name="options">Additional options for the aggregation command.</param>
    /// <param name="cursorOptions">The paging options of the cursor to open.</param>
    /// <returns>
    /// The first page of rows and the cursor to pass to <see cref="CursorReadAsync(BaseClient, AggregateCursor)"/> for the next page
    /// (see <see cref="Cursor.IsFinished"/>).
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
    /// read-from configuration.
    /// </remarks>
    public static Task<AggregateCursorResult> AggregateAsync(BaseClient client, ValkeyKey index, ValkeyValue query, AggregateOptions options, CursorOptions cursorOptions)
        => client.Command(Request.FtAggregateWithCursor(index, query, options, cursorOptions));

    #endregion
    #region Internal Methods

    /// <summary>
    /// Converts the given <see cref="ReducerFunction"/> to the corresponding command arguments.
    /// </summary>
    /// <param name="function">The reducer function to convert.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="function"/> is not a supported <see cref="ReducerFunction"/> value.</exception>
    internal static GlideString[] ToArgs(this ReducerFunction function) => function switch
    {
        ReducerFunction.Count => [ValkeyLiterals.COUNT],
        ReducerFunction.CountDistinct => [ValkeyLiterals.COUNT_DISTINCT],
        ReducerFunction.Sum => [ValkeyLiterals.SUM],
        ReducerFunction.Min => [ValkeyLiterals.MIN],
        ReducerFunction.Max => [ValkeyLiterals.MAX],
        ReducerFunction.Avg => [ValkeyLiterals.AVG],
        ReducerFunction.Stddev => [ValkeyLiterals.STDDEV],
        ReducerFunction.ToList => [ValkeyLiterals.TOLIST],
        ReducerFunction.FirstValue => [ValkeyLiterals.FIRST_VALUE],
        ReducerFunction.RandomSample => [ValkeyLiterals.RANDOM_SAMPLE],
        _ => throw new ArgumentOutOfRangeException(nameof(function)),
    };

    #endregion
    #region Nested Types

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
        /// By default, no results are skipped.
        /// </summary>
        public long Offset { get; init; } = 0;

        // TODO #725: Remove this forwarder once clauses derive from an abstract AggregateClause.
        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs() => ToArgs();

        /// <summary>
        /// Converts this clause to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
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

        // TODO #725: Remove this forwarder once clauses derive from an abstract AggregateClause.
        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs() => ToArgs();

        /// <summary>
        /// Converts this clause to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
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
    /// A reducer function for an aggregation group.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateReducer
    {
        #region Public Properties

        // TODO #685: Remove ReducerFunction and the public Function, Expressions and Name.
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

        #endregion
        #region Public Methods

        /// <summary>
        /// Creates a reducer that counts the records in each group (<c>COUNT</c>).
        /// </summary>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Count()
            => new() { Function = ReducerFunction.Count };

        /// <summary>
        /// Creates a reducer that counts the distinct values of an expression (<c>COUNT_DISTINCT</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer CountDistinct(ValkeyValue expression)
            => new() { Function = ReducerFunction.CountDistinct, Expressions = [expression] };

        /// <summary>
        /// Creates a reducer that sums the values of an expression (<c>SUM</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Sum(ValkeyValue expression)
            => new() { Function = ReducerFunction.Sum, Expressions = [expression] };

        /// <summary>
        /// Creates a reducer that returns the minimum value of an expression (<c>MIN</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Min(ValkeyValue expression)
            => new() { Function = ReducerFunction.Min, Expressions = [expression] };

        /// <summary>
        /// Creates a reducer that returns the maximum value of an expression (<c>MAX</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Max(ValkeyValue expression)
            => new() { Function = ReducerFunction.Max, Expressions = [expression] };

        /// <summary>
        /// Creates a reducer that returns the average value of an expression (<c>AVG</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Avg(ValkeyValue expression)
            => new() { Function = ReducerFunction.Avg, Expressions = [expression] };

        /// <summary>
        /// Creates a reducer that returns the standard deviation of the values of an expression (<c>STDDEV</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer Stddev(ValkeyValue expression)
            => new() { Function = ReducerFunction.Stddev, Expressions = [expression] };

        // TODO #704: Remove the AggregateAsync JSON array note.
        /// <summary>
        /// Creates a reducer that returns all values of an expression as a list (<c>TOLIST</c>).
        /// </summary>
        /// <param name="expression">The expression to reduce.</param>
        /// <returns>The reducer.</returns>
        /// <remarks>
        /// <para>
        /// <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, AggregateOptions)"/> without a cursor returns
        /// rows of <see cref="ValkeyValue"/>, which cannot hold an array, so it returns the values as a JSON array string
        /// that must be deserialized to read them (e.g. for <c>ToList("@color").As("colors")</c>,
        /// <c>JsonSerializer.Deserialize&lt;string[]&gt;(row["colors"].ToString())</c>).
        /// </para>
        /// <para>
        /// As a result, it does not support values that are not valid UTF-8 (such as binary data): the reply cannot be
        /// written as JSON and throws <see cref="Errors.RequestException"/>. To read binary values, use
        /// <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, AggregateOptions, CursorOptions)"/>,
        /// which returns the values as an array instead (e.g. <c>(byte[][])row["colors"]!</c>).
        /// </para>
        /// </remarks>
        public static AggregateReducer ToList(ValkeyValue expression)
            => new() { Function = ReducerFunction.ToList, Expressions = [expression] };

        /// <summary>
        /// Creates a reducer that returns the value of an expression from the first record encountered in each group (<c>FIRST_VALUE</c>).
        /// </summary>
        /// <param name="expression">The expression whose value is returned.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer FirstValue(ValkeyValue expression)
            => new() { Function = ReducerFunction.FirstValue, Expressions = [expression] };

        /// <summary>
        /// Creates a reducer that returns the value of an expression from the record that sorts first by another
        /// expression (<c>FIRST_VALUE ... BY</c>).
        /// </summary>
        /// <param name="expression">The expression whose value is returned.</param>
        /// <param name="by">The expression and direction that choose the record. Ties keep the first record encountered.</param>
        /// <returns>The reducer.</returns>
        public static AggregateReducer FirstValue(ValkeyValue expression, AggregateSortExpression by)
            => new() { Function = ReducerFunction.FirstValue, Expressions = [expression, ValkeyLiterals.BY, .. by.ToArgs().Select(arg => (ValkeyValue)arg)] };

        // TODO #704: Remove the AggregateAsync JSON array note.
        /// <summary>
        /// Creates a reducer that returns a uniform random sample of the values of an expression (<c>RANDOM_SAMPLE</c>).
        /// </summary>
        /// <param name="expression">The expression to sample.</param>
        /// <param name="size">The maximum number of values to sample.</param>
        /// <returns>The reducer.</returns>
        /// <remarks>
        /// <para>
        /// <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, AggregateOptions)"/> without a cursor returns
        /// rows of <see cref="ValkeyValue"/>, which cannot hold an array, so it returns the values as a JSON array string
        /// that must be deserialized to read them (e.g. for <c>RandomSample("@color", 3).As("colors")</c>,
        /// <c>JsonSerializer.Deserialize&lt;string[]&gt;(row["colors"].ToString())</c>).
        /// </para>
        /// <para>
        /// As a result, it does not support values that are not valid UTF-8 (such as binary data): the reply cannot be
        /// written as JSON and throws <see cref="Errors.RequestException"/>. To read binary values, use
        /// <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, AggregateOptions, CursorOptions)"/>,
        /// which returns the values as an array instead (e.g. <c>(byte[][])row["colors"]!</c>).
        /// </para>
        /// </remarks>
        public static AggregateReducer RandomSample(ValkeyValue expression, long size)
            => new() { Function = ReducerFunction.RandomSample, Expressions = [expression, size] };

        /// <summary>
        /// Returns a copy of this reducer that stores its result in a property with the given name (<c>AS</c>).
        /// </summary>
        /// <param name="name">The name of the output property.</param>
        /// <returns>The reducer with the name set.</returns>
        public AggregateReducer As(ValkeyValue name)
            => new() { Function = Function, Expressions = Expressions, Name = name };

        #endregion
        #region Internal Methods

        /// <summary>
        /// Converts to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
        {
            List<GlideString> args = [ValkeyLiterals.REDUCE, .. Function.ToArgs()];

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

        #endregion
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

        // TODO #725: Remove this forwarder once clauses derive from an abstract AggregateClause.
        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs() => ToArgs();

        /// <summary>
        /// Converts this clause to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
        {
            GlideString[] expressionArgs = [.. Expressions.SelectMany(expression => expression.ToArgs())];
            List<GlideString> args = [ValkeyLiterals.SORTBY, expressionArgs.Length.ToGlideString(), .. expressionArgs];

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
        /// By default, sorts in the server's default order.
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

        internal GlideString[] ToArgs()
            => [Expression, .. Order.ToArgs()];
    }

    /// <summary>
    /// A filter expression for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <param name="expression">The filter expression.</param>
    [method: SetsRequiredMembers]
    public sealed class AggregateFilter(ValkeyValue expression) : IAggregateClause
    {
        /// <summary>
        /// The filter expression (<c>expression</c>).
        /// </summary>
        public required ValkeyValue Expression { get; init; } = expression;

        // TODO #725: Remove this forwarder once clauses derive from an abstract AggregateClause.
        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs() => ToArgs();

        /// <summary>
        /// Converts this clause to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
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

        // TODO #725: Remove this forwarder once clauses derive from an abstract AggregateClause.
        /// <inheritdoc cref="IAggregateClause.ToArgs"/>
        GlideString[] IAggregateClause.ToArgs() => ToArgs();

        /// <summary>
        /// Converts this clause to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
            => [ValkeyLiterals.APPLY, Expression, ValkeyLiterals.AS, Name];
    }

    /// <summary>
    /// Options for an aggregate command.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    public sealed class AggregateOptions
    {
        #region Constants

        // TODO #689: Remove LoadNone and LoadAll in the next major release, in favor of Ft.LoadNone and Ft.LoadAll.

        /// <summary>
        /// Indicates that no fields should be loaded (<c>LOAD 0</c>).
        /// </summary>
        public static readonly IEnumerable<ValkeyValue> LoadNone = [];

        /// <summary>
        /// Indicates that all fields should be loaded (<c>LOAD *</c>).
        /// </summary>
        public static readonly IEnumerable<ValkeyValue>? LoadAll = null;

        #endregion
        #region Private Fields

        /// <inheritdoc cref="Timeout" path="/summary"/>
        private readonly ulong? _timeoutMs;

        #endregion
        #region Public Properties

        /// <summary>
        /// Whether to expose the relevance score as a pipeline field named <c>__score</c> (<c>ADDSCORES</c>).
        /// </summary>
        public bool AddScores { get; init; }

        /// <summary>
        /// Requires proximity matching of text terms to be in order (<c>INORDER</c>).
        /// </summary>
        public bool InOrder { get; init; }

        // TODO #689: Change LoadFields to IEnumerable<LoadField>? defaulting to Ft.LoadNone.

        /// <summary>
        /// Fields to load from the document hash.
        /// Use <see cref="LoadAll"/> to load all fields or <see cref="LoadNone"/> to load none.
        /// Defaults to <see cref="LoadNone"/>.
        /// Cannot be combined with <see cref="LoadFieldEntries"/>: setting both throws <see cref="ArgumentException"/>.
        /// </summary>
        public IEnumerable<ValkeyValue>? LoadFields { get; init; } = LoadNone;

        // TODO #689: Remove LoadFieldEntries.

        /// <summary>
        /// Fields to load from the document hash.
        /// Use <see cref="Ft.LoadAll"/> to load all fields or <see cref="Ft.LoadNone"/> to load none.
        /// Defaults to <see cref="Ft.LoadNone"/>.
        /// Cannot be combined with <see cref="LoadFields"/>: setting both throws <see cref="ArgumentException"/>.
        /// </summary>
        public IEnumerable<LoadField>? LoadFieldEntries { get; init; } = Ft.LoadNone;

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
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is negative.</exception>
        public TimeSpan? Timeout
        {
            get => _timeoutMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
            init => _timeoutMs = value.HasValue ? TimeUtils.ToULongMs(value.Value, nameof(Timeout)) : null;
        }

        /// <summary>
        /// Disables stemming on text terms in the query (<c>VERBATIM</c>).
        /// </summary>
        public bool Verbatim { get; init; }

        // TODO #725: Change to IEnumerable<AggregateClause>.
        /// <summary>
        /// The aggregate clauses to apply.
        /// </summary>
        public IEnumerable<IAggregateClause> Clauses { get; init; } = [];

        #endregion
        #region Internal Methods

        // TODO #689: Remove the ArgumentException in the next major release, along with LoadFieldEntries.
        /// <summary>
        /// Converts these options to command arguments.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown if both <see cref="LoadFields"/> and <see cref="LoadFieldEntries"/> are set.</exception>
        internal GlideString[] ToArgs()
        {
            List<GlideString> args = [];

            if (AddScores)
            {
                args.Add(ValkeyLiterals.ADDSCORES);
            }

            if (InOrder)
            {
                args.Add(ValkeyLiterals.INORDER);
            }

            // TODO #689: Encode only LoadFields in the next major release, once LoadFieldEntries is removed.
            // Materialize so that each collection is only enumerated once.
            var loadFieldEntries = LoadFieldEntries?.ToArray();
            var loadFields = LoadFields?.ToArray();
            var entriesSet = loadFieldEntries is not { Length: 0 };
            var plainFieldsSet = loadFields is not { Length: 0 };

            if (entriesSet && plainFieldsSet)
            {
                throw new ArgumentException(
                    $"{nameof(LoadFields)} and {nameof(LoadFieldEntries)} cannot both be set.",
                    nameof(LoadFieldEntries));
            }

            args.AddRange(plainFieldsSet
                ? LoadField.ToArgs(loadFields?.Select(f => new LoadField(f)))
                : LoadField.ToArgs(loadFieldEntries));

            args.AddRange(Request.ToParams(Params));

            if (Slop.HasValue)
            {
                args.Add(ValkeyLiterals.SLOP);
                args.Add(Slop.Value.ToGlideString());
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

            args.AddRange(Clauses.SelectMany(clause => clause.ToArgs()));

            return [.. args];
        }

        #endregion
    }

    #endregion
}
