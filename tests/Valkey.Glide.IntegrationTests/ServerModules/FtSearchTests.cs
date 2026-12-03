// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;

namespace Valkey.Glide.IntegrationTests.ServerModules;

/// <summary>
/// Integration tests for <c>FT.SEARCH</c>:
/// <list type="bullet">
/// <item><see cref="Ft.SearchAsync(BaseClient, ValkeyKey, ValkeyValue)"/></item>
/// <item><see cref="Ft.SearchAsync(BaseClient, ValkeyKey, ValkeyValue, Ft.SearchOptions)"/></item>
/// </list>
/// </summary>
/// <seealso href="https://valkey.io/commands/ft.search/">Valkey commands – FT.SEARCH</seealso>
public class FtSearchTests(TestConfiguration config)
{
    public TestConfiguration Config { get; } = config;

    #region Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SearchAsync_MatchAll_ReturnsAllDocuments(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, string[] keys) = await FtUtils.CreateSearchIndexAsync(client);

        // Sort by price ascending for deterministic order: 10, 25, 50
        Ft.SearchResult result = await Ft.SearchAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.SearchOptions
            {
                SortBy = new Ft.SearchSortBy { Field = "price", Order = SortOrder.Ascending },
            });

        Assert.Equal(3, result.TotalResults);
        Assert.Equal(3, result.Documents.Length);

        var expected = new[]
        {
            new {
                Key = (ValkeyKey)keys[0],
                Fields = (IDictionary<ValkeyValue, ValkeyValue>)new Dictionary<ValkeyValue, ValkeyValue> {
                    ["title"] = "Alpha Widget",
                    ["price"] = "10",
                    ["category"] = "electronics" } },
            new {
                Key = (ValkeyKey)keys[1],
                Fields = (IDictionary<ValkeyValue, ValkeyValue>)new Dictionary<ValkeyValue, ValkeyValue> {
                    ["title"] = "Beta Gadget",
                    ["price"] = "25",
                    ["category"] = "electronics" } },
            new {
                Key = (ValkeyKey)keys[2],
                Fields = (IDictionary<ValkeyValue, ValkeyValue>)new Dictionary<ValkeyValue, ValkeyValue> {
                    ["title"] = "Gamma Tool",
                    ["price"] = "50",
                    ["category"] = "hardware" } },
        };
        Assert.Equal(expected.Select(e => e.Key), result.Documents.Select(d => d.Key));
        Assert.Equal(expected.Select(e => e.Fields), result.Documents.Select(d => d.Fields));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SearchAsync_TextQuery_ReturnsMatchingDocuments(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateSearchIndexAsync(client);

        Ft.SearchResult result = await Ft.SearchAsync(client, index, "@title:Alpha");
        Assert.Equal(1, result.TotalResults);
        Assert.Equal(
            new Dictionary<ValkeyValue, ValkeyValue>
            {
                ["title"] = "Alpha Widget",
                ["price"] = "10",
                ["category"] = "electronics"
            },
            result.Documents[0].Fields);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SearchAsync_WithLimit_ReturnsPaginatedResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateSearchIndexAsync(client);

        Ft.SearchResult result = await Ft.SearchAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.SearchOptions
            {
                Limit = new Ft.SearchLimit { Offset = 0, Count = 2 },
            });

        // TotalResults reflects the full match count, not the page size
        Assert.Equal(3, result.TotalResults);
        Assert.Equal(2, result.Documents.Length);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SearchAsync_WithSortBy_ReturnsSortedResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateSearchIndexAsync(client);

        Ft.SearchResult result = await Ft.SearchAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.SearchOptions
            {
                SortBy = new Ft.SearchSortBy
                {
                    Field = "price",
                    Order = SortOrder.Ascending,
                },
            });

        Assert.Equal(3, result.TotalResults);
        Dictionary<ValkeyValue, ValkeyValue>[] expected =
        [
            new() { ["title"] = "Alpha Widget", ["price"] = "10", ["category"] = "electronics" },
            new() { ["title"] = "Beta Gadget", ["price"] = "25", ["category"] = "electronics" },
            new() { ["title"] = "Gamma Tool", ["price"] = "50", ["category"] = "hardware" },
        ];
        Assert.Equal(expected, result.Documents.Select(d => d.Fields));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SearchAsync_WithReturnFields_ReturnsOnlySpecifiedFields(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateSearchIndexAsync(client);

        Ft.SearchResult result = await Ft.SearchAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.SearchOptions
            {
                Return = ["title", "price"],
            });

        Assert.Equal(3, result.TotalResults);

        HashSet<ValkeyValue> expected = ["title", "price"];
        foreach (Ft.SearchDocument doc in result.Documents)
        {
            Assert.Equal(expected, [.. doc.Fields.Keys]);
        }
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SearchAsync_WithNumericFilter_ReturnsFilteredResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateSearchIndexAsync(client);

        Ft.SearchResult result = await Ft.SearchAsync(client, index, "@price:[20 +inf]");

        Assert.Equal(2, result.TotalResults);
        Assert.Equal(2, result.Documents.Length);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SearchAsync_SearchDocumentFieldAccess_FieldsAreAccessible(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, string[] keys) = await FtUtils.CreateSearchIndexAsync(client);

        Ft.SearchResult result = await Ft.SearchAsync(client, index, "@title:Alpha");
        Assert.Equal(1, result.TotalResults);

        Ft.SearchDocument doc = Assert.Single(result.Documents);
        Assert.Equal(keys[0], doc.Key);
        Assert.Equal(
            new Dictionary<ValkeyValue, ValkeyValue>
            {
                ["title"] = "Alpha Widget",
                ["price"] = "10",
                ["category"] = "electronics"
            },
            doc.Fields);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SearchAsync_TotalResults_ReflectsFullMatchCount(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateSearchIndexAsync(client);

        Ft.SearchResult result = await Ft.SearchAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.SearchOptions
            {
                Limit = new Ft.SearchLimit { Offset = 0, Count = 1 },
            });

        Assert.Equal(3, result.TotalResults);
        _ = Assert.Single(result.Documents);
    }

    #endregion
    #region Search 1.3 Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InKeys_RestrictsSearchToGivenKeys(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateBasicIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "hello")]);
        _ = await client.HashSetAsync($"{index}:doc2", [new("title", "hello")]);
        _ = await client.HashSetAsync($"{index}:doc3", [new("title", "hello")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var unrestricted = await Ft.SearchAsync(client, index, "hello");
        Assert.Equal(3, unrestricted.TotalResults);

        var restricted = await Ft.SearchAsync(
            client, index, "hello", new Ft.SearchOptions { InKeys = [$"{index}:doc1", $"{index}:doc2"] });
        Assert.Equal(2, restricted.TotalResults);
        Assert.Equal(
            new HashSet<string> { $"{index}:doc1", $"{index}:doc2" },
            [.. restricted.Documents.Select(d => d.Key.ToString())]);

        var empty = await Ft.SearchAsync(client, index, "hello", new Ft.SearchOptions { InKeys = [] });
        Assert.Equal(0, empty.TotalResults);
        Assert.Empty(empty.Documents);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task BareWildcard_MatchesEveryDocument(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateBasicIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "hello")]);
        _ = await client.HashSetAsync($"{index}:doc2", [new("title", "goodbye")]);
        _ = await client.HashSetAsync($"{index}:doc3", [new("title", "anything")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(client, index, "*");

        Assert.Equal(3, result.TotalResults);
        Assert.Equal(
            new HashSet<string> { $"{index}:doc1", $"{index}:doc2", $"{index}:doc3" },
            [.. result.Documents.Select(d => d.Key.ToString())]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Search_VectorRange_RestrictsToRadiusAndYieldsDistance(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateVectorFieldFlat { Identifier = "vec", Dimensions = 1, DistanceMetric = Ft.DistanceMetric.Euclidean },
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        _ = await client.HashSetAsync($"{index}:origin", [new("vec", FtUtils.PackVector(0f))]);
        _ = await client.HashSetAsync($"{index}:near", [new("vec", FtUtils.PackVector(1f))]);
        _ = await client.HashSetAsync($"{index}:far", [new("vec", FtUtils.PackVector(4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(
            client,
            index,
            "@vec:[VECTOR_RANGE 1.5 $blob]=>{$YIELD_DISTANCE_AS: dist}",
            new Ft.SearchOptions { Params = new Dictionary<ValkeyValue, ValkeyValue> { [(ValkeyValue)"blob"] = (ValkeyValue)FtUtils.PackVector(0f) } });

        Assert.Equal(2, result.TotalResults);
        Assert.Equal(
            new HashSet<string> { $"{index}:origin", $"{index}:near" },
            [.. result.Documents.Select(d => d.Key.ToString())]);
        var originDoc = result.Documents.Single(d => d.Key.ToString() == $"{index}:origin");
        Assert.Equal((ValkeyValue)"0", originDoc.Fields[(ValkeyValue)"dist"]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Search_WithScores_RanksMatchingDocumentAboveNonMatching(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateBasicIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:strong", [new("title", "hello hello hello world")]);
        _ = await client.HashSetAsync($"{index}:weak", [new("title", "hello")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(
            client,
            index,
            "hello",
            new Ft.SearchOptions { WithScores = true });

        Assert.Equal(2, result.TotalResults);
        Assert.All(result.Documents, d => Assert.NotNull(d.Score));
        double strongScore = result.Documents.Single(d => d.Key.ToString() == $"{index}:strong").Score!.Value;
        double weakScore = result.Documents.Single(d => d.Key.ToString() == $"{index}:weak").Score!.Value;
        Assert.True(strongScore > weakScore, $"expected strong ({strongScore}) > weak ({weakScore})");
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Search_WithScoresAndWithSortKeys_ReturnsThreeTupleShape(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateTextField("title"), new Ft.CreateNumericField("price")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        _ = await client.HashSetAsync($"{index}:cheap", [new("title", "hello"), new("price", "10")]);
        _ = await client.HashSetAsync($"{index}:pricey", [new("title", "hello"), new("price", "20")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(
            client,
            index,
            "*",
            new Ft.SearchOptions
            {
                WithScores = true,
                SortBy = new Ft.SearchSortBy { Field = "price", Order = SortOrder.Ascending, WithSortKeys = true },
            });

        Assert.Equal(2, result.TotalResults);
        Assert.All(
            result.Documents,
            d =>
            {
                _ = Assert.NotNull(d.Score);
                Assert.False(d.SortKey.IsNull);
                Assert.True(d.Fields.ContainsKey((ValkeyValue)"title"));
            });

        var cheapDoc = result.Documents.Single(d => d.Key.ToString() == $"{index}:cheap");
        var priceyDoc = result.Documents.Single(d => d.Key.ToString() == $"{index}:pricey");
        Assert.Equal((ValkeyValue)"#10", cheapDoc.SortKey);
        Assert.Equal((ValkeyValue)"#20", priceyDoc.SortKey);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Search_WithSortKeysAndNoContent_ReturnsEveryKeyWithoutSortKeys(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateNumericField("price")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        for (int i = 1; i <= 4; i++)
        {
            _ = await client.HashSetAsync($"{index}:{i}", [new("price", $"{i * 10}")]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        try
        {
            var result = await Ft.SearchAsync(
                client,
                index,
                "*",
                new Ft.SearchOptions
                {
                    Return = Ft.SearchOptions.NoContent,
                    SortBy = new Ft.SearchSortBy { Field = "price", Order = SortOrder.Ascending, WithSortKeys = true },
                });

            Assert.Equal(4, result.TotalResults);
            Assert.All(result.Documents, d => Assert.True(d.SortKey.IsNull));
            Assert.Equal(
                Enumerable.Range(1, 4).Select(i => $"{index}:{i}").Order(),
                result.Documents.Select(d => d.Key.ToString()).Order());
        }
        finally
        {
            await Ft.DropIndexAsync(client, index);
        }
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Search_LimitCountZero_ReturnsTotalOnly(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateBasicIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "hello")]);
        _ = await client.HashSetAsync($"{index}:doc2", [new("title", "hello")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(client, index, "*", new Ft.SearchOptions { Limit = new Ft.SearchLimit { Count = 0 } });

        Assert.Equal(2, result.TotalResults);
        Assert.Empty(result.Documents);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Create_ScoreFieldAffectsRanking_MultipliesIntoRelevanceScore(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateTextField("title"), new Ft.CreateNumericField("boost")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"], ScoreField = "boost" });

        _ = await client.HashSetAsync($"{index}:boosted", [new("title", "hello"), new("boost", "100")]);
        _ = await client.HashSetAsync($"{index}:plain", [new("title", "hello"), new("boost", "1")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(client, index, "hello", new Ft.SearchOptions { WithScores = true });

        Assert.Equal(2, result.TotalResults);
        double boostedScore = result.Documents.Single(d => d.Key.ToString() == $"{index}:boosted").Score!.Value;
        double plainScore = result.Documents.Single(d => d.Key.ToString() == $"{index}:plain").Score!.Value;
        Assert.True(boostedScore > plainScore, $"expected boosted ({boostedScore}) > plain ({plainScore})");
    }

    #endregion
}
