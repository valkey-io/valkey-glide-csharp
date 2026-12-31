// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Diagnostics.CodeAnalysis;

using Valkey.Glide.Internals;

namespace Valkey.Glide.ServerModules;

public static partial class Ft
{
    #region Public Methods

    /// <summary>
    /// Creates a new search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the new index.</param>
    /// <param name="field">The field definition for the index schema.</param>
    /// <example>
    /// <code>
    /// var field = new Ft.CreateTextField("title");
    /// await Ft.CreateAsync(client, "index", field);
    /// </code>
    /// </example>
    public static Task CreateAsync(BaseClient client, ValkeyKey index, CreateField field)
        => client.Command(Request.FtCreate(index, [field]));

    /// <summary>
    /// Creates a new search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the new index.</param>
    /// <param name="field">The field definition for the index schema.</param>
    /// <param name="options">Options for index creation.</param>
    /// <example>
    /// <code>
    /// var field = new Ft.CreateTextField("title");
    /// var options = new Ft.CreateOptions { Prefixes = ["doc:"] };
    /// await Ft.CreateAsync(client, "index", field, options);
    /// </code>
    /// </example>
    public static Task CreateAsync(BaseClient client, ValkeyKey index, CreateField field, CreateOptions options)
        => client.Command(Request.FtCreate(index, [field], options));

    /// <summary>
    /// Creates a new search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the new index.</param>
    /// <param name="schema">The field definitions for the index schema.</param>
    /// <example>
    /// <code>
    /// var fields = new Ft.CreateField[]
    /// {
    ///     new Ft.CreateTextField("title"),
    ///     new Ft.CreateTagField("category"),
    ///     new Ft.CreateNumericField("price"),
    /// };
    /// await Ft.CreateAsync(client, "index", fields);
    /// </code>
    /// </example>
    public static Task CreateAsync(BaseClient client, ValkeyKey index, IEnumerable<CreateField> schema)
        => client.Command(Request.FtCreate(index, schema));

    /// <summary>
    /// Creates a new search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    /// <param name="client">The client to execute the command.</param>
    /// <param name="index">The name of the new index.</param>
    /// <param name="schema">The field definitions for the index schema.</param>
    /// <param name="options">Additional options for index creation.</param>
    /// <example>
    /// <code>
    /// var fields = new Ft.CreateField[]
    /// {
    ///     new Ft.CreateTextField("title"),
    ///     new Ft.CreateTagField("category"),
    ///     new Ft.CreateNumericField("price"),
    /// };
    /// var options = new Ft.CreateOptions
    /// {
    ///     DataType = Ft.DataType.Hash,
    ///     Prefixes = ["doc:"],
    /// };
    /// await Ft.CreateAsync(client, "index", fields, options);
    /// </code>
    /// </example>
    public static Task CreateAsync(BaseClient client, ValkeyKey index, IEnumerable<CreateField> schema, CreateOptions options)
        => client.Command(Request.FtCreate(index, schema, options));

    #endregion
    #region Nested Types

