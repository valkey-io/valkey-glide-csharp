// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;
using Valkey.Glide.TestUtils;

namespace Valkey.Glide.IntegrationTests.ServerModules;

/// <summary>
/// Integration tests for <c>FT.AGGREGATE</c>:
/// <list type="bullet">
/// <item><see cref="Ft.AggregateAsync(BaseClient, ValkeyKey, ValkeyValue)"/></item>
/// <item><see cref="Ft.AggregateAsync(BaseClient, ValkeyKey, ValkeyValue, Ft.AggregateOptions)"/></item>
/// </list>
/// </summary>
/// <seealso href="https://valkey.io/commands/ft.aggregate/">Valkey commands – FT.AGGREGATE</seealso>
public class FtAggregateTests(TestConfiguration config)
{
    public TestConfiguration Config { get; } = config;

    #region Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task AggregateAsync_MatchAll_ReturnsRows(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateAggregateIndexAsync(client);

        Assert.Equal(5, (await Ft.AggregateAsync(client, index, "@price:[-inf +inf]")).Length);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task AggregateAsync_GroupByWithCountReducer_ReturnsGroupedResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateAggregateIndexAsync(client);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.AggregateOptions
            {
                LoadFields = ["@category"],
                Clauses =
                [
                    new Ft.AggregateGroupBy
                    {
                        Fields = ["@category"],
                        Reducers =
                        [
                            new Ft.AggregateReducer
                            {
                                Function = Ft.ReducerFunction.Count,
                                Name = "count",
                            },
                        ],
                    },
                    new Ft.AggregateSortBy
                    {
                        Expressions =
                        [
                            new Ft.AggregateSortExpression
                            {
                                Expression = "@category",
                                Order = SortOrder.Ascending,
                            },
                        ],
                    },
                ],
            });

        Dictionary<ValkeyValue, ValkeyValue>[] expected =
        [
            new() { ["category"] = "electronics", ["count"] = "3" },
            new() { ["category"] = "hardware", ["count"] = "2" },
        ];
        Assert.Equal(expected, rows);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task AggregateAsync_SortByPrice_ReturnsSortedResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateAggregateIndexAsync(client);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.AggregateOptions
            {
                LoadFields = ["@price"],
                Clauses =
                [
                    new Ft.AggregateSortBy
                    {
                        Expressions =
                        [
                            new Ft.AggregateSortExpression
                            {
                                Expression = "@price",
                                Order = SortOrder.Ascending,
                            },
                        ],
                    },
                ],
            });

        Dictionary<ValkeyValue, ValkeyValue>[] expected =
        [
            new() { ["price"] = "10" },
            new() { ["price"] = "15" },
            new() { ["price"] = "25" },
            new() { ["price"] = "30" },
            new() { ["price"] = "50" },
        ];
        Assert.Equal(expected, rows);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task AggregateAsync_FilterByExpression_ReturnsFilteredResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateAggregateIndexAsync(client);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.AggregateOptions
            {
                LoadFields = ["@price"],
                Clauses =
                [
                    new Ft.AggregateFilter("@price > 20"),
                    new Ft.AggregateSortBy
                    {
                        Expressions = [new Ft.AggregateSortExpression { Expression = "@price", Order = SortOrder.Ascending }],
                    },
                ],
            });

        Dictionary<ValkeyValue, ValkeyValue>[] expected =
        [
            new() { ["price"] = "25" },
            new() { ["price"] = "30" },
            new() { ["price"] = "50" },
        ];
        Assert.Equal(expected, rows);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task AggregateAsync_ApplyTransformation_ReturnsTransformedResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateAggregateIndexAsync(client);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.AggregateOptions
            {
                LoadFields = ["@price"],
                Clauses =
                [
                    new Ft.AggregateApply
                    {
                        Expression = "@price * 2",
                        Name = "double_price",
                    },
                    new Ft.AggregateSortBy
                    {
                        Expressions = [new Ft.AggregateSortExpression { Expression = "@price", Order = SortOrder.Ascending }],
                    },
                ],
            });

        Dictionary<ValkeyValue, ValkeyValue>[] expected =
        [
            new() { ["price"] = "10", ["double_price"] = "20" },
            new() { ["price"] = "15", ["double_price"] = "30" },
            new() { ["price"] = "25", ["double_price"] = "50" },
            new() { ["price"] = "30", ["double_price"] = "60" },
            new() { ["price"] = "50", ["double_price"] = "100" },
        ];
        Assert.Equal(expected, rows);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task AggregateAsync_WithLimit_ReturnsLimitedResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateAggregateIndexAsync(client);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.AggregateOptions
            {
                LoadFields = ["@price"],
                Clauses =
                [
                    new Ft.AggregateSortBy
                    {
                        Expressions = [new Ft.AggregateSortExpression { Expression = "@price", Order = SortOrder.Ascending }],
                    },
                    new Ft.AggregateLimit { Offset = 0, Count = 2 },
                ],
            });

        Dictionary<ValkeyValue, ValkeyValue>[] expected =
        [
            new() { ["price"] = "10" },
            new() { ["price"] = "15" },
        ];
        Assert.Equal(expected, rows);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task AggregateAsync_PipelineGroupBySortByLimit_ReturnsOrderedLimitedGroups(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateAggregateIndexAsync(client);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "@price:[-inf +inf]",
            new Ft.AggregateOptions
            {
                LoadFields = ["@category"],
                Clauses =
                [
                    new Ft.AggregateGroupBy
                    {
                        Fields = ["@category"],
                        Reducers =
                        [
                            new Ft.AggregateReducer
                            {
                                Function = Ft.ReducerFunction.Count,
                                Name = "count",
                            },
                        ],
                    },
                    new Ft.AggregateSortBy
                    {
                        Expressions =
                        [
                            new Ft.AggregateSortExpression
                            {
                                Expression = "@count",
                                Order = SortOrder.Descending,
                            },
                        ],
                    },
                    new Ft.AggregateLimit { Offset = 0, Count = 1 },
                ],
            });

        Dictionary<ValkeyValue, ValkeyValue>[] expected =
        [
            new() { ["category"] = "electronics", ["count"] = "3" },
        ];
        Assert.Equal(expected, rows);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_GroupByZero_AutoLoadsReferencedFieldWithNoExplicitLoad(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateTextField("title"), new Ft.CreateNumericField("price")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "a"), new("price", "10")]);
        _ = await client.HashSetAsync($"{index}:doc2", [new("title", "b"), new("price", "30")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "*",
            new Ft.AggregateOptions
            {
                Clauses =
                [
                    new Ft.AggregateGroupBy
                    {
                        Fields = [],
                        Reducers = [new Ft.AggregateReducer { Function = Ft.ReducerFunction.Sum, Expressions = ["@price"], Name = "total" }],
                    },
                ],
            });

        _ = Assert.Single(rows);
        Assert.Equal((ValkeyValue)"40", rows[0][(ValkeyValue)"total"]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_ToListReducer_ReturnsExactDedupedValueSet(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateTagField("category"), new Ft.CreateNumericField("price")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        _ = await client.HashSetAsync($"{index}:doc1", [new("category", "a"), new("price", "10")]);
        _ = await client.HashSetAsync($"{index}:doc2", [new("category", "a"), new("price", "30")]);
        _ = await client.HashSetAsync($"{index}:doc3", [new("category", "a"), new("price", "10")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "*",
            new Ft.AggregateOptions
            {
                Clauses =
                [
                    new Ft.AggregateGroupBy
                    {
                        Fields = ["@category"],
                        Reducers = [Ft.AggregateReducer.ToList("@price").As("prices")],
                    },
                ],
            });

        _ = Assert.Single(rows);
        var pricesJson = rows[0][(ValkeyValue)"prices"].ToString();
        var prices = System.Text.Json.JsonSerializer.Deserialize<string[]>(pricesJson!)!;
        Assert.Equal(new HashSet<string> { "10", "30" }, [.. prices]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task AggregateAsync_ToListReducerWithCursor_ReturnsArray(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        (string index, _, _) = await FtUtils.CreateSearchIndexAsync(client);

        var page = await Ft.AggregateAsync(
            client,
            index,
            "@category:{electronics}",
            new Ft.AggregateOptions
            {
                Clauses =
                [
                    new Ft.AggregateGroupBy
                    {
                        Fields = ["@category"],
                        Reducers = [Ft.AggregateReducer.ToList("@price").As("prices")],
                    },
                ],
            },
            new Ft.CursorOptions());

        Assert.Equal(new HashSet<string> { "10", "25" }, Assert.Single(page.Rows)["prices"]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_RandomSampleReducer_ReturnsValuesDrawnFromGroup(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateTagField("category"), new Ft.CreateNumericField("price")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        HashSet<string> seededPrices = ["10", "20", "30", "40", "50"];
        int i = 0;
        foreach (var price in seededPrices)
        {
            _ = await client.HashSetAsync($"{index}:doc{i++}", [new("category", "a"), new("price", price)]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "*",
            new Ft.AggregateOptions
            {
                Clauses =
                [
                    new Ft.AggregateGroupBy
                    {
                        Fields = ["@category"],
                        Reducers = [Ft.AggregateReducer.RandomSample("@price", 3).As("sample")],
                    },
                ],
            });

        _ = Assert.Single(rows);
        var sampleJson = rows[0][(ValkeyValue)"sample"].ToString();
        var sample = System.Text.Json.JsonSerializer.Deserialize<string[]>(sampleJson!)!;
        Assert.True(sample.Length <= 3, $"RANDOM_SAMPLE size 3 must cap the result; got {sample.Length}");
        Assert.True(sample.Length > 0, "RANDOM_SAMPLE over a non-empty group must return at least one value");
        Assert.All(sample, v => Assert.Contains(v, seededPrices));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_CountDistinctishReducer_CountsDistinctValues(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateTagField("category"), new Ft.CreateTagField("color")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        string[] colors = ["red", "blue", "red", "green", "blue"];
        for (int i = 0; i < colors.Length; i++)
        {
            _ = await client.HashSetAsync($"{index}:doc{i}", [new("category", "a"), new("color", colors[i])]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "*",
            new Ft.AggregateOptions
            {
                Clauses =
                [
                    new Ft.AggregateGroupBy
                    {
                        Fields = ["@category"],
                        Reducers = [Ft.AggregateReducer.CountDistinctish("@color").As("colors")],
                    },
                ],
            });

        var row = Assert.Single(rows);
        Assert.Equal("3", row["colors"]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_QuantileReducer_ReturnsValueAtQuantile(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            [new Ft.CreateTagField("category"), new Ft.CreateNumericField("price")],
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        string[] prices = ["40", "10", "50", "30", "20"];
        for (int i = 0; i < prices.Length; i++)
        {
            _ = await client.HashSetAsync($"{index}:doc{i}", [new("category", "a"), new("price", prices[i])]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "*",
            new Ft.AggregateOptions
            {
                Clauses =
                [
                    new Ft.AggregateGroupBy
                    {
                        Fields = ["@category"],
                        Reducers =
                        [
                            Ft.AggregateReducer.Quantile("@price", 0).As("lowest"),
                            Ft.AggregateReducer.Quantile("@price", 0.5).As("median"),
                            Ft.AggregateReducer.Quantile("@price", 1).As("highest"),
                        ],
                    },
                ],
            });

        var row = Assert.Single(rows);
        Assert.Equal("10", row["lowest"]);
        Assert.Equal("30", row["median"]);
        Assert.Equal("50", row["highest"]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_SortByAdjacentLimit_WidensRetainedRows(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = FtUtils.NewIndexName();
        await Ft.CreateAsync(
            client,
            index,
            new Ft.CreateNumericField("n"),
            new Ft.CreateOptions { Prefixes = [$"{index}:"] });

        for (int i = 1; i <= 15; i++)
        {
            _ = await client.HashSetAsync($"{index}:d{i}", [new("n", i.ToString(System.Globalization.CultureInfo.InvariantCulture))]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "*",
            new Ft.AggregateOptions
            {
                Clauses =
                [
                    new Ft.AggregateSortBy { Expressions = [new Ft.AggregateSortExpression { Expression = "@n", Order = SortOrder.Ascending }] },
                    new Ft.AggregateLimit { Offset = 0, Count = 15 },
                ],
            });

        Assert.Equal(15, rows.Length);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_AddScores_SortsByRealScoreColumn(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = await FtUtils.CreateBasicIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:strong", [new("title", "hello hello hello world")]);
        _ = await client.HashSetAsync($"{index}:weak", [new("title", "hello")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "hello",
            new Ft.AggregateOptions
            {
                AddScores = true,
                LoadFields = ["__key"],
                Clauses = [new Ft.AggregateSortBy { Expressions = [new Ft.AggregateSortExpression { Expression = "@__score", Order = SortOrder.Descending }] }],
            });

        Assert.Equal(2, rows.Length);
        Assert.Equal((ValkeyValue)$"{index}:strong", rows[0][(ValkeyValue)"__key"]);
        Assert.Equal((ValkeyValue)$"{index}:weak", rows[1][(ValkeyValue)"__key"]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_LoadFieldAlias_RenamesLoadedField(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = await FtUtils.CreateBasicIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "hello world")]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.AggregateAsync(
            client,
            index,
            "hello",
            new Ft.AggregateOptions { LoadFieldEntries = [new Ft.LoadField("title", "renamed_title")] });

        _ = Assert.Single(rows);
        Assert.Equal((ValkeyValue)"hello world", rows[0][(ValkeyValue)"renamed_title"]);
        Assert.False(rows[0].ContainsKey((ValkeyValue)"title"));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Aggregate_WithCursor_PagesToExhaustionCoveringEveryKey(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = await FtUtils.CreateBasicIndexAsync(client);
        HashSet<string> allKeys = [];
        for (int i = 0; i < 5; i++)
        {
            string key = $"{index}:doc{i}";
            _ = allKeys.Add(key);
            _ = await client.HashSetAsync(key, [new("title", "hello")]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        HashSet<string> seenKeys = [];
        var page = await Ft.AggregateAsync(
            client,
            index,
            "*",
            new Ft.AggregateOptions { LoadFields = ["__key"] },
            new Ft.CursorOptions { Count = 2 });
        foreach (var row in page.Rows)
        {
            _ = seenKeys.Add(row[(ValkeyValue)"__key"].ToString()!);
        }

        while (!page.Cursor.IsFinished)
        {
            page = await Ft.CursorReadAsync(client, page.Cursor);
            foreach (var row in page.Rows)
            {
                _ = seenKeys.Add(row[(ValkeyValue)"__key"].ToString()!);
            }
        }

        Assert.Equal(allKeys, seenKeys);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Cursor_DelThenRead_RaisesForDeletedCursor(BaseClient client)
    {
        await ModuleUtils.SkipIfSearchModuleNotAvailableAsync(client);
        var index = await FtUtils.CreateBasicIndexAsync(client);
        for (int i = 0; i < 5; i++)
        {
            _ = await client.HashSetAsync($"{index}:doc{i}", [new("title", "hello")]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        var page = await Ft.AggregateAsync(
            client,
            index,
            "*",
            new Ft.CursorOptions { Count = 1 });
        Assert.False(page.Cursor.IsFinished);

        await Ft.CursorDeleteAsync(client, page.Cursor);

        _ = await Assert.ThrowsAsync<Errors.RequestException>(() => Ft.CursorReadAsync(client, page.Cursor));
    }

    #endregion
}
