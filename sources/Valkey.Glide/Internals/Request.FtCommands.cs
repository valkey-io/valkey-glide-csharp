// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Unicode;

using Valkey.Glide.ServerModules;

using static Valkey.Glide.Errors;
using static Valkey.Glide.Internals.FFI;

namespace Valkey.Glide.Internals;

internal static partial class Request
{
    #region Command Builders

    // TODO #704: Return Ft.AggregateRow[] rows from FtRowsConverter.
    public static Cmd<object[], IDictionary<ValkeyValue, ValkeyValue>[]> FtAggregate(ValkeyKey index, ValkeyValue query, Ft.AggregateOptions? options = null)
        => new(RequestType.FtAggregate, [index, query, .. options?.ToArgs() ?? []], false, FtAggregateConverter);

    // TODO valkey-io/valkey-glide#7973: Route standalone FT.AGGREGATE WITHCURSOR to the primary once glide-core does.
    public static Cmd<object[], Ft.AggregateCursorResult> FtAggregateWithCursor(ValkeyKey index, ValkeyValue query, Ft.AggregateOptions? options, Ft.CursorOptions cursorOptions)
        => new(RequestType.FtAggregate, [index, query, .. options?.ToArgs() ?? [], .. cursorOptions.ToArgs()], false, response => FtCursorConverter(response, index));

    public static Cmd<string, string> FtCreate(ValkeyKey index, IEnumerable<Ft.CreateField> schema, Ft.CreateOptions? options = null)
        => Simple<string>(RequestType.FtCreate, [index, .. options?.ToArgs() ?? [], ValkeyLiterals.SCHEMA, .. schema.SelectMany(field => field.ToArgs())]);

    public static Cmd<string, string> FtCursorDel(Ft.Cursor cursor)
        => Simple<string>(RequestType.FtCursorDel, [cursor.Index, cursor.Id.ToGlideString()]);

    public static Cmd<object[], Ft.AggregateCursorResult> FtCursorRead(Ft.AggregateCursor cursor, long? count)
    {
        List<GlideString> args = [cursor.Index, cursor.Id.ToGlideString()];

        if (count.HasValue)
        {
            args.Add(ValkeyLiterals.COUNT);
            args.Add(count.Value.ToGlideString());
        }

        return new(RequestType.FtCursorRead, [.. args], false, response => FtCursorConverter(response, cursor.Index));
    }

    public static Cmd<string, string> FtDropIndex(ValkeyKey index)
        => Simple<string>(RequestType.FtDropIndex, [index]);

    public static Cmd<object[], Ft.AggregateRow[]> FtHybrid(ValkeyKey index, Ft.HybridOptions options)
        => new(RequestType.FtHybrid, [index, .. options.ToArgs()], false, FtRowsConverter);

    public static Cmd<object[], Ft.AggregateCursorResult> FtHybridWithCursor(ValkeyKey index, Ft.HybridOptions options, Ft.CursorOptions cursorOptions)
        => new(RequestType.FtHybrid, [index, .. options.ToArgs(), .. cursorOptions.ToArgs()], false, response => FtCursorConverter(response, index));

    public static Cmd<Dictionary<GlideString, object>, Ft.InfoLocalResult> FtInfoLocal(ValkeyKey index, Ft.InfoOptions? options = null)
        => new(RequestType.FtInfo, [index, ValkeyLiterals.LOCAL, .. options?.ToArgs() ?? []], false, FtInfoLocalConverter);

    public static Cmd<object[], ISet<ValkeyValue>> FtList()
        => ToValkeyValueSet(RequestType.FtList);

    public static Cmd<object[], Ft.SearchResult> FtSearch(ValkeyKey index, ValkeyValue query, Ft.SearchOptions? options = null)
        => new(RequestType.FtSearch, [index, query, .. options?.ToArgs() ?? []], false, response => FtSearchConverter(response, options));

    #endregion
    #region Response Converters