    /// <summary>
    /// The options for an operation to create a new search index.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public sealed class CreateOptions
    {
        #region Constants

        /// <summary>
        /// Disables stop-word filtering (<c>STOPWORDS 0</c>).
        /// </summary>
        public static readonly IEnumerable<ValkeyValue> NoStopWords = [];

        #endregion
        #region Public Properties

        /// <summary>
        /// The data structure type for the index (<c>ON HASH</c>/<c>ON JSON</c>).
        /// Defaults to <see cref="DataType.Hash"/>.
        /// </summary>
        public DataType DataType { get; init; } = DataType.Hash;

        /// <summary>
        /// Key prefixes to include in the index (<c>PREFIX prefix</c>).
        /// </summary>
        public IEnumerable<ValkeyValue> Prefixes { get; init; } = [];

        /// <summary>
        /// A filter expression that limits which documents are indexed,
        /// or <see cref="ValkeyValue.Null"/> for no filter (<c>FILTER expression</c>).
        /// </summary>
        public ValkeyValue Filter { get; init; }

        /// <summary>
        /// The default relevance score for documents in the index,
        /// or <see langword="null"/> for server default (<c>SCORE score</c>).
        /// </summary>
        public double? Score { get; init; }

        /// <summary>
        /// The name of a document field whose numeric value scales the relevance score,
        /// or <see cref="ValkeyValue.Null"/> for no score field (<c>SCORE_FIELD field</c>).
        /// </summary>
        public ValkeyValue ScoreField { get; init; }

        /// <summary>
        /// The default stemming language for documents in the index,
        /// or <see langword="null"/> for server default (<c>LANGUAGE language</c>).
        /// </summary>
        public Language? Language { get; init; }

        /// <summary>
        /// Whether to skip indexing existing documents on creation (<c>SKIPINITIALSCAN</c>).
        /// </summary>
        public bool SkipInitialScan { get; init; }

        /// <summary>
        /// The minimum word length for stemming,
        /// or <see langword="null"/> for server default (<c>MINSTEMSIZE min_stem_size</c>).
        /// </summary>
        public long? MinStemSize { get; init; }

        /// <summary>
        /// Whether to disable the retention of per-word offsets within a text field (<c>NOOFFSETS</c>).
        /// By default, offsets are enabled (<c>WITHOFFSETS</c>).
        /// </summary>
        public bool NoOffsets { get; init; }

        /// <summary>
        /// Custom stop words, <see cref="NoStopWords"/> to disable,
        /// or <see langword="null"/> for server default (<c>STOPWORDS count word</c>).
        /// </summary>
        public IEnumerable<ValkeyValue>? StopWords { get; init; }

        /// <summary>
        /// Custom punctuation characters to use for tokenization,
        /// or <see cref="ValkeyValue.Null"/> for server default (<c>PUNCTUATION punctuation</c>).
        /// </summary>
        public ValkeyValue Punctuation { get; init; }

        #endregion
        #region Internal Methods

        /// <summary>
        /// Converts these options to command arguments.
        /// </summary>
        internal GlideString[] ToArgs()
        {
            List<GlideString> args = [ValkeyLiterals.ON, .. DataType.ToArgs()];

            ValkeyValue[] prefixes = [.. Prefixes];
            if (prefixes.Length > 0)
            {
                args.AddRange(Request.ToKeywordCountArgs(ValkeyLiterals.PREFIX, prefixes));
            }

            if (!Filter.IsNull)
            {
                args.Add(ValkeyLiterals.FILTER);
                args.Add(Filter);
            }

            if (Score.HasValue)
            {
                args.Add(ValkeyLiterals.SCORE);
                args.Add(Score.Value.ToGlideString());
            }

            if (!ScoreField.IsNull)
            {
                args.Add(ValkeyLiterals.SCORE_FIELD);
                args.Add(ScoreField);
            }

            if (Language.HasValue)
            {
                args.Add(ValkeyLiterals.LANGUAGE);
                args.AddRange(Language.Value.ToArgs());
            }

            if (SkipInitialScan)
            {
                args.Add(ValkeyLiterals.SKIPINITIALSCAN);
            }

            if (MinStemSize.HasValue)
            {
                args.Add(ValkeyLiterals.MINSTEMSIZE);
                args.Add(MinStemSize.Value.ToGlideString());
            }

            if (NoOffsets)
            {
                args.Add(ValkeyLiterals.NOOFFSETS);
            }

            if (StopWords is not null)
            {
                args.AddRange(Request.ToKeywordCountArgs(ValkeyLiterals.STOPWORDS, StopWords));
            }

            if (!Punctuation.IsNull)
            {
                args.Add(ValkeyLiterals.PUNCTUATION);
                args.Add(Punctuation);
            }

            return [.. args];
        }

        #endregion
    }

