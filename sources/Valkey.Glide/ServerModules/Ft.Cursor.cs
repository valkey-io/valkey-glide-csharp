// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

public static partial class Ft
{
    #region Public Methods

    /// <summary>
    /// Reads the next page of results from a cursor opened by <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, CursorOptions)"/>
    /// or <see cref="HybridAsync(BaseClient, ValkeyKey, HybridOptions, CursorOptions)"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR READ</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="cursor">The cursor to read from. Must not be finished.</param>
    /// <returns>
    /// The next page of rows and the cursor to pass to the next call (see <see cref="Cursor.IsFinished"/>).
    /// </returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index", [new Ft.CreateTextField("name")], new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench")]);
    ///
    /// var firstPage = await Ft.AggregateAsync(client, "index", "*", new Ft.CursorOptions { Count = 2 });
    /// var secondPage = await Ft.CursorReadAsync(client, firstPage.Cursor);
    ///
    /// Console.WriteLine(secondPage.Rows.Length);  // 1
    /// Console.WriteLine(secondPage.Cursor.IsFinished);  // True
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration. A read that reaches a different node fails with "Cursor not found".
    /// </remarks>
    public static Task<AggregateCursorResult> CursorReadAsync(BaseClient client, AggregateCursor cursor)
        => client.Command(Request.FtCursorRead(cursor, null));

    /// <summary>
    /// Reads the next page of results from a cursor opened by <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, CursorOptions)"/>
    /// or <see cref="HybridAsync(BaseClient, ValkeyKey, HybridOptions, CursorOptions)"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR READ</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="cursor">The cursor to read from. Must not be finished.</param>
    /// <param name="count">The maximum number of rows to return in this and later reads of this cursor.</param>
    /// <returns>
    /// The next page of rows and the cursor to pass to the next call (see <see cref="Cursor.IsFinished"/>).
    /// </returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index", [new Ft.CreateTextField("name")], new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench")]);
    ///
    /// var firstPage = await Ft.AggregateAsync(client, "index", "*", new Ft.CursorOptions { Count = 2 });
    /// var secondPage = await Ft.CursorReadAsync(client, firstPage.Cursor, 2);
    ///
    /// Console.WriteLine(secondPage.Rows.Length);  // 1
    /// Console.WriteLine(secondPage.Cursor.IsFinished);  // True
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration. A read that reaches a different node fails with "Cursor not found".
    /// </remarks>
    public static Task<AggregateCursorResult> CursorReadAsync(BaseClient client, AggregateCursor cursor, long count)
        => client.Command(Request.FtCursorRead(cursor, count));

    /// <summary>
    /// Deletes an open cursor.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR DEL</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="cursor">The open cursor to delete.</param>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index", [new Ft.CreateTextField("name")], new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench")]);
    ///
    /// var page = await Ft.AggregateAsync(client, "index", "*", new Ft.CursorOptions { Count = 2 });
    /// await Ft.CursorDeleteAsync(client, page.Cursor);
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration. See <see cref="CursorReadAsync(BaseClient, AggregateCursor)"/>.
    /// </remarks>
    public static Task CursorDeleteAsync(BaseClient client, Cursor cursor)
        => client.Command(Request.FtCursorDel(cursor));

    #endregion
    #region Nested Types

    /// <summary>
    /// Options for the cursor opened by a paged <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, CursorOptions)"/>
    /// or <see cref="HybridAsync(BaseClient, ValkeyKey, HybridOptions, CursorOptions)"/> call.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class CursorOptions
    {
        /// <inheritdoc cref="MaxIdle" path="/summary"/>
        private readonly ulong? _maxIdleMs;

        /// <summary>
        /// The number of rows to return per page, or <see langword="null"/> for the server default.
        /// </summary>
        public long? Count { get; init; }

        /// <summary>
        /// How long the cursor may sit idle between reads before the server discards it,
        /// or <see langword="null"/> for the server default (<c>MAXIDLE</c>).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is zero or negative.</exception>
        public TimeSpan? MaxIdle
        {
            get => _maxIdleMs is { } ms ? TimeSpan.FromMilliseconds(ms) : null;
            init => _maxIdleMs = value.HasValue ? TimeUtils.ToPositiveULongMs(value.Value, nameof(MaxIdle)) : null;
        }

        internal GlideString[] ToArgs()
        {
            List<GlideString> args = [ValkeyLiterals.WITHCURSOR];
            if (Count.HasValue)
            {
                args.Add(ValkeyLiterals.COUNT);
                args.Add(Count.Value.ToGlideString());
            }

            if (_maxIdleMs.HasValue)
            {
                args.Add(ValkeyLiterals.MAXIDLE);
                args.Add(_maxIdleMs.Value.ToGlideString());
            }

            return [.. args];
        }
    }

    /// <summary>
    /// A cursor opened by a paged search command, to be passed back to read the next page or to delete it.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR</seealso>
    public abstract class Cursor
    {
        /// <summary>
        /// The cursor ID the server returns once the cursor has no further pages.
        /// </summary>
        private const long FinishedId = 0;

        private protected Cursor(ValkeyKey index, long id)
        {
            Index = index;
            Id = id;
        }

        /// <summary>
        /// Whether the cursor is exhausted and has no further pages.
        /// A finished cursor cannot be read or deleted.
        /// </summary>
        public bool IsFinished => Id == FinishedId;

        /// <summary>
        /// The index the cursor was opened on.
        /// </summary>
        internal ValkeyKey Index { get; }

        /// <summary>
        /// The server's cursor ID.
        /// </summary>
        internal long Id { get; }
    }

    /// <summary>
    /// A cursor opened by <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, CursorOptions)"/>
    /// or <see cref="HybridAsync(BaseClient, ValkeyKey, HybridOptions, CursorOptions)"/>.
    /// </summary>
    public sealed class AggregateCursor : Cursor
    {
        internal AggregateCursor(ValkeyKey index, long id) : base(index, id) { }
    }

    /// <summary>
    /// A page of results from an <see cref="AggregateCursor"/>.
    /// </summary>
    public sealed class AggregateCursorResult
    {
        /// <summary>
        /// The rows of this page.
        /// </summary>
        public required AggregateRow[] Rows { get; init; }

        /// <summary>
        /// The cursor to pass to <see cref="CursorReadAsync(BaseClient, AggregateCursor)"/> for the next page.
        /// </summary>
        public required AggregateCursor Cursor { get; init; }
    }

    #endregion
}
