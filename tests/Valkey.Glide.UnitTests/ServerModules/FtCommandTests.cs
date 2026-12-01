// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Text.Json;

using Valkey.Glide.ServerModules;

using static Valkey.Glide.Internals.FFI;

namespace Valkey.Glide.UnitTests.ServerModules;

public class FtCommandTests
{
    [Fact]
    public void FtCreate()
    {
        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "title", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("title")]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "SCHEMA", "title", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("title")], new Ft.CreateOptions()));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "JSON", "SCHEMA", "f", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { DataType = Ft.DataType.Json }));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "PREFIX", "2", "a:", "b:", "SCHEMA", "f", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { Prefixes = ["a:", "b:"] }));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "SKIPINITIALSCAN", "SCHEMA", "f", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { SkipInitialScan = true }));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "MINSTEMSIZE", "3", "SCHEMA", "f", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { MinStemSize = 3 }));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "NOOFFSETS", "SCHEMA", "f", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { NoOffsets = true }));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "STOPWORDS", "2", "the", "a", "SCHEMA", "f", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { StopWords = ["the", "a"] }));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "STOPWORDS", "0", "SCHEMA", "f", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { StopWords = Ft.CreateOptions.NoStopWords }));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "PUNCTUATION", ".,", "SCHEMA", "f", "TEXT"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { Punctuation = ".," }));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "$.f", "AS", "f", "TEXT", "NOSTEM", "NOSUFFIXTRIE"],
            Request.FtCreate("idx", [new Ft.CreateTextField("$.f", "f") { NoStem = true, WithSuffixTrie = false }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "f", "TAG", "SEPARATOR", "|", "CASESENSITIVE"],
            Request.FtCreate("idx", [new Ft.CreateTagField("f") { Separator = '|', CaseSensitive = true }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "$.f", "AS", "f", "NUMERIC"],
            Request.FtCreate("idx", [new Ft.CreateNumericField("$.f", "f")]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "v", "VECTOR", "FLAT", "6", "DIM", "128", "DISTANCE_METRIC", "COSINE", "TYPE", "FLOAT32"],
            Request.FtCreate("idx", [new Ft.CreateVectorFieldFlat { Identifier = "v", Dimensions = 128, DistanceMetric = Ft.DistanceMetric.Cosine }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "v", "VECTOR", "FLAT", "8", "DIM", "64", "DISTANCE_METRIC", "L2", "TYPE", "FLOAT32", "INITIAL_CAP", "1000"],
            Request.FtCreate("idx", [new Ft.CreateVectorFieldFlat { Identifier = "v", Dimensions = 64, DistanceMetric = Ft.DistanceMetric.Euclidean, InitialCap = 1000 }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "v", "VECTOR", "HNSW", "12", "DIM", "256", "DISTANCE_METRIC", "IP", "TYPE", "FLOAT32", "M", "16", "EF_CONSTRUCTION", "200", "EF_RUNTIME", "10"],
            Request.FtCreate("idx", [new Ft.CreateVectorFieldHnsw { Identifier = "v", Dimensions = 256, DistanceMetric = Ft.DistanceMetric.InnerProduct, NumberOfEdges = 16, VectorsExaminedOnConstruction = 200, VectorsExaminedOnRuntime = 10 }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "PREFIX", "1", "p:", "SCHEMA", "t", "TEXT", "c", "TAG", "n", "NUMERIC", "v", "VECTOR", "FLAT", "6", "DIM", "3", "DISTANCE_METRIC", "COSINE", "TYPE", "FLOAT32"],
            Request.FtCreate("idx", [new Ft.CreateTextField("t"), new Ft.CreateTagField("c"), new Ft.CreateNumericField("n"), new Ft.CreateVectorFieldFlat { Identifier = "v", Dimensions = 3, DistanceMetric = Ft.DistanceMetric.Cosine }], new Ft.CreateOptions { Prefixes = ["p:"] }));
    }

    [Fact]
    public void FtDropIndex()
        => CmdAssert.Equal(RequestType.FtDropIndex, ["idx"], Request.FtDropIndex("idx"));

    [Fact]
    public void FtList()
        => CmdAssert.Equal(RequestType.FtList, [], Request.FtList());

    [Fact]
    public void FtSearch()
    {
        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*"],
            Request.FtSearch("idx", "*"));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions()));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "NOCONTENT"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { Return = Ft.SearchOptions.NoContent }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "WITHSORTKEYS", "SORTBY", "f", "ASC"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { SortBy = new Ft.SearchSortBy { Field = "f", Order = SortOrder.Ascending, WithSortKeys = true } }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "NOCONTENT", "WITHSORTKEYS", "SORTBY", "f"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { Return = Ft.SearchOptions.NoContent, SortBy = new Ft.SearchSortBy { Field = "f", WithSortKeys = true } }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "VERBATIM", "INCONSISTENT", "SOMESHARDS", "INORDER"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { Verbatim = true, Inconsistent = true, SomeShards = true, InOrder = true }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "SLOP", "2"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { Slop = 2 }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "LIMIT", "10", "20"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { Limit = new Ft.SearchLimit { Offset = 10, Count = 20 } }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "SORTBY", "f", "ASC"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { SortBy = new Ft.SearchSortBy { Field = "f", Order = SortOrder.Ascending } }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "SORTBY", "f", "DESC"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { SortBy = new Ft.SearchSortBy { Field = "f", Order = SortOrder.Descending } }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "SORTBY", "f"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { SortBy = new Ft.SearchSortBy { Field = "f" } }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "RETURN", "4", "a", "$.b", "AS", "b"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { Return = ["a", new Ft.SearchReturnField { Field = "$.b", Name = "b" }] }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "@f:$t", "PARAMS", "2", "t", "v"],
            Request.FtSearch("idx", "@f:$t", new Ft.SearchOptions { Params = new Dictionary<ValkeyValue, ValkeyValue> { ["t"] = "v" } }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "TIMEOUT", "500"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { Timeout = TimeSpan.FromMilliseconds(500) }));
    }

    [Fact]
    public void FtAggregate()
    {
        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*"],
            Request.FtAggregate("idx", "*"));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions()));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "VERBATIM", "INORDER", "SLOP", "3"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Verbatim = true, InOrder = true, Slop = 3 }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "LOAD", "*"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { LoadFields = null }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "LOAD", "2", "@a", "@b"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { LoadFields = ["@a", "@b"] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { LoadFields = Ft.AggregateOptions.LoadNone }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "@f:$t", "PARAMS", "2", "t", "v"],
            Request.FtAggregate("idx", "@f:$t", new Ft.AggregateOptions { Params = new Dictionary<ValkeyValue, ValkeyValue> { ["t"] = "v" } }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "TIMEOUT", "1000"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Timeout = TimeSpan.FromSeconds(1) }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "GROUPBY", "1", "@c", "REDUCE", "COUNT", "0", "AS", "n"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateGroupBy { Fields = ["@c"], Reducers = [new Ft.AggregateReducer { Function = Ft.ReducerFunction.Count, Name = "n" }] }] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "SORTBY", "2", "@s", "ASC", "MAX", "10"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateSortBy { Expressions = [new Ft.AggregateSortExpression { Expression = "@s", Order = SortOrder.Ascending }], Max = 10 }] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "FILTER", "@p > 0"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateFilter("@p > 0")] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "APPLY", "upper(@n)", "AS", "u"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateApply { Expression = "upper(@n)", Name = "u" }] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "LIMIT", "5", "10"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateLimit { Offset = 5, Count = 10 }] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "GROUPBY", "1", "@c", "SORTBY", "1", "@n", "LIMIT", "0", "5"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateGroupBy { Fields = ["@c"] }, new Ft.AggregateSortBy { Expressions = ["@n"] }, new Ft.AggregateLimit { Count = 5 }] }));
    }

    [Fact]
    public void FtInfoLocal()
    {
        CmdAssert.Equal(
            RequestType.FtInfo,
            ["idx", "LOCAL"],
            Request.FtInfoLocal("idx"));

        CmdAssert.Equal(
            RequestType.FtInfo,
            ["idx", "LOCAL", "SOMESHARDS"],
            Request.FtInfoLocal("idx", new Ft.InfoOptions { SomeShards = true }));

        CmdAssert.Equal(
            RequestType.FtInfo,
            ["idx", "LOCAL", "INCONSISTENT"],
            Request.FtInfoLocal("idx", new Ft.InfoOptions { Inconsistent = true }));

        CmdAssert.Equal(
            RequestType.FtInfo,
            ["idx", "LOCAL", "SOMESHARDS", "INCONSISTENT"],
            Request.FtInfoLocal("idx", new Ft.InfoOptions { SomeShards = true, Inconsistent = true }));
    }

    [Fact]
    public void FtCreateParity()
    {
        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "v", "VECTOR", "FLAT", "6", "DIM", "4", "DISTANCE_METRIC", "L2", "TYPE", "FLOAT16"],
            Request.FtCreate("idx", [new Ft.CreateVectorFieldFlat { Identifier = "v", Dimensions = 4, DistanceMetric = Ft.DistanceMetric.Euclidean, Type = Ft.VectorType.Float16 }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "v", "VECTOR", "HNSW", "6", "DIM", "4", "DISTANCE_METRIC", "L2", "TYPE", "BFLOAT16"],
            Request.FtCreate("idx", [new Ft.CreateVectorFieldHnsw { Identifier = "v", Dimensions = 4, DistanceMetric = Ft.DistanceMetric.Euclidean, Type = Ft.VectorType.BFloat16 }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "f", "TEXT", "SORTABLE", "UNF"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f") { Sortable = true, Unf = true }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "f", "TAG", "SORTABLE"],
            Request.FtCreate("idx", [new Ft.CreateTagField("f") { Sortable = true }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "f", "NUMERIC", "SORTABLE", "UNF"],
            Request.FtCreate("idx", [new Ft.CreateNumericField("f") { Sortable = true, Unf = true }]));

        _ = Assert.Throws<ArgumentException>(() =>
            Request.FtCreate("idx", [new Ft.CreateTextField("f") { Unf = true }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "SCHEMA", "f", "TEXT", "WEIGHT", "2.5"],
            Request.FtCreate("idx", [new Ft.CreateTextField("f") { Weight = 2.5 }]));

        CmdAssert.Equal(
            RequestType.FtCreate,
            ["idx", "ON", "HASH", "SCORE", "0.5", "LANGUAGE", "ENGLISH", "FILTER", "@active:{true}", "SCORE_FIELD", "popularity", "SCHEMA", "f", "TEXT"],
            Request.FtCreate(
                "idx",
                [new Ft.CreateTextField("f")],
                new Ft.CreateOptions
                {
                    Score = 0.5,
                    Language = Ft.Language.English,
                    Filter = "@active:{true}",
                    ScoreField = "popularity",
                }));
    }

    [Fact]
    public void FtSearchScoring()
    {
        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "WITHSCORES"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { WithScores = true }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "INKEYS", "2", "k1", "k2"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { InKeys = ["k1", "k2"] }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "INKEYS", "0"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { InKeys = [] }));

        CmdAssert.Equal(
            RequestType.FtSearch,
            ["idx", "*", "LIMIT", "0", "0"],
            Request.FtSearch("idx", "*", new Ft.SearchOptions { Limit = new Ft.SearchLimit { Count = 0 } }));
    }

    [Fact]
    public void FtAggregateScoringAndCursor()
    {
        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "ADDSCORES"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { AddScores = true }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "LOAD", "3", "f", "AS", "alias"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { LoadFieldEntries = [new Ft.LoadField("f", "alias")] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "WITHCURSOR", "COUNT", "10", "MAXIDLE", "1000"],
            Request.FtAggregateWithCursor("idx", "*", null, new Ft.CursorOptions { Count = 10, MaxIdle = TimeSpan.FromSeconds(1) }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "GROUPBY", "1", "@c", "REDUCE", "TOLIST", "1", "@color", "AS", "colors"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateGroupBy { Fields = ["@c"], Reducers = [Ft.AggregateReducer.ToList("@color").As("colors")] }] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "GROUPBY", "1", "@c", "REDUCE", "FIRST_VALUE", "4", "@title", "BY", "@price", "DESC", "AS", "most_expensive"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateGroupBy { Fields = ["@c"], Reducers = [Ft.AggregateReducer.FirstValue("@title", new Ft.AggregateSortExpression { Expression = "@price", Order = SortOrder.Descending }).As("most_expensive")] }] }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "GROUPBY", "1", "@c", "REDUCE", "RANDOM_SAMPLE", "2", "@score", "5", "AS", "sample"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { Clauses = [new Ft.AggregateGroupBy { Fields = ["@c"], Reducers = [Ft.AggregateReducer.RandomSample("@score", 5).As("sample")] }] }));
    }

    [Fact]
    public void FtCursor()
    {
        CmdAssert.Equal(
            RequestType.FtCursorRead,
            ["idx", "42"],
            Request.FtCursorRead(new Ft.AggregateCursor("idx", 42), null));

        CmdAssert.Equal(
            RequestType.FtCursorRead,
            ["idx", "42", "COUNT", "5"],
            Request.FtCursorRead(new Ft.AggregateCursor("idx", 42), 5));

        CmdAssert.Equal(
            RequestType.FtCursorDel,
            ["idx", "42"],
            Request.FtCursorDel(new Ft.AggregateCursor("idx", 42)));
    }

    [Fact]
    public void FtHybridArgvParity()
    {
        var args1 = Request.FtHybrid(
            "idx",
            new Ft.HybridSearchArm { Query = "hello world" },
            new Ft.HybridVsimArm { Field = "vec", Vector = "rawvectorbytes", K = 10 })
            .Args
            .ToStrings();

        Assert.Equal("idx", args1[0]);
        Assert.Equal("SEARCH", args1[1]);
        Assert.Equal("hello world", args1[2]);
        Assert.Equal("VSIM", args1[3]);
        Assert.Equal("@vec", args1[4]);
        Assert.StartsWith("$", args1[5]);
        Assert.DoesNotContain("-", args1[5]);
        Assert.Equal("KNN", args1[6]);
        Assert.Equal("2", args1[7]);
        Assert.Equal("K", args1[8]);
        Assert.Equal("10", args1[9]);
        Assert.Equal("PARAMS", args1[10]);
        Assert.Equal("2", args1[11]);
        Assert.Equal(args1[5][1..], args1[12]);
        Assert.Equal("rawvectorbytes", args1[13]);
        Assert.Equal(14, args1.Length);

        var args2 = Request.FtHybridWithCursor(
            "idx",
            new Ft.HybridSearchArm { Query = "hello world", YieldScoreAs = "ss" },
            new Ft.HybridVsimArm { Field = "vec", Vector = "$qv", K = 10, YieldScoreAs = "vs" },
            new Ft.HybridOptions
            {
                Combine = new Ft.HybridRrf { Constant = 60 },
                LoadFields = [new Ft.LoadField("title")],
                Params = new Dictionary<ValkeyValue, ValkeyValue> { ["qv"] = "rawbytes" },
            },
            new Ft.CursorOptions { Count = 10 })
            .Args
            .ToStrings();

        Assert.Equal(
            [
                "idx",
                "SEARCH", "hello world", "YIELD_SCORE_AS", "ss",
                "VSIM", "@vec", "$qv", "KNN", "2", "K", "10", "YIELD_SCORE_AS", "vs",
                "COMBINE", "RRF", "2", "CONSTANT", "60",
            ],
            args2[..19]);

        Assert.Contains("LOAD", args2);
        Assert.Contains("PARAMS", args2);
        Assert.Contains("WITHCURSOR", args2);
        int loadIdx = Array.IndexOf(args2, "LOAD");
        int paramsIdx = Array.IndexOf(args2, "PARAMS");
        int cursorIdx = Array.IndexOf(args2, "WITHCURSOR");
        Assert.True(loadIdx < paramsIdx);
        Assert.True(paramsIdx < cursorIdx);

        var args3 = Request.FtHybrid(
            "idx",
            new Ft.HybridSearchArm { Query = "hello" },
            new Ft.HybridVsimArm { Field = "vec", Vector = "$qv" },
            new Ft.HybridOptions
            {
                LocalOnly = true,
                Params = new Dictionary<ValkeyValue, ValkeyValue> { ["qv"] = "unused" },
                Clauses = [new Ft.AggregateFilter("@price > 10")],
            })
            .Args
            .ToStrings();

        Assert.Equal(
            [
                "idx",
                "SEARCH", "hello",
                "VSIM", "@vec", "$qv",
                "LOCALONLY",
                "PARAMS", "2", "qv", "unused",
                "FILTER", "@price > 10",
            ],
            args3);
    }

    [Fact]
    public void FtHybridVsimFilterAndCombineVariants()
    {
        Assert.Equal(
            ["FILTER", "@tag:{a}"],
            new Ft.HybridVsimFilter("@tag:{a}").ToArgs());

        Assert.Equal(
            ["FILTER", "3", "@tag:{a}", "POLICY", "ADHOC"],
            new Ft.HybridVsimFilter("@tag:{a}") { Policy = Ft.HybridFilterPolicy.Adhoc }.ToArgs());

        Assert.Equal(
            ["FILTER", "5", "@tag:{a}", "POLICY", "BATCHES", "BATCH_SIZE", "100"],
            new Ft.HybridVsimFilter("@tag:{a}") { Policy = Ft.HybridFilterPolicy.Batches, BatchSize = 100 }.ToArgs());

        _ = Assert.Throws<ArgumentException>(() =>
            new Ft.HybridVsimFilter("@tag:{a}") { BatchSize = 100 }.ToArgs());

        Assert.Equal(
            ["COMBINE", "LINEAR", "4", "ALPHA", "0.3", "BETA", "0.7"],
            new Ft.HybridLinear { Alpha = 0.3, Beta = 0.7 }.ToArgs());

        _ = Assert.Throws<ArgumentException>(() => new Ft.HybridLinear { Alpha = 0.3 }.ToArgs());

        Assert.Equal(
            ["COMBINE", "FUNCTION", "2", "EXPR", "@ss + @vs"],
            new Ft.HybridFunction { Expr = "@ss + @vs" }.ToArgs());

        _ = Assert.Throws<ArgumentException>(() => new Ft.HybridRrf { Constant = -1 }.ToArgs());
    }

    [Fact]
    public void FtHybrid_RawVectorStartingWithDollarByte_IsNotTreatedAsParamReference()
    {
        byte[] vectorStartingWithDollarByte = [0x24, 0x00, 0x00, 0x00];
        var vsimArm = new Ft.HybridVsimArm { Field = "vec", Vector = vectorStartingWithDollarByte, K = 10 };
        Assert.False(vsimArm.IsParamReference);

        var args = Request.FtHybrid(
            "idx",
            new Ft.HybridSearchArm { Query = "*" },
            vsimArm).Args;

        GlideString paramsLiteral = "PARAMS";
        int paramsIdx = Array.IndexOf(args, paramsLiteral);
        Assert.True(paramsIdx >= 0);
        GlideString paramValue = args[paramsIdx + 3];
        Assert.Equal((GlideString)vectorStartingWithDollarByte, paramValue);
    }

    [Fact]
    public void CursorOptions_NonPositiveMaxIdle_ThrowsAtCreation()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new Ft.CursorOptions { MaxIdle = TimeSpan.Zero });
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new Ft.CursorOptions { MaxIdle = TimeSpan.FromSeconds(-1) });
        Assert.Null(new Ft.CursorOptions().MaxIdle);
        Assert.Equal(TimeSpan.FromMilliseconds(1500), new Ft.CursorOptions { MaxIdle = TimeSpan.FromMilliseconds(1500) }.MaxIdle);
    }

    [Fact]
    public void SortOrder_ToArgs_MapsEveryOrder()
    {
        Assert.Empty(SortOrder.Default.ToArgs());
        Assert.Equal(["ASC"], SortOrder.Ascending.ToArgs().ToStrings());
        Assert.Equal(["DESC"], SortOrder.Descending.ToArgs().ToStrings());
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => ((SortOrder)99).ToArgs());
    }

    [Fact]
    public void AggregateReducer_Factories_ReportTheirOwnFunction()
    {
        Assert.Equal(Ft.ReducerFunction.Count, Ft.AggregateReducer.Count().Function);
        Assert.Equal(Ft.ReducerFunction.CountDistinct, Ft.AggregateReducer.CountDistinct("@f").Function);
        Assert.Equal(Ft.ReducerFunction.Sum, Ft.AggregateReducer.Sum("@f").Function);
        Assert.Equal(Ft.ReducerFunction.Min, Ft.AggregateReducer.Min("@f").Function);
        Assert.Equal(Ft.ReducerFunction.Max, Ft.AggregateReducer.Max("@f").Function);
        Assert.Equal(Ft.ReducerFunction.Avg, Ft.AggregateReducer.Avg("@f").Function);
        Assert.Equal(Ft.ReducerFunction.Stddev, Ft.AggregateReducer.Stddev("@f").Function);
        Assert.Equal(Ft.ReducerFunction.ToList, Ft.AggregateReducer.ToList("@f").Function);
        Assert.Equal(Ft.ReducerFunction.FirstValue, Ft.AggregateReducer.FirstValue("@f").Function);
        Assert.Equal(Ft.ReducerFunction.RandomSample, Ft.AggregateReducer.RandomSample("@f", 10).Function);
    }

    [Fact]
    public void AggregateReducer_Factories_EmitReduceArguments()
    {
        Assert.Equal(["REDUCE", "COUNT", "0"], Ft.AggregateReducer.Count().ToArgs().ToStrings());
        Assert.Equal(["REDUCE", "SUM", "1", "@f", "AS", "total"], Ft.AggregateReducer.Sum("@f").As("total").ToArgs().ToStrings());
        Assert.Equal(["REDUCE", "FIRST_VALUE", "1", "@f"], Ft.AggregateReducer.FirstValue("@f").ToArgs().ToStrings());
        Assert.Equal(["REDUCE", "FIRST_VALUE", "3", "@f", "BY", "@g"], Ft.AggregateReducer.FirstValue("@f", new Ft.AggregateSortExpression { Expression = "@g" }).ToArgs().ToStrings());
        Assert.Equal(["REDUCE", "FIRST_VALUE", "4", "@f", "BY", "@g", "ASC"], Ft.AggregateReducer.FirstValue("@f", new Ft.AggregateSortExpression { Expression = "@g", Order = SortOrder.Ascending }).ToArgs().ToStrings());
    }

    [Fact]
    public void FtLoad_SharedConstantsApplyToAggregateAndHybrid()
    {
        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*", "LOAD", "*"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { LoadFieldEntries = Ft.LoadAll }));

        CmdAssert.Equal(
            RequestType.FtAggregate,
            ["idx", "*"],
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { LoadFieldEntries = Ft.LoadNone }));

        GlideString[] hybridPrefix = ["idx", "SEARCH", "hello", "VSIM", "@vec", "$qv"];
        Ft.HybridSearchArm searchArm = new() { Query = "hello" };
        Ft.HybridVsimArm vsimArm = new() { Field = "vec", Vector = "$qv" };

        Assert.Equal(
            hybridPrefix.ToStrings(),
            Request.FtHybrid("idx", searchArm, vsimArm, new Ft.HybridOptions { Params = new Dictionary<ValkeyValue, ValkeyValue> { ["qv"] = "x" } }).Args.ToStrings().Take(6));

        Assert.Equal(
            ["LOAD", "*"],
            Request.FtHybrid("idx", searchArm, vsimArm, new Ft.HybridOptions { LoadFields = Ft.LoadAll }).Args.ToStrings().SkipWhile(a => a != "LOAD").Take(2));

        Assert.DoesNotContain(
            "LOAD",
            Request.FtHybrid("idx", searchArm, vsimArm, new Ft.HybridOptions { LoadFields = Ft.LoadNone }).Args.ToStrings());
    }

    [Fact]
    public void FtAggregate_LoadFieldsAndLoadFieldEntriesBothSet_Throws()
    {
        _ = Assert.Throws<ArgumentException>(() =>
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { LoadFields = ["@a"], LoadFieldEntries = [new Ft.LoadField("b")] }));

        _ = Assert.Throws<ArgumentException>(() =>
            Request.FtAggregate("idx", "*", new Ft.AggregateOptions { LoadFields = null, LoadFieldEntries = Ft.LoadAll }));
    }

    [Theory]
    [InlineData(Ft.Language.Arabic, "ARABIC")]
    [InlineData(Ft.Language.Dutch, "DUTCH")]
    [InlineData(Ft.Language.English, "ENGLISH")]
    [InlineData(Ft.Language.French, "FRENCH")]
    [InlineData(Ft.Language.German, "GERMAN")]
    [InlineData(Ft.Language.Indonesian, "INDONESIAN")]
    [InlineData(Ft.Language.Italian, "ITALIAN")]
    [InlineData(Ft.Language.Portuguese, "PORTUGUESE")]
    [InlineData(Ft.Language.Russian, "RUSSIAN")]
    [InlineData(Ft.Language.Spanish, "SPANISH")]
    [InlineData(Ft.Language.Swedish, "SWEDISH")]
    [InlineData(Ft.Language.Turkish, "TURKISH")]
    public void FtLanguage_MapsToTheServerKeyword(Ft.Language language, string keyword) => CmdAssert.Equal(
        RequestType.FtCreate,
        ["idx", "ON", "HASH", "LANGUAGE", keyword, "SCHEMA", "f", "TEXT"],
        Request.FtCreate("idx", [new Ft.CreateTextField("f")], new Ft.CreateOptions { Language = language }));

    [Fact]
    public void FtAggregateWithCursor_DefaultCursorOptions_EmitsBareWithCursor() => CmdAssert.Equal(
        RequestType.FtAggregate,
        ["idx", "*", "WITHCURSOR"],
        Request.FtAggregateWithCursor("idx", "*", new Ft.AggregateOptions(), new Ft.CursorOptions()));

    [Fact]
    public void FtHybridWithCursor_DefaultCursorOptions_EmitsBareWithCursor() => CmdAssert.Equal(
        RequestType.FtHybrid,
        ["idx", "SEARCH", "*", "VSIM", "@vec", "$qv", "WITHCURSOR"],
        Request.FtHybridWithCursor(
            "idx",
            new Ft.HybridSearchArm { Query = "*" },
            new Ft.HybridVsimArm { Field = "vec", Vector = "$qv" },
            new Ft.HybridOptions(),
            new Ft.CursorOptions()));

    [Fact]
    public void FtAggregate_ArrayValuedReducer_RendersValidJsonWithEscapesAndNesting()
    {
        object[] rows =
        [
            new Dictionary<GlideString, object>
            {
                [(GlideString)"values"] = new object[]
                {
                    (GlideString)"say \"hi\"",
                    (GlideString)"back\\slash",
                    (GlideString)"tab\tnew\nline\u0001",
                    new object[] { 1L, (GlideString)"nested" },
                },
            },
        ];

        var row = Request.FtAggregate("idx", "*").Converter(rows)[0];

        using JsonDocument document = JsonDocument.Parse(row["values"].ToString());
        JsonElement array = document.RootElement;
        Assert.Equal(4, array.GetArrayLength());
        Assert.Equal("say \"hi\"", array[0].GetString());
        Assert.Equal("back\\slash", array[1].GetString());
        Assert.Equal("tab\tnew\nline\u0001", array[2].GetString());
        Assert.Equal(2, array[3].GetArrayLength());
        Assert.Equal(1, array[3][0].GetInt64());
        Assert.Equal("nested", array[3][1].GetString());
    }

    [Fact]
    public void FtAggregate_ScalarReplyTypes_AreConvertedToValkeyValues()
    {
        object[] rows =
        [
            new Dictionary<GlideString, object?>
            {
                [(GlideString)"text"] = (GlideString)"abc",
                [(GlideString)"count"] = 7L,
                [(GlideString)"ratio"] = 1.5,
                [(GlideString)"flag"] = true,
                [(GlideString)"missing"] = null,
            }
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value!),
        ];

        var row = Request.FtAggregate("idx", "*").Converter(rows)[0];

        Assert.Equal("abc", row["text"].ToString());
        Assert.Equal(7L, (long)row["count"]);
        Assert.Equal(1.5, (double)row["ratio"]);
        Assert.True((bool)row["flag"]);
    }

    [Fact]
    public void FtAggregate_UnexpectedValueType_Throws()
    {
        object[] rows = [new Dictionary<GlideString, object> { [(GlideString)"bad"] = new object() }];

        _ = Assert.Throws<Errors.RequestException>(() => Request.FtAggregate("idx", "*").Converter(rows));
    }

    [Fact]
    public void FtAggregate_NonMapRows_AreSkipped()
    {
        object[] rows = [(GlideString)"1", new Dictionary<GlideString, object> { [(GlideString)"k"] = (GlideString)"v" }];

        var result = Request.FtAggregate("idx", "*").Converter(rows);

        _ = Assert.Single(result);
        Assert.Equal("v", result[0]["k"].ToString());
    }

    [Fact]
    public void FtAggregateWithCursor_ConvertsRowsAndCursor()
    {
        object[] reply =
        [
            new object[] { new Dictionary<GlideString, object> { [(GlideString)"k"] = (GlideString)"v" } },
            42L,
        ];

        var result = Request.FtAggregateWithCursor("idx", "*", null, new Ft.CursorOptions()).Converter(reply)!;

        Assert.False(result.Cursor.IsFinished);
        _ = Assert.Single(result.Rows);
        Assert.Equal("v", result.Rows[0]["k"].ToString());
    }

    [Fact]
    public void FtCursorRead_ExhaustedCursor_ReturnsFinishedCursor()
    {
        object[] reply = [Array.Empty<object>(), 0L];

        var result = Request.FtCursorRead(new Ft.AggregateCursor("idx", 42), null).Converter(reply)!;

        Assert.True(result.Cursor.IsFinished);
        Assert.Empty(result.Rows);
    }

    [Fact]
    public void FtCursorRead_NotAnArray_Throws() => Assert.Throws<Errors.RequestException>(() => Request.FtCursorRead(new Ft.AggregateCursor("idx", 42), null).Converter((GlideString)"oops"));

    [Fact]
    public void FtCursorRead_WrongLength_Throws()
    {
        object[] reply = [Array.Empty<object>()];

        _ = Assert.Throws<Errors.RequestException>(() => Request.FtCursorRead(new Ft.AggregateCursor("idx", 42), null).Converter(reply));
    }

    [Fact]
    public void FtCursorRead_RowsNotAnArray_Throws()
    {
        object[] reply = [(GlideString)"rows", 1L];

        _ = Assert.Throws<Errors.RequestException>(() => Request.FtCursorRead(new Ft.AggregateCursor("idx", 42), null).Converter(reply));
    }

    [Theory]
    [InlineData("english", Ft.Language.English)]
    [InlineData("SPANISH", Ft.Language.Spanish)]
    [InlineData(null, null)]
    public void FtInfoLocal_ParsesLanguage(string? language, Ft.Language? expected)
    {
        var reply = InfoLocalReply();
        if (language is not null)
        {
            reply[(GlideString)"language"] = (GlideString)language;
        }

        Assert.Equal(expected, Request.FtInfoLocal("idx").Converter(reply).Language);
    }

    [Fact]
    public void FtInfoLocal_UnknownLanguage_Throws()
    {
        var reply = InfoLocalReply();
        reply[(GlideString)"language"] = (GlideString)"klingon";

        _ = Assert.Throws<Errors.RequestException>(() => Request.FtInfoLocal("idx").Converter(reply));
    }

    private static Dictionary<GlideString, object> InfoLocalReply() => new()
    {
        [(GlideString)"index_name"] = (GlideString)"idx",
        [(GlideString)"index_definition"] = new Dictionary<GlideString, object>
        {
            [(GlideString)"key_type"] = (GlideString)"HASH",
            [(GlideString)"prefixes"] = new object[] { (GlideString)"doc:" },
        },
        [(GlideString)"num_docs"] = 0L,
        [(GlideString)"num_records"] = 0L,
        [(GlideString)"total_term_occurrences"] = 0L,
        [(GlideString)"num_terms"] = 0L,
        [(GlideString)"hash_indexing_failures"] = 0L,
        [(GlideString)"backfill_in_progress"] = (GlideString)"0",
        [(GlideString)"backfill_complete_percent"] = (GlideString)"1.0",
        [(GlideString)"mutation_queue_size"] = 0L,
        [(GlideString)"recent_mutations_queue_delay"] = (GlideString)"0 sec",
        [(GlideString)"state"] = (GlideString)"ready",
    };
}