    // TODO #789: Add a private protected constructor so that CreateField cannot be subclassed outside the library.
    /// <summary>
    /// Abstract base class for a new search index field.
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public abstract class CreateField
    {
        /// <summary>
        /// The field identifier: a hash field name or a JSON path (<c>field-identifier</c>).
        /// </summary>
        public required ValkeyValue Identifier { get; init; }

        /// <summary>
        /// An optional alias used as the field name in query results (<c>AS field-alias</c>).
        /// </summary>
        public ValkeyValue Alias { get; init; }

        /// <summary>
        /// Converts this field to command arguments.
        /// </summary>
        internal virtual GlideString[] ToArgs()
            => Alias.IsNull ? [Identifier] : [Identifier, ValkeyLiterals.AS, Alias];
    }

    /// <summary>
    /// A new full-text search index field (<c>TEXT</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public sealed class CreateTextField : CreateField
    {
        /// <summary>
        /// Creates a new <see cref="CreateTextField"/> with the specified identifier and optional alias.
        /// </summary>
        /// <param name="identifier">The field identifier.</param>
        /// <param name="alias">An optional alias for the field.</param>
        [SetsRequiredMembers]
        public CreateTextField(ValkeyValue identifier, ValkeyValue alias = default)
        {
            Identifier = identifier;
            Alias = alias;
        }

        /// <summary>
        /// Whether to disable stemming for this field (<c>NOSTEM</c>).
        /// </summary>
        public bool NoStem { get; init; }

        /// <summary>
        /// Whether to use a suffix trie to implement suffix-based wildcard queries (<c>WITHSUFFIXTRIE</c>/<c>NOSUFFIXTRIE</c>).
        /// By default, suffix queries are not supported.
        /// </summary>
        public bool WithSuffixTrie { get; init; } = false;

        /// <inheritdoc/>
        internal override GlideString[] ToArgs()
        {
            List<GlideString> args = [.. base.ToArgs(), ValkeyLiterals.TEXT];

            if (NoStem)
            {
                args.Add(ValkeyLiterals.NOSTEM);
            }

            if (WithSuffixTrie)
            {
                args.Add(ValkeyLiterals.WITHSUFFIXTRIE);
            }

            return [.. args];
        }
    }

    /// <summary>
    /// A new tag search index field (<c>TAG</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public sealed class CreateTagField : CreateField
    {
        /// <summary>
        /// Creates a new <see cref="CreateTagField"/> with the specified identifier and optional alias.
        /// </summary>
        /// <param name="identifier">The field identifier.</param>
        /// <param name="alias">An optional alias for the field.</param>
        [SetsRequiredMembers]
        public CreateTagField(ValkeyValue identifier, ValkeyValue alias = default)
        {
            Identifier = identifier;
            Alias = alias;
        }

        /// <summary>
        /// The separator character for splitting tag values,
        /// or <see langword="null"/> for server default (<c>SEPARATOR sep</c>).
        /// </summary>
        public char? Separator { get; init; }

        /// <summary>
        /// Whether tag comparisons are case-sensitive (<c>CASESENSITIVE</c>).
        /// </summary>
        public bool CaseSensitive { get; init; }

        /// <inheritdoc/>
        internal override GlideString[] ToArgs()
        {
            List<GlideString> args = [.. base.ToArgs(), ValkeyLiterals.TAG];

            if (Separator.HasValue)
            {
                args.Add(ValkeyLiterals.SEPARATOR);
                args.Add(Separator.Value.ToString());
            }

            if (CaseSensitive)
            {
                args.Add(ValkeyLiterals.CASESENSITIVE);
            }

            return [.. args];
        }
    }

    /// <summary>
    /// A new numeric search index field (<c>NUMERIC</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public sealed class CreateNumericField : CreateField
    {
        /// <summary>
        /// Creates a new <see cref="CreateNumericField"/> with the specified identifier and optional alias.
        /// </summary>
        /// <param name="identifier">The field identifier.</param>
        /// <param name="alias">An optional alias for the field.</param>
        [SetsRequiredMembers]
        public CreateNumericField(ValkeyValue identifier, ValkeyValue alias = default)
        {
            Identifier = identifier;
            Alias = alias;
        }

        /// <inheritdoc/>
        internal override GlideString[] ToArgs()
            => [.. base.ToArgs(), ValkeyLiterals.NUMERIC];
    }

