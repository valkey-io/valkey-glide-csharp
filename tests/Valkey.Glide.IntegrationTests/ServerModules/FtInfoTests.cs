// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;

using static Valkey.Glide.Errors;

namespace Valkey.Glide.IntegrationTests.ServerModules;

/// <summary>
/// Integration tests for <c>FT.INFO</c>:
/// <list type="bullet">
/// <item><see cref="Ft.InfoLocalAsync(BaseClient, ValkeyKey)"/></item>
/// <item><see cref="Ft.InfoLocalAsync(BaseClient, ValkeyKey, Ft.InfoOptions)"/></item>
/// </list>
/// </summary>
/// <seealso href="https://valkey.io/commands/ft.info/">Valkey commands – FT.INFO</seealso>
public class FtInfoTests(TestConfiguration config)
{
    public TestConfiguration Config { get; } = config;

    #region InfoLocalAsync Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_AllProperties(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var prefix = $"{index}:";

        await Ft.CreateAsync(
            client,
            index,
            [
                new Ft.CreateTextField("title"),
                new Ft.CreateTagField("category"),
                new Ft.CreateNumericField("price"),
                new Ft.CreateVectorFieldHnsw
                {
                    Identifier = "vec",
                    Dimensions = 2,
                    DistanceMetric = Ft.DistanceMetric.Euclidean,
                },
            ],
            new Ft.CreateOptions
            {
                Prefixes = [prefix],
                StopWords = ["the", "a"],
            });

        _ = await client.HashSetAsync(
            $"{prefix}1",
            [new("title", "hello world"),
            new("category", "test"),
            new("price", "42"),
            new("vec", (ValkeyValue)new byte[8])]);

        // Wait for indexing to complete
        await FtUtils.WaitForIndexingAsync(client, index);

        var info = await Ft.InfoLocalAsync(client, index);

        Assert.Equal(index, info.IndexName);
        Assert.Equal(Ft.DataType.Hash, info.KeyType);
        Assert.Equal(prefix, Assert.Single(info.Prefixes));

        Assert.Equal(4, info.Attributes.Length);

        if (client is GlideClient)
        {
            Assert.Equal(1L, info.NumDocs);
            Assert.Equal(4L, info.NumRecords);
            Assert.Equal(2L, info.TotalTermOccurrences);
            Assert.Equal(2L, info.NumTerms);
            Assert.Equal(0L, info.HashIndexingFailures);
        }
        else
        {
            // In cluster mode the document may be on another shard.
            Assert.True(info.NumDocs >= 0);
            Assert.True(info.NumRecords >= 0);
            Assert.True(info.TotalTermOccurrences >= 0);
            Assert.True(info.NumTerms >= 0);
            Assert.True(info.HashIndexingFailures >= 0);
        }

        _ = Assert.IsType<bool>(info.BackfillInProgress);
        Assert.InRange(info.BackfillCompletePercent, 0.0, 1.0);
        Assert.True(info.MutationQueueSize >= 0);
        Assert.True(info.RecentMutationsQueueDelay >= TimeSpan.Zero);
        _ = Assert.IsType<Ft.InfoState>(info.State);