    // TODO #704: Remove in favor of FtRowsConverter.
    internal static IDictionary<ValkeyValue, ValkeyValue>[] FtAggregateConverter(object[] response)
        => [.. response.Select(row => ((Dictionary<GlideString, object>)row).ToDictionary(
            kvp => (ValkeyValue)kvp.Key,
            kvp => ParseFtAggregateValue(kvp.Value)))];

    internal static Ft.AggregateCursorResult FtCursorConverter(object[] response, ValkeyKey index)
        => new()
        {
            Rows = FtRowsConverter((object[])response[0]),
            Cursor = new Ft.AggregateCursor(index, ToLong(response[1]))
        };

    internal static Ft.InfoLocalResult FtInfoLocalConverter(Dictionary<GlideString, object> map)
    {
        var indexDefinition = GetFtInfoMap(map, "index_definition");

        return new Ft.InfoLocalResult
        {
            IndexName = GetString(map, "index_name"),
            KeyType = ParseDataType(GetString(indexDefinition, "key_type")),
            Prefixes = GetValkeyValues(indexDefinition, "prefixes"),
            Attributes = ParseInfoFields(map),
            NumDocs = GetLong(map, "num_docs"),
            NumRecords = GetLong(map, "num_records"),
            TotalTermOccurrences = GetLong(map, "total_term_occurrences"),
            NumTerms = GetLong(map, "num_terms"),
            HashIndexingFailures = GetLong(map, "hash_indexing_failures"),
            BackfillInProgress = GetBool(map, "backfill_in_progress"),
            BackfillCompletePercent = GetDouble(map, "backfill_complete_percent"),
            MutationQueueSize = GetLong(map, "mutation_queue_size"),
            RecentMutationsQueueDelay = GetTimeSpan(map, "recent_mutations_queue_delay"),
            State = ParseInfoState(GetString(map, "state")),
            Punctuation = TryGetValkeyValue(map, "punctuation"),
            StopWords = TryGetValkeyValues(map, "stop_words"),
            WithOffsets = TryGetBool(map, "with_offsets"),
            MinStemSize = TryGetLong(map, "min_stem_size"),

            // default_score and score_field require search.emulate-release 1.3.0 or later.
            // Below that, valkey-search omits score_field and reports a placeholder default_score of "1".
            // Set DefaultScore to null unless score_field is present rather than returning the meaningless placeholder.
            // See https://valkey.io/commands/ft.info/#reply
            ScoreField = indexDefinition.ContainsKey("score_field") ? GetValkeyValue(indexDefinition, "score_field") : ValkeyValue.Null,
            DefaultScore = indexDefinition.ContainsKey("score_field") ? GetDouble(indexDefinition, "default_score") : null,

            Filter = TryGetValkeyValue(indexDefinition, "filter"),
            FilterRejectedKeys = TryGetLong(map, "filter_rejected_keys"),
            Language = map.ContainsKey("language") ? ParseLanguage(GetString(map, "language")) : null,
        };
    }

    // TODO #704: Use for FT.AGGREGATE rows without a cursor too.
    /// <summary>
    /// Converts FT.HYBRID and cursor rows.
    /// </summary>
    /// <param name="response">The rows to convert.</param>
    /// <exception cref="RequestException">Thrown if a row is not a map.</exception>
    internal static Ft.AggregateRow[] FtRowsConverter(object[] response)
        => [.. response.Select(row => new Ft.AggregateRow((row as Dictionary<GlideString, object>
            ?? throw new RequestException($"Unexpected FT row type: {row?.GetType()}, expected a map"))
            .ToDictionary(
                kvp => (ValkeyValue)kvp.Key,
                kvp => ValkeyResult.Create(kvp.Value))))];

