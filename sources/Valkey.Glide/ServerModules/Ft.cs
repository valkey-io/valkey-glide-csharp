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
    #region Nested Enums

    /// <summary>
    /// The distance metric used to measure similarity in a vector search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public enum DistanceMetric
    {
        /// <summary>
        /// Cosine distance.
        /// </summary>
        Cosine,

        /// <summary>
        /// Euclidean (L2) distance.
        /// </summary>
        Euclidean,

        /// <summary>
        /// Inner product distance.
        /// </summary>
        InnerProduct,
    }

    /// <summary>
    /// The data type used to store documents in a search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public enum DataType
    {
        /// <summary>
        /// Data stored in hashes. Field identifiers are hash field names.
        /// </summary>
        Hash,

        /// <summary>
        /// Data stored as JSON. Field identifiers are JSON paths.
        /// </summary>
        Json,
    }

    /// <summary>
    /// The element type and encoding of a vector search index field.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public enum VectorType
    {
        /// <summary>
        /// 4 bytes per element, IEEE 754 single precision (<c>FLOAT32</c>).
        /// </summary>
        Float32,

        /// <summary>
        /// 2 bytes per element, IEEE 754 half precision (<c>FLOAT16</c>).
        /// </summary>
        Float16,

        /// <summary>
        /// 2 bytes per element, brain floating point (<c>BFLOAT16</c>).
        /// </summary>
        BFloat16,
    }

    /// <summary>
    /// The language that controls lexical parsing and stemming of text fields.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public enum Language
    {
        /// <summary>Arabic (<c>ARABIC</c>).</summary>
        Arabic,

        /// <summary>Dutch (<c>DUTCH</c>).</summary>
        Dutch,

        /// <summary>English (<c>ENGLISH</c>).</summary>
        English,

        /// <summary>French (<c>FRENCH</c>).</summary>
        French,

        /// <summary>German (<c>GERMAN</c>).</summary>
        German,

        /// <summary>Indonesian (<c>INDONESIAN</c>).</summary>
        Indonesian,

        /// <summary>Italian (<c>ITALIAN</c>).</summary>
        Italian,

        /// <summary>Portuguese (<c>PORTUGUESE</c>).</summary>
        Portuguese,

        /// <summary>Russian (<c>RUSSIAN</c>).</summary>
        Russian,

        /// <summary>Spanish (<c>SPANISH</c>).</summary>
        Spanish,

        /// <summary>Swedish (<c>SWEDISH</c>).</summary>
        Swedish,

        /// <summary>Turkish (<c>TURKISH</c>).</summary>
        Turkish,
    }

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
    #region Internal Methods

    /// <summary>
    /// Converts the given <see cref="DistanceMetric"/> to the corresponding command arguments.
    /// </summary>
    /// <param name="metric">The distance metric to convert.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="metric"/> is not a supported <see cref="DistanceMetric"/> value.</exception>
    internal static GlideString[] ToArgs(this DistanceMetric metric) => metric switch
    {
        DistanceMetric.Cosine => [ValkeyLiterals.COSINE],
        DistanceMetric.Euclidean => [ValkeyLiterals.L2],
        DistanceMetric.InnerProduct => [ValkeyLiterals.IP],
        _ => throw new ArgumentOutOfRangeException(nameof(metric)),
    };

    /// <summary>
    /// Converts the given <see cref="DataType"/> to the corresponding command arguments.
    /// </summary>
    /// <param name="dataType">The data type to convert.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="dataType"/> is not a supported <see cref="DataType"/> value.</exception>
    internal static GlideString[] ToArgs(this DataType dataType) => dataType switch
    {
        DataType.Hash => [ValkeyLiterals.HASH],
        DataType.Json => [ValkeyLiterals.JSON],
        _ => throw new ArgumentOutOfRangeException(nameof(dataType)),
    };

    /// <summary>
    /// Converts the given <see cref="VectorType"/> to the corresponding command arguments.
    /// </summary>
    /// <param name="vectorType">The vector type to convert.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="vectorType"/> is not a supported <see cref="VectorType"/> value.</exception>
    internal static GlideString[] ToArgs(this VectorType vectorType) => vectorType switch
    {
        VectorType.Float32 => [ValkeyLiterals.FLOAT32],
        VectorType.Float16 => [ValkeyLiterals.FLOAT16],
        VectorType.BFloat16 => [ValkeyLiterals.BFLOAT16],
        _ => throw new ArgumentOutOfRangeException(nameof(vectorType)),
    };

    /// <summary>
    /// Converts the given <see cref="Language"/> to the corresponding command arguments.
    /// </summary>
    /// <param name="language">The language to convert.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="language"/> is not a supported <see cref="Language"/> value.</exception>
    internal static GlideString[] ToArgs(this Language language) => language switch
    {
        Language.Arabic => [ValkeyLiterals.ARABIC],
        Language.Dutch => [ValkeyLiterals.DUTCH],
        Language.English => [ValkeyLiterals.ENGLISH],
        Language.French => [ValkeyLiterals.FRENCH],
        Language.German => [ValkeyLiterals.GERMAN],
        Language.Indonesian => [ValkeyLiterals.INDONESIAN],
        Language.Italian => [ValkeyLiterals.ITALIAN],
        Language.Portuguese => [ValkeyLiterals.PORTUGUESE],
        Language.Russian => [ValkeyLiterals.RUSSIAN],
        Language.Spanish => [ValkeyLiterals.SPANISH],
        Language.Swedish => [ValkeyLiterals.SWEDISH],
        Language.Turkish => [ValkeyLiterals.TURKISH],
        _ => throw new ArgumentOutOfRangeException(nameof(language)),
    };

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