        Assert.Equal((ValkeyValue)",.<>{}[]\"':;!@#$%^&*()-+=~/\\|?", info.Punctuation);
        Assert.Equal(new ValkeyValue[] { "the", "a" }, info.StopWords);
        Assert.True(info.WithOffsets!);
        Assert.Equal(4L, info.MinStemSize);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_TextFieldAttributes(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var prefix = $"{index}:";
        var field = new Ft.CreateTextField("$.title", "title") { NoStem = true, WithSuffixTrie = false };
        await Ft.CreateAsync(client, index, field, new Ft.CreateOptions { Prefixes = [prefix] });

        var info = await Ft.InfoLocalAsync(client, index);
        var attr = Assert.IsType<Ft.InfoTextField>(Assert.Single(info.Attributes));

        Assert.Equal("$.title", attr.Identifier);
        Assert.Equal("title", attr.Attribute);

        Assert.True(attr.UserIndexedMemory >= 0);
        Assert.True(attr.NoStem);
        Assert.False(attr.WithSuffixTrie);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_TagFieldAttributes(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var prefix = $"{index}:";
        var field = new Ft.CreateTagField("category") { Separator = '|', CaseSensitive = true };
        await Ft.CreateAsync(client, index, field, new Ft.CreateOptions { Prefixes = [prefix] });

        var info = await Ft.InfoLocalAsync(client, index);
        var attr = Assert.IsType<Ft.InfoTagField>(Assert.Single(info.Attributes));

        Assert.Equal("category", attr.Identifier);
        Assert.Equal("category", attr.Attribute);
        Assert.True(attr.UserIndexedMemory >= 0);

        Assert.Equal('|', attr.Separator);
        Assert.True(attr.CaseSensitive);
        Assert.Equal(0L, attr.Size);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_NumericFieldAttributes(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var prefix = $"{index}:";
        var field = new Ft.CreateNumericField("price");
        await Ft.CreateAsync(client, index, field, new Ft.CreateOptions { Prefixes = [prefix] });

        var info = await Ft.InfoLocalAsync(client, index);
        var attr = Assert.IsType<Ft.InfoNumericField>(Assert.Single(info.Attributes));

        Assert.Equal("price", attr.Identifier);
        Assert.Equal("price", attr.Attribute);
        Assert.True(attr.UserIndexedMemory >= 0);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_VectorFieldFlatAttributes(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var prefix = $"{index}:";
        var field = new Ft.CreateVectorFieldFlat
        {
            Identifier = "embedding",
            Dimensions = 128,
            DistanceMetric = Ft.DistanceMetric.Cosine,
        };
        await Ft.CreateAsync(client, index, field, new Ft.CreateOptions { Prefixes = [prefix] });

        var info = await Ft.InfoLocalAsync(client, index);
        var attr = Assert.IsType<Ft.InfoVectorFieldFlat>(Assert.Single(info.Attributes));

        Assert.Equal("embedding", attr.Identifier);
        Assert.Equal("embedding", attr.Attribute);
        Assert.True(attr.UserIndexedMemory >= 0);

        Assert.Equal(128L, attr.Dimensions);
        Assert.Equal(Ft.DistanceMetric.Cosine, attr.DistanceMetric);
        Assert.True(attr.Capacity >= 0);
        Assert.Equal(0L, attr.Size);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_VectorFieldHnswAttributes(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var prefix = $"{index}:";
        var field = new Ft.CreateVectorFieldHnsw
        {
            Identifier = "vec",
            Dimensions = 64,
            DistanceMetric = Ft.DistanceMetric.Euclidean,
            NumberOfEdges = 16,
            VectorsExaminedOnConstruction = 200,
            VectorsExaminedOnRuntime = 10,
        };
        await Ft.CreateAsync(client, index, field, new Ft.CreateOptions { Prefixes = [prefix] });

        var info = await Ft.InfoLocalAsync(client, index);
        var attr = Assert.IsType<Ft.InfoVectorFieldHnsw>(Assert.Single(info.Attributes));

        Assert.Equal("vec", attr.Identifier);
        Assert.Equal("vec", attr.Attribute);
        Assert.True(attr.UserIndexedMemory >= 0);

        Assert.Equal(64L, attr.Dimensions);
        Assert.Equal(Ft.DistanceMetric.Euclidean, attr.DistanceMetric);
        Assert.True(attr.Capacity >= 0);
        Assert.Equal(0L, attr.Size);
        Assert.Equal(16L, attr.M);
        Assert.Equal(200L, attr.EfConstruction);
        Assert.Equal(10L, attr.EfRuntime);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_MultipleFieldTypes_ReturnsCorrectSubclasses(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        Ft.CreateField[] schema =
        [
            new Ft.CreateTextField("title"),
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

        var info = await Ft.InfoLocalAsync(client, index);
        Assert.Equal(4, info.Attributes.Length);
        Assert.Contains(info.Attributes, a => a is Ft.InfoTextField);
        Assert.Contains(info.Attributes, a => a is Ft.InfoTagField);
        Assert.Contains(info.Attributes, a => a is Ft.InfoNumericField);
        Assert.Contains(info.Attributes, a => a is Ft.InfoVectorFieldFlat);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_JsonIndex_ReturnsJsonKeyType(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        await ModuleUtils.SkipIfJsonModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var field = new Ft.CreateTextField("$.title", "title");
        var options = new Ft.CreateOptions { DataType = Ft.DataType.Json };
        await Ft.CreateAsync(client, index, field, options);

        var info = await Ft.InfoLocalAsync(client, index);
        Assert.Equal(Ft.DataType.Json, info.KeyType);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_NoStopWords(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var field = new Ft.CreateTextField("title");
        var options = new Ft.CreateOptions { StopWords = Ft.CreateOptions.NoStopWords };
        await Ft.CreateAsync(client, index, field, options);

        var info = await Ft.InfoLocalAsync(client, index);
        Assert.Empty(info.StopWords!);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_NoOffsets(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);

        var index = Guid.NewGuid().ToString();
        var field = new Ft.CreateTextField("title");
        var options = new Ft.CreateOptions { NoOffsets = true };
        await Ft.CreateAsync(client, index, field, options);

        var info = await Ft.InfoLocalAsync(client, index);
        Assert.False(info.WithOffsets);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task InfoLocalAsync_NonExistentIndex_Throws(BaseClient client)
        => await Assert.ThrowsAsync<RequestException>(()
            => Ft.InfoLocalAsync(client, Guid.NewGuid().ToString()));

    #endregion
    #region Search 1.3 Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Create_ScoreFieldInIndexDefinition_ReportedOnlyWhenCompatibilityLevelAllows(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        bool emulates13 = await ModuleUtils.IsSearchEmulateRelease13Async(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateTextField("title"),
            new Ft.CreateOptions { Prefixes = [$"{index}:"], ScoreField = "boost" });

        var info = await Ft.InfoLocalAsync(client, index);

        if (emulates13)
        {
            Assert.Equal((ValkeyValue)"boost", info.ScoreField);
            _ = Assert.NotNull(info.DefaultScore);
        }
        else
        {
            Assert.True(info.ScoreField.IsNull);
            Assert.Null(info.DefaultScore);
        }
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Create_NoScoreField_ReportsEmptyStringWhenCompatibilityLevelAllows(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        bool emulates13 = await ModuleUtils.IsSearchEmulateRelease13Async(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateTextField("title"),
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        var info = await Ft.InfoLocalAsync(client, index);

        if (emulates13)
        {
            Assert.Equal(ValkeyValue.EmptyString, info.ScoreField);
        }
        else
        {
            Assert.True(info.ScoreField.IsNull);
        }
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Create_Score_DefaultScoreReportedOnlyWhenCompatibilityLevelAllows(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        bool emulates13 = await ModuleUtils.IsSearchEmulateRelease13Async(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateTextField("title"),
            new Ft.CreateOptions { Prefixes = [$"{index}:"], Score = 0.5 });

        var info = await Ft.InfoLocalAsync(client, index);

        if (emulates13)
        {
            Assert.Equal(0.5, info.DefaultScore);
        }
        else
        {
            Assert.Null(info.DefaultScore);
        }
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Info_ReportsCreateOptionsAndFieldFlags(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [
                new Ft.CreateTextField("title") { Sortable = true },
                new Ft.CreateTextField("body"),
                new Ft.CreateNumericField("price") { Sortable = true },
            ],
            new Ft.CreateOptions { Prefixes = [$"{index}:"], Filter = "@price > 0", Language = Ft.Language.English });

        var info = await Ft.InfoLocalAsync(client, index);

        Assert.Equal((ValkeyValue)"@price > 0", info.Filter);
        Assert.Equal(Ft.Language.English, info.Language);
        Assert.Equal(0, info.FilterRejectedKeys);

        var title = Assert.IsType<Ft.InfoTextField>(info.Attributes.Single(a => a.Attribute == "title"));
        var body = Assert.IsType<Ft.InfoTextField>(info.Attributes.Single(a => a.Attribute == "body"));
        var price = Assert.IsType<Ft.InfoNumericField>(info.Attributes.Single(a => a.Attribute == "price"));
        Assert.True(title.Sortable);
        Assert.False(body.Sortable);
        Assert.True(price.Sortable);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Info_VectorField_ReportsVectorType(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        foreach (Ft.VectorType type in Enum.GetValues<Ft.VectorType>())
        {
            var index = FtUtils.NewIndexName();
            await Ft.CreateAsync(
                client,
                index,
                new Ft.CreateVectorFieldFlat { Identifier = $"vec_{type}", Dimensions = 2, DistanceMetric = Ft.DistanceMetric.Euclidean, Type = type },
                new Ft.CreateOptions { Prefixes = [$"{index}:"] });

            var info = await Ft.InfoLocalAsync(client, index);

            var vector = Assert.IsType<Ft.InfoVectorFieldFlat>(Assert.Single(info.Attributes));
            Assert.Equal(type, vector.Type);
        }
    }

    #endregion
}