    internal static Ft.SearchResult FtSearchConverter(object[] response, Ft.SearchOptions? options)
    {
        // Reply shapes:
        // - [count]: no documents section (e.g. with LIMIT 0 0).
        // - [count, {key: fields, ...}]: each document is its field map.
        // - [count, {key: [score?, sortKey?, fields], ...}]: with WITHSCORES and/or WITHSORTKEYS.
        var count = ToLong(response[0]);
        if (response.Length == 1)
        {
            return new Ft.SearchResult(count, []);
        }

        var documents = (Dictionary<GlideString, object>)response[1];

        var withScores = options?.WithScores ?? false;
        // TODO valkey-io/valkey-glide#7968: Drop the NOCONTENT exclusion once glide-core parses that reply shape.
        var withSortKeys = options?.SortBy is { WithSortKeys: true } && options.Return?.Any() != false;

        Ft.SearchDocument[] docs = [.. documents.Select(kvp => ParseFtSearchDocument(ToValkeyKey(kvp.Key), kvp.Value, withScores, withSortKeys))];
        return new Ft.SearchResult(count, docs);
    }

    #endregion
    #region Argument Builders

    /// <summary>
    /// Converts parameter name-value pairs into a counted array: <c>PARAMS nargs name1 value1 name2 value2 ...</c>,
    /// or no arguments if there are no parameters.
    /// </summary>
    /// <param name="pairs">The parameter name-value pairs to convert.</param>
    internal static GlideString[] ToParams(IDictionary<ValkeyValue, ValkeyValue> pairs)
    {
        if (pairs.Count == 0)
        {
            return [];
        }

        var values = ToValkeyValues(pairs);
        return [ValkeyLiterals.PARAMS, values.Length.ToGlideString(), .. values];
    }

    #endregion
    #region Enum Parsers

    /// <summary>
    /// Parses an FT.INFO <c>key_type</c> value as a <see cref="Ft.DataType"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a known key type.</exception>
    internal static Ft.DataType ParseDataType(string value) => value switch
    {
        "HASH" => Ft.DataType.Hash,
        "JSON" => Ft.DataType.Json,
        _ => throw new RequestException($"Unknown FT.INFO key_type: '{value}'"),
    };

    /// <summary>
    /// Parses an FT.INFO <c>distance_metric</c> value as a <see cref="Ft.DistanceMetric"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a known distance metric.</exception>
    internal static Ft.DistanceMetric ParseDistanceMetric(string value) => value switch
    {
        "COSINE" => Ft.DistanceMetric.Cosine,
        "IP" => Ft.DistanceMetric.InnerProduct,
        "L2" => Ft.DistanceMetric.Euclidean,
        _ => throw new RequestException($"Unknown FT.INFO distance_metric: '{value}'"),
    };

    /// <summary>
    /// Parses an FT.INFO <c>state</c> value as a <see cref="Ft.InfoState"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a known state.</exception>
    internal static Ft.InfoState ParseInfoState(string value) => value switch
    {
        "ready" => Ft.InfoState.Ready,
        "backfill_in_progress" => Ft.InfoState.BackfillInProgress,
        "backfill_paused_by_oom" => Ft.InfoState.BackfillPausedByOom,
        _ => throw new RequestException($"Unknown FT.INFO state: '{value}'"),
    };

    /// <summary>
    /// Parses an FT.INFO <c>language</c> value as a <see cref="Ft.Language"/>. valkey-search reports languages in lowercase.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a known language.</exception>
    internal static Ft.Language ParseLanguage(string value) => value switch
    {
        "arabic" => Ft.Language.Arabic,
        "dutch" => Ft.Language.Dutch,
        "english" => Ft.Language.English,
        "french" => Ft.Language.French,
        "german" => Ft.Language.German,
        "indonesian" => Ft.Language.Indonesian,
        "italian" => Ft.Language.Italian,
        "portuguese" => Ft.Language.Portuguese,
        "russian" => Ft.Language.Russian,
        "spanish" => Ft.Language.Spanish,
        "swedish" => Ft.Language.Swedish,
        "turkish" => Ft.Language.Turkish,
        _ => throw new RequestException($"Unknown FT.INFO language: '{value}'"),
    };

