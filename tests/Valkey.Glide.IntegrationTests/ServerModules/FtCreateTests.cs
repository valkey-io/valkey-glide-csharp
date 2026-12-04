// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;

using static Valkey.Glide.Errors;

namespace Valkey.Glide.IntegrationTests.ServerModules;

/// <summary>
/// Integration tests for:
/// <list type="bullet">
/// <item><see cref="Ft.CreateAsync(BaseClient, ValkeyKey, Ft.CreateField)"/></item>
/// <item><see cref="Ft.CreateAsync(BaseClient, ValkeyKey, Ft.CreateField, Ft.CreateOptions)"/></item>
/// <item><see cref="Ft.CreateAsync(BaseClient, ValkeyKey, IEnumerable{Ft.CreateField})"/></item>
/// <item><see cref="Ft.CreateAsync(BaseClient, ValkeyKey, IEnumerable{Ft.CreateField}, Ft.CreateOptions)"/></item>
/// </list>
/// </summary>
/// <seealso href="https://valkey.io/commands/ft.create/">Valkey commands – FT.CREATE</seealso>
public class FtCreateTests(TestConfiguration config)
{
    public TestConfiguration Config { get; } = config;

    #region Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task CreateAsync_TextField_Succeeds(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var field = new Ft.CreateTextField("title");
        await Ft.CreateAsync(client, index, field);

        Assert.Contains(index, await Ft.ListAsync(client));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task CreateAsync_TagField_Succeeds(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var field = new Ft.CreateTagField("category");
        await Ft.CreateAsync(client, index, field);

        Assert.Contains(index, await Ft.ListAsync(client));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task CreateAsync_NumericField_Succeeds(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var field = new Ft.CreateNumericField("price");
        await Ft.CreateAsync(client, index, field);

        Assert.Contains(index, await Ft.ListAsync(client));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task CreateAsync_VectorFieldFlat_Succeeds(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var field = new Ft.CreateVectorFieldFlat
        {
            Identifier = "embedding",
            Dimensions = 128,
            DistanceMetric = Ft.DistanceMetric.Cosine,
        };
        await Ft.CreateAsync(client, index, field);

        Assert.Contains(index, await Ft.ListAsync(client));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task CreateAsync_VectorFieldHnsw_Succeeds(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var field = new Ft.CreateVectorFieldHnsw
        {
            Identifier = "embedding",
            Dimensions = 64,
            DistanceMetric = Ft.DistanceMetric.Euclidean,
        };
        await Ft.CreateAsync(client, index, field);

        Assert.Contains(index, await Ft.ListAsync(client));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task CreateAsync_MultipleFieldTypes_Succeeds(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        Ft.CreateField[] schema =
        [
            new Ft.CreateTextField("title", "t"),
            new Ft.CreateTagField("category"),
            new Ft.CreateNumericField("price"),
            new Ft.CreateVectorFieldFlat
            {
                Identifier = "vec",
                Dimensions = 32,
                DistanceMetric = Ft.DistanceMetric.InnerProduct,
            },
        ];
        await Ft.CreateAsync(client, index, schema);

        Assert.Contains(index, await Ft.ListAsync(client));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task CreateAsync_DuplicateIndex_Throws(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        await Ft.CreateAsync(client, index, new Ft.CreateTextField("title"));

        _ = await Assert.ThrowsAsync<RequestException>(
            () => Ft.CreateAsync(client, index, new Ft.CreateTextField("title")));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Create_Float16VectorField_SupportsKnnQuery(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateVectorFieldFlat { Identifier = "half_vec", Dimensions = 2, DistanceMetric = Ft.DistanceMetric.Euclidean, Type = Ft.VectorType.Float16 },
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        _ = await client.HashSetAsync($"{index}:near", [new("half_vec", FtUtils.PackHalfVector(1f, 1f))]);
        _ = await client.HashSetAsync($"{index}:far", [new("half_vec", FtUtils.PackHalfVector(100f, 100f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(
            client,
            index,
            "*=>[KNN 1 @half_vec $blob]",
            new Ft.SearchOptions { Params = new Dictionary<ValkeyValue, ValkeyValue> { [(ValkeyValue)"blob"] = (ValkeyValue)FtUtils.PackHalfVector(1f, 1f) } });

        Assert.Equal(1, result.TotalResults);
        Assert.Equal($"{index}:near", result.Documents[0].Key.ToString());
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Create_BFloat16VectorField_SupportsKnnQuery(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateVectorFieldFlat { Identifier = "bf16_vec", Dimensions = 2, DistanceMetric = Ft.DistanceMetric.Euclidean, Type = Ft.VectorType.BFloat16 },
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        _ = await client.HashSetAsync($"{index}:near", [new("bf16_vec", FtUtils.PackBFloat16Vector(1f, 1f))]);
        _ = await client.HashSetAsync($"{index}:far", [new("bf16_vec", FtUtils.PackBFloat16Vector(100f, 100f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(
            client,
            index,
            "*=>[KNN 1 @bf16_vec $blob]",
            new Ft.SearchOptions { Params = new Dictionary<ValkeyValue, ValkeyValue> { [(ValkeyValue)"blob"] = (ValkeyValue)FtUtils.PackBFloat16Vector(1f, 1f) } });

        Assert.Equal(1, result.TotalResults);
        Assert.Equal($"{index}:near", result.Documents[0].Key.ToString());
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Create_WithFilterOption_ExcludesNonMatchingDocuments(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateTextField("title"), new Ft.CreateNumericField("price")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"], Filter = "@price > 0" });

        _ = await client.HashSetAsync($"{index}:included", [new("title", "hello"), new("price", "10")]);
        _ = await client.HashSetAsync($"{index}:excluded", [new("title", "hello"), new("price", "-5")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var result = await Ft.SearchAsync(client, index, "*");

        Assert.Equal(1, result.TotalResults);
        Assert.Equal($"{index}:included", result.Documents[0].Key.ToString());
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Create_ScoreFieldAffectsRanking_MultipliesIntoRelevanceScore(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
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