    // TODO #789: Add a private protected constructor so that CreateVectorField cannot be subclassed outside the library.
    /// <summary>
    /// Abstract base class for a new vector search index field (<c>VECTOR</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public abstract class CreateVectorField : CreateField
    {
        /// <summary>
        /// The number of dimensions in the vector (<c>DIM number</c>).
        /// </summary>
        public required long Dimensions { get; init; }

        /// <summary>
        /// The distance metric for vector similarity (<c>DISTANCE_METRIC</c>).
        /// </summary>
        public required DistanceMetric DistanceMetric { get; init; }

        /// <summary>
        /// Initial vector capacity, or <see langword="null"/> for server default (<c>INITIAL_CAP size</c>).
        /// </summary>
        public long? InitialCap { get; init; }

        /// <summary>
        /// The element type and encoding of the vector (<c>TYPE</c>).
        /// Defaults to <see cref="VectorType.Float32"/>.
        /// </summary>
        public VectorType Type { get; init; } = VectorType.Float32;

        /// <summary>
        /// Builds the command arguments for this vector field with the given algorithm and algorithm-specific arguments.
        /// </summary>
        /// <param name="algorithm">The vector algorithm keyword.</param>
        /// <param name="algorithmArgs">The attributes specific to the algorithm.</param>
        private protected GlideString[] ToArgs(GlideString algorithm, params GlideString[] algorithmArgs)
        {
            List<GlideString> attributes =
            [
                ValkeyLiterals.DIM, Dimensions.ToGlideString(),
                ValkeyLiterals.DISTANCE_METRIC, .. DistanceMetric.ToArgs(),
                ValkeyLiterals.TYPE, .. Type.ToArgs(),
            ];

            if (InitialCap.HasValue)
            {
                attributes.AddRange([ValkeyLiterals.INITIAL_CAP, InitialCap.Value.ToGlideString()]);
            }

            attributes.AddRange(algorithmArgs);

            return [.. base.ToArgs(), ValkeyLiterals.VECTOR, algorithm, attributes.Count.ToGlideString(), .. attributes];
        }
    }

    /// <summary>
    /// A new vector search index field using the brute-force algorithm (<c>VECTOR FLAT</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public sealed class CreateVectorFieldFlat : CreateVectorField
    {
        /// <inheritdoc/>
        internal override GlideString[] ToArgs() => ToArgs(ValkeyLiterals.FLAT);
    }

    /// <summary>
    /// A new vector search index field using the Hierarchical Navigable Small World algorithm (<c>VECTOR HNSW</c>).
    /// </summary>
    /// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
    public sealed class CreateVectorFieldHnsw : CreateVectorField
    {
        /// <summary>
        /// Maximum outgoing edges per graph node,
        /// or <see langword="null"/> for server default (<c>M number</c>).
        /// </summary>
        public long? NumberOfEdges { get; init; }

        /// <summary>
        /// Vectors examined during index construction,
        /// or <see langword="null"/> for server default (<c>EF_CONSTRUCTION number</c>).
        /// </summary>
        public long? VectorsExaminedOnConstruction { get; init; }

        /// <summary>
        /// Vectors examined during queries,
        /// or <see langword="null"/> for server default (<c>EF_RUNTIME number</c>).
        /// </summary>
        public long? VectorsExaminedOnRuntime { get; init; }

        /// <inheritdoc/>
        internal override GlideString[] ToArgs()
        {
            List<GlideString> attributes = [];

            if (NumberOfEdges.HasValue)
            {
                attributes.AddRange([ValkeyLiterals.M, NumberOfEdges.Value.ToGlideString()]);
            }

            if (VectorsExaminedOnConstruction.HasValue)
            {
                attributes.AddRange([ValkeyLiterals.EF_CONSTRUCTION, VectorsExaminedOnConstruction.Value.ToGlideString()]);
            }

            if (VectorsExaminedOnRuntime.HasValue)
            {
                attributes.AddRange([ValkeyLiterals.EF_RUNTIME, VectorsExaminedOnRuntime.Value.ToGlideString()]);
            }

            return ToArgs(ValkeyLiterals.HNSW, [.. attributes]);
        }
    }

    #endregion
}