    /// <summary>
    /// Parses an FT.INFO <c>data_type</c> value as a <see cref="Ft.VectorType"/>.
    /// </summary>
    /// <param name="value">The value to parse.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="value"/> is not a known vector type.</exception>
    internal static Ft.VectorType ParseVectorType(string value) => value switch
    {
        "BFLOAT16" => Ft.VectorType.BFloat16,
        "FLOAT16" => Ft.VectorType.Float16,
        "FLOAT32" => Ft.VectorType.Float32,
        _ => throw new RequestException($"Unknown FT.INFO data_type: '{value}'"),
    };

    #endregion
    #region Converter Helpers

    private static Ft.SearchDocument ParseFtSearchDocument(ValkeyKey key, object value, bool withScores, bool withSortKeys)
    {
        // Without WITHSCORES or WITHSORTKEYS, the document is its field map.
        if (!withScores && !withSortKeys)
        {
            return new Ft.SearchDocument(key, ToValkeyValueMap((Dictionary<GlideString, object>)value));
        }

        // Otherwise, the document is a [score, sortKey, fields] tuple, with only the requested parts present.
        var tuple = (object[])value;

        var index = 0;
        double? score = withScores ? ParseFtScore(key, tuple[index++]) : null;
        var sortKey = withSortKeys ? ToValkeyValue(tuple[index++]) : ValkeyValue.Null;
        var fields = ToValkeyValueMap((Dictionary<GlideString, object>)tuple[index]);

        return new Ft.SearchDocument(key, fields, sortKey, score);
    }

    private static double ParseFtScore(ValkeyKey key, object value)
        => value is GlideString gs && double.TryParse(gs.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var score)
            ? score
            : throw new RequestException($"Unparseable FT.SEARCH score '{value}' for key '{key}'");

    // TODO #704: Remove, in favor of FtRowsConverter.
    private static ValkeyValue ParseFtAggregateValue(object? value)
        => value switch
        {
            null => ValkeyValue.Null,
            GlideString gs => (ValkeyValue)gs,
            long l => (ValkeyValue)l,
            double d => (ValkeyValue)d,
            bool b => (ValkeyValue)b,
            object[] arr => (ValkeyValue)ToJsonArrayLiteral(arr),
            _ => throw new RequestException($"Unexpected FT.AGGREGATE value type: {value.GetType()}"),
        };

