// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

/// <summary>
/// Valkey search commands for clients.
/// </summary>
/// <seealso href="https://valkey.io/docs/topics/search/">Valkey Search – Overview</seealso>
public static partial class Ft
{
    #region Constants

    /// <summary>
    /// Indicates that no fields should be loaded (no <c>LOAD</c> clause).
    /// </summary>
    public static readonly IEnumerable<LoadField> LoadNone = [];

    /// <summary>
    /// Indicates that all fields should be loaded (<c>LOAD *</c>).
    /// </summary>
    public static readonly IEnumerable<LoadField>? LoadAll = null;

    #endregion
    #region Public Methods

    /// <summary>
    /// Drops a search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.dropindex/">Valkey commands – FT.DROPINDEX</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The index to drop.</param>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "my-index", new Ft.CreateTextField("title"));
    /// await Ft.DropIndexAsync(client, "my-index");
    /// </code>
    /// </example>
    public static Task DropIndexAsync(BaseClient client, ValkeyKey index)
        => client.Command(Request.FtDropIndex(index));

    /// <summary>
    /// Returns all index names.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft._list/">Valkey commands – FT._LIST</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <returns>The set of index names.</returns>
    /// <example>
    /// <code>
    /// await Ft.CreateAsync(client, "my-index", new Ft.CreateTextField("title"));
    /// var indexes = await Ft.ListAsync(client);  // {"my-index"}
    /// </code>
    /// </example>
    public static Task<ISet<ValkeyValue>> ListAsync(BaseClient client)
        => client.Command(Request.FtList());

    #endregion
    #region Nested Types

    // TODO #704: Remove the AggregateAsync remark.
    /// <summary>
    /// A row returned from an aggregate or hybrid operation.
    /// </summary>
    /// <remarks>
    /// <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue)"/> and <see cref="AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, AggregateOptions)"/>
    /// still return <c>IDictionary&lt;ValkeyValue, ValkeyValue&gt;[]</c>. They will be updated in the future to return <see cref="AggregateRow"/> instead
    /// (see <see href="https://github.com/valkey-io/valkey-glide-csharp/issues/704">#704</see>).
    /// </remarks>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    public sealed class AggregateRow : ReadOnlyDictionary<ValkeyValue, ValkeyResult>
    {
        /// <summary>
        /// Creates a row with the given fields.
        /// </summary>
        /// <param name="fields">The row's fields and their values.</param>
        internal AggregateRow(IDictionary<ValkeyValue, ValkeyResult> fields) : base(fields) { }
    }

    /// <summary>
    /// A field to load into the results of an aggregate or hybrid operation.
    /// </summary>
    /// <param name="field">The field to load.</param>
    /// <param name="alias">An optional alias for the field.</param>
    /// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
    /// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
    [method: SetsRequiredMembers]
    public sealed class LoadField(ValkeyValue field, ValkeyValue alias = default)
    {
        #region Public Properties

        /// <summary>
        /// The field to load: an attribute name (e.g. <c>@price</c>) or, for a JSON index, a JSON path
        /// (e.g. <c>$.price</c>) (<c>field</c>).
        /// </summary>
        public required ValkeyValue Field { get; init; } = field;

        /// <summary>
        /// An optional alias used as the field name in results (<c>AS alias</c>).
        /// </summary>
        public ValkeyValue Alias { get; init; } = alias;

        #endregion
        #region Operators

        /// <summary>
        /// Converts a <see cref="string"/> to a <see cref="LoadField"/>.
        /// </summary>
        /// <param name="field">The field to load.</param>
        public static implicit operator LoadField(string field)
            => new(field);

        /// <summary>
        /// Converts a <see cref="ValkeyValue"/> to a <see cref="LoadField"/>.
        /// </summary>
        /// <param name="field">The field to load.</param>
        public static implicit operator LoadField(ValkeyValue field)
            => new(field);

        #endregion
        #region Internal Methods

        /// <summary>
        /// Converts the fields to load to the arguments of the <c>LOAD</c> clause.
        /// </summary>
        /// <param name="fields">The fields to load, <see cref="LoadAll"/> or <see cref="LoadNone"/>.</param>
        internal static GlideString[] ToArgs(IEnumerable<LoadField>? fields)
        {
            if (fields is null)
            {
                return [ValkeyLiterals.LOAD, ValkeyLiterals.STAR];
            }

            GlideString[] fieldArgs = [.. fields.SelectMany(f => f.ToArgs())];
            return fieldArgs.Length == 0 ? [] : [ValkeyLiterals.LOAD, fieldArgs.Length.ToGlideString(), .. fieldArgs];
        }

        internal GlideString[] ToArgs()
            => Alias.IsNull ? [Field] : [Field, ValkeyLiterals.AS, Alias];

        #endregion
    }

    #endregion
}
