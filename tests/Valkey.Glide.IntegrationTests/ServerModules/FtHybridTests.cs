// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ServerModules;

namespace Valkey.Glide.IntegrationTests.ServerModules;

/// <summary>
/// Integration tests for <c>FT.HYBRID</c>:
/// <list type="bullet">
/// <item><see cref="Ft.HybridAsync(BaseClient, ValkeyKey, Ft.HybridSearchArm, Ft.HybridVsimArm)"/></item>
/// <item><see cref="Ft.HybridAsync(BaseClient, ValkeyKey, Ft.HybridSearchArm, Ft.HybridVsimArm, Ft.HybridOptions)"/></item>
/// <item><see cref="Ft.HybridAsync(BaseClient, ValkeyKey, Ft.HybridSearchArm, Ft.HybridVsimArm, Ft.CursorOptions)"/></item>
/// </list>
/// </summary>
/// <seealso href="https://valkey.io/commands/ft.hybrid/">Valkey commands – FT.HYBRID</seealso>
public class FtHybridTests(TestConfiguration config)
{
    public TestConfiguration Config { get; } = config;

    #region Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_BasicTwoArmCall_FusesBothArmsResults(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "hello world"), new("price", "10"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        _ = await client.HashSetAsync($"{index}:doc2", [new("title", "nothing matches"), new("price", "20"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world" },
            new Ft.HybridVsimArm { Field = "vec", Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f), K = 10 });

        Assert.Equal(
            new HashSet<string> { $"{index}:doc1", $"{index}:doc2" },
            [.. rows.Select(r => r[(ValkeyValue)"__key"].ToString())]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_RrfCombine_FusesByReciprocalRank(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:both", [new("title", "hello world"), new("price", "10"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        _ = await client.HashSetAsync($"{index}:neither", [new("title", "nothing"), new("price", "20"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world" },
            new Ft.HybridVsimArm { Field = "vec", Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f), K = 10 },
            new Ft.HybridOptions { Combine = new Ft.HybridRrf { Constant = 60 } });

        Assert.NotEmpty(rows);
        Assert.Equal($"{index}:both", rows[0][(ValkeyValue)"__key"].ToString());
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_FilterImmediatelyAfterVsimArmWithNoLoad_IsNotClaimedAsVsimPrefilter(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:positive", [new("title", "hello world"), new("price", "10"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        _ = await client.HashSetAsync($"{index}:negative", [new("title", "hello world"), new("price", "-5"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world", YieldScoreAs = "ss" },
            new Ft.HybridVsimArm { Field = "vec", Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f), K = 10 },
            new Ft.HybridOptions
            {
                Clauses = [new Ft.AggregateFilter("@price > 0")],
            });

        _ = Assert.Single(rows);
        Assert.Equal($"{index}:positive", rows[0][(ValkeyValue)"__key"].ToString());
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_LinearCombine_WeightsSearchAndVsimArms(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:both", [new("title", "hello world"), new("price", "10"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        _ = await client.HashSetAsync($"{index}:neither", [new("title", "nothing"), new("price", "20"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world" },
            new Ft.HybridVsimArm { Field = "vec", Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f), K = 10 },
            new Ft.HybridOptions { Combine = new Ft.HybridLinear { Alpha = 0.5, Beta = 0.5 } });

        Assert.NotEmpty(rows);
        Assert.Equal($"{index}:both", rows[0][(ValkeyValue)"__key"].ToString());
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_FunctionCombine_YieldsBothArmScoreColumns(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "hello world"), new("price", "10"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world", YieldScoreAs = "ss" },
            new Ft.HybridVsimArm { Field = "vec", Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f), K = 10, YieldScoreAs = "vs" },
            new Ft.HybridOptions
            {
                Combine = new Ft.HybridFunction { Expr = "@ss + @vs", YieldScoreAs = "fused" },
                Clauses = [new Ft.AggregateApply { Expression = "@ss", Name = "search_score_col" }],
            });

        _ = Assert.Single(rows);
        Assert.True(rows[0].ContainsKey((ValkeyValue)"fused"));
        Assert.True(rows[0].ContainsKey((ValkeyValue)"search_score_col"));
        Assert.True(double.TryParse(rows[0][(ValkeyValue)"search_score_col"].ToString(), System.Globalization.CultureInfo.InvariantCulture, out double parsedScore));
        Assert.True(parsedScore >= 0);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_WithCursor_PagesToExhaustionCoveringEveryKey(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        HashSet<string> allKeys = [];
        for (int i = 0; i < 5; i++)
        {
            string key = $"{index}:doc{i}";
            _ = allKeys.Add(key);
            _ = await client.HashSetAsync(key, [new("title", "hello world"), new("price", $"{i * 10}"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        HashSet<string> seenKeys = [];
        var page = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world" },
            new Ft.HybridVsimArm { Field = "vec", Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f), K = 10 },
            new Ft.HybridOptions
            {
                Combine = new Ft.HybridRrf(),
                Clauses = [new Ft.AggregateLimit { Offset = 0, Count = 10 }],
            },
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
    public async Task Hybrid_LocalOnly_IsAcceptedByTheServer(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "hello world"), new("price", "10"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world" },
            new Ft.HybridVsimArm { Field = "vec", Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f), K = 10 },
            new Ft.HybridOptions { LocalOnly = true });

        Assert.NotEmpty(rows);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_VectorGivenAsExplicitParamReference_MatchesInlineBytesResult(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:doc1", [new("title", "hello world"), new("price", "10"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        byte[] vectorBytes = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f);

        var inlineRows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world" },
            new Ft.HybridVsimArm { Field = "vec", Vector = vectorBytes, K = 10 });

        var paramRows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "hello world" },
            new Ft.HybridVsimArm { Field = "vec", Vector = "$myvec", K = 10 },
            new Ft.HybridOptions { Params = new Dictionary<ValkeyValue, ValkeyValue> { [(ValkeyValue)"myvec"] = (ValkeyValue)vectorBytes } });

        Assert.Equal(
            inlineRows.Select(r => r[(ValkeyValue)"__key"].ToString()).ToHashSet(),
            [.. paramRows.Select(r => r[(ValkeyValue)"__key"].ToString())]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_VsimFilterWithPolicy_RestrictsToMatchingDocuments(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        _ = await client.HashSetAsync($"{index}:included", [new("title", "hello world"), new("price", "10"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        _ = await client.HashSetAsync($"{index}:excluded", [new("title", "hello world"), new("price", "-5"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "nonmatchingterm" },
            new Ft.HybridVsimArm
            {
                Field = "vec",
                Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f),
                K = 10,
                Filter = new Ft.HybridVsimFilter("@price:[0 +inf]") { Policy = Ft.HybridFilterPolicy.Adhoc },
            });

        Assert.Equal(
            new HashSet<string> { $"{index}:included" },
            [.. rows.Select(r => r[(ValkeyValue)"__key"].ToString())]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Hybrid_WithoutK_UsesEngineDefaultOfTen(BaseClient client)
    {
        await ModuleUtils.SkipIfSearch13NotAvailableAsync(client);
        var index = await FtUtils.CreateVectorIndexAsync(client);
        for (int i = 0; i < 15; i++)
        {
            _ = await client.HashSetAsync($"{index}:doc{i}", [new("title", "hello world"), new("price", $"{i}"), new("vec", FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f))]);
        }

        await FtUtils.WaitForIndexingAsync(client, index);

        var rows = await Ft.HybridAsync(
            client,
            index,
            new Ft.HybridSearchArm { Query = "termthatmatchesnothingatall" },
            new Ft.HybridVsimArm { Field = "vec", Vector = FtUtils.PackVector(0.1f, 0.2f, 0.3f, 0.4f) });

        Assert.Equal(10, rows.Length);
    }

    #endregion
}