    // TODO #704: Remove once FT.AGGREGATE array values are returned as arrays.
    private static string ToJsonArrayLiteral(object[] arr)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            WriteJsonValue(writer, arr);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    // TODO #704: Remove once FT.AGGREGATE array values are returned as arrays.
    private static void WriteJsonValue(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null:
                writer.WriteNullValue();
                break;
            case object[] array:
                writer.WriteStartArray();
                foreach (var item in array)
                {
                    WriteJsonValue(writer, item);
                }

                writer.WriteEndArray();
                break;
            case long l:
                writer.WriteNumberValue(l);
                break;
            case double d when double.IsFinite(d):
                writer.WriteNumberValue(d);
                break;
            case bool b:
                writer.WriteBooleanValue(b);
                break;
            case GlideString gs when Utf8.IsValid(gs.Bytes):
                writer.WriteStringValue(gs.Bytes);
                break;
            case GlideString:
                throw new RequestException("FT.AGGREGATE array value is not valid UTF-8 and cannot be written as JSON");
            default:
                throw new RequestException($"Unexpected FT.AGGREGATE array value type: {value.GetType()}");
        }
    }

    // TODO valkey-io/valkey-glide#7972: Remove ToMap once glide-core normalizes all FT.INFO dictionaries to maps.
    private static Dictionary<GlideString, object> ToMap(object value)
    {
        if (value is Dictionary<GlideString, object> alreadyMap)
        {
            return alreadyMap;
        }

        var flat = (object[])value;

        Dictionary<GlideString, object> result = [];
        for (int i = 0; i < flat.Length; i += 2)
        {
            result[(GlideString)flat[i]] = flat[i + 1];
        }

        return result;
    }

    /// <summary>
    /// Returns a required FT.INFO map from the given response dictionary, converting a flat array with <see cref="ToMap"/>.
    /// </summary>
    /// <param name="map">The response dictionary.</param>
    /// <param name="key">The field key to read.</param>
    /// <exception cref="RequestException">Thrown if <paramref name="key"/> is missing from <paramref name="map"/>.</exception>
    private static Dictionary<GlideString, object> GetFtInfoMap(Dictionary<GlideString, object> map, string key)
        => map.TryGetValue(key, out var value)
            ? ToMap(value)
            : throw new RequestException($"Response missing required field '{key}'");

    private static Ft.InfoField[] ParseInfoFields(Dictionary<GlideString, object> map)
        => [.. GetObjects(map, "attributes").Select(ParseInfoField)];

    private static Ft.InfoField ParseInfoField(object attribute)
    {
        var fieldMap = ToMap(attribute);
        var type = GetString(fieldMap, "type");
        var identifier = GetValkeyValue(fieldMap, "identifier");
        var name = GetValkeyValue(fieldMap, "attribute");
        var userIndexedMemory = GetLong(fieldMap, "user_indexed_memory");

        return type switch
        {
            "TEXT" => new Ft.InfoTextField
            {
                Identifier = identifier,
                Attribute = name,
                UserIndexedMemory = userIndexedMemory,
                WithSuffixTrie = GetBool(fieldMap, "WITH_SUFFIX_TRIE"),
                NoStem = GetBool(fieldMap, "NO_STEM"),
            },
            "TAG" => new Ft.InfoTagField
            {
                Identifier = identifier,
                Attribute = name,
                UserIndexedMemory = userIndexedMemory,
                Separator = GetChar(fieldMap, "SEPARATOR"),
                CaseSensitive = GetBool(fieldMap, "CASESENSITIVE"),
                Size = GetLong(fieldMap, "size"),
            },
            "NUMERIC" => new Ft.InfoNumericField
            {
                Identifier = identifier,
                Attribute = name,
                UserIndexedMemory = userIndexedMemory,
            },
            "VECTOR" => ParseInfoVectorField(identifier, name, userIndexedMemory, fieldMap),
            _ => throw new RequestException($"Unknown FT.INFO field type: '{type}'"),
        };
    }

    private static Ft.InfoVectorField ParseInfoVectorField(
        ValkeyValue identifier,
        ValkeyValue attribute,
        long userIndexedMemory,
        Dictionary<GlideString, object> fieldMap)
    {
        var indexMap = GetFtInfoMap(fieldMap, "index");
        var algorithmMap = GetFtInfoMap(indexMap, "algorithm");

        var capacity = GetLong(indexMap, "capacity");
        var dimensions = GetLong(indexMap, "dimensions");
        var distanceMetric = ParseDistanceMetric(GetString(indexMap, "distance_metric"));
        var type = ParseVectorType(GetString(indexMap, "data_type"));
        var size = GetLong(indexMap, "size");

        return GetString(algorithmMap, "name") switch
        {
            "FLAT" => new Ft.InfoVectorFieldFlat
            {
                Identifier = identifier,
                Attribute = attribute,
                UserIndexedMemory = userIndexedMemory,
                Capacity = capacity,
                Dimensions = dimensions,
                DistanceMetric = distanceMetric,
                Type = type,
                Size = size,
                BlockSize = GetLong(algorithmMap, "block_size"),
            },
            "HNSW" => new Ft.InfoVectorFieldHnsw
            {
                Identifier = identifier,
                Attribute = attribute,
                UserIndexedMemory = userIndexedMemory,
                Capacity = capacity,
                Dimensions = dimensions,
                DistanceMetric = distanceMetric,
                Type = type,
                Size = size,
                M = GetLong(algorithmMap, "m"),
                EfConstruction = GetLong(algorithmMap, "ef_construction"),
                EfRuntime = GetLong(algorithmMap, "ef_runtime"),
            },
            var unknown => throw new RequestException($"Unknown FT.INFO vector algorithm: '{unknown}'"),
        };
    }

    #endregion
}
