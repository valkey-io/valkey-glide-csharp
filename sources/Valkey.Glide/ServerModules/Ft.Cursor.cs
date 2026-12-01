// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

public static partial class Ft
{
    #region Public Methods

    /// <summary>
    /// Reads the next page of results from a cursor opened by <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, CursorOptions)"/>
    /// or <see cref="HybridAsync(BaseClient, ValkeyKey, HybridSearchArm, HybridVsimArm, CursorOptions)"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR READ</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index the cursor was opened against.</param>
    /// <param name="cursorId">The id of the cursor to read from. Must not be <c>0</c>, which marks an exhausted cursor.</param>
    /// <returns>
    /// The next page of rows and the cursor id to pass to the next call (<c>0</c> once the cursor is exhausted).
    /// </returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index", [new Ft.CreateTextField("name")], new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench")]);
    ///
    /// var firstPage = await Ft.AggregateAsync(client, "index", "*", new Ft.CursorOptions { Count = 2 });
    /// var secondPage = await Ft.CursorReadAsync(client, "index", firstPage.CursorId);
    ///
    /// Console.WriteLine(secondPage.Rows.Length);  // 1
    /// Console.WriteLine(secondPage.CursorId);  // 0
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration. A read that reaches a different node fails with "Cursor not found".
    /// </remarks>
    public static Task<CursorResult> CursorReadAsync(BaseClient client, ValkeyKey index, long cursorId)
        => client.Command(Request.FtCursorRead(index, cursorId, null));

    /// <summary>
    /// Reads the next page of results from a cursor opened by <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, CursorOptions)"/>
    /// or <see cref="HybridAsync(BaseClient, ValkeyKey, HybridSearchArm, HybridVsimArm, CursorOptions)"/>.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR READ</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index the cursor was opened against.</param>
    /// <param name="cursorId">The id of the cursor to read from. Must not be <c>0</c>, which marks an exhausted cursor.</param>
    /// <param name="count">The number of rows to return in this page, instead of the cursor's own count.</param>
    /// <returns>
    /// The next page of rows and the cursor id to pass to the next call (<c>0</c> once the cursor is exhausted).
    /// </returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index", [new Ft.CreateTextField("name")], new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench")]);
    ///
    /// var firstPage = await Ft.AggregateAsync(client, "index", "*", new Ft.CursorOptions { Count = 2 });
    /// var secondPage = await Ft.CursorReadAsync(client, "index", firstPage.CursorId, 2);
    ///
    /// Console.WriteLine(secondPage.Rows.Length);  // 1
    /// Console.WriteLine(secondPage.CursorId);  // 0
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration. A read that reaches a different node fails with "Cursor not found".
    /// </remarks>
    public static Task<CursorResult> CursorReadAsync(BaseClient client, ValkeyKey index, long cursorId, long count)
        => client.Command(Request.FtCursorRead(index, cursorId, count));

    /// <summary>
    /// Deletes an open cursor.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.cursor/">Valkey commands – FT.CURSOR DEL</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the index the cursor was opened against.</param>
    /// <param name="cursorId">The id of the cursor to delete.</param>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "index", [new Ft.CreateTextField("name")], new Ft.CreateOptions { Prefixes = ["item:"] });
    /// await client.HashSetAsync("item:1", [new("name", "Widget")]);
    /// await client.HashSetAsync("item:2", [new("name", "Gadget")]);
    /// await client.HashSetAsync("item:3", [new("name", "Wrench")]);
    ///
    /// var page = await Ft.AggregateAsync(client, "index", "*", new Ft.CursorOptions { Count = 2 });
    /// await Ft.CursorDelAsync(client, "index", page.CursorId);
    /// </code>
    /// </example>
    /// <remarks>
    /// In cluster mode, the command is routed to the primary of the index's slot regardless of the client's
    /// read-from configuration. See <see cref="CursorReadAsync(BaseClient, ValkeyKey, long)"/>.
    /// </remarks>
    public static Task CursorDelAsync(BaseClient client, ValkeyKey index, long cursorId)
        => client.Command(Request.FtCursorDel(index, cursorId));

    #endregion
    #region Nested Types

    /// <summary>
    /// Options for the cursor opened by a paged <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, CursorOptions)"/>
    /// or <see cref="HybridAsync(BaseClient, ValkeyKey, HybridSearchArm, HybridVsimArm, CursorOptions)"/> call.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class CursorOptions
    {
        private readonly ulong? _maxIdleMs;

        /// <summary>
        /// The number of rows to return per page, or <see langword="null"/> for the server default.
        /// </summary>
        public long? Count { get; init; }

        /// <summary>
        /// How long the cursor may sit idle between reads before the server discards it,
        /// or <see langword="null"/> for the server default (<c>MAXIDLE</c>).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the value is not positive.</exception>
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
    /// A page of results from a cursor.
    /// </summary>
    public sealed class CursorResult
    {
        /// <summary>
        /// The rows of this page, in the same shape as the rows returned without a cursor.
        /// </summary>
        public required IDictionary<ValkeyValue, ValkeyValue>[] Rows { get; init; }

        /// <summary>
        /// The id to pass to <see cref="CursorReadAsync(BaseClient, ValkeyKey, long)"/> for the next page, or <c>0</c> once the cursor is exhausted.
        /// </summary>
        public required long CursorId { get; init; }
    }

    #endregion
}
