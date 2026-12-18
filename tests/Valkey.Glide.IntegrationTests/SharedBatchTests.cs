// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.Commands.Options;
using Valkey.Glide.Pipeline;
using Valkey.Glide.TestUtils;

using static Valkey.Glide.Errors;
using static Valkey.Glide.TestUtils.Builders;
using static Valkey.Glide.TestUtils.Data;

namespace Valkey.Glide.IntegrationTests;

[Collection(typeof(SharedBatchTests))]
[CollectionDefinition(DisableParallelization = true)]
public class SharedBatchTests
{
    #region Test Data

    public static MatrixTheoryData<BaseClient, bool> GetTestClientWithAtomic
        => new(TestConfiguration.TestClients.Select(row => row.Data), IsAtomic.Select(row => row.Data));

    #endregion
    #region Batch Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(GetTestClientWithAtomic))]
    public async Task BatchRaiseOnError(BaseClient client, bool isAtomic)
    {
        bool isCluster = client is GlideClusterClient;
        string key1 = "{BatchRaiseOnError}" + Guid.NewGuid();
        string key2 = "{BatchRaiseOnError}" + Guid.NewGuid();

        Pipeline.IBatch batch = isCluster ? new ClusterBatch(isAtomic) : new Batch(isAtomic);

        _ = batch
            .Set(key1, "hello")
            .ListLeftPop(key1)
            .Delete(key1)
            .Rename(key1, key2);

        object?[] res = isCluster
            ? (await ((GlideClusterClient)client).Exec((ClusterBatch)batch, false))!
            : (await ((GlideClient)client).Exec((Batch)batch, false))!;

        // Exceptions aren't raised, but stored in the result set
        Assert.Multiple(
            () => Assert.Equal(4, res.Length),
            () => Assert.Equal(true, res[0]),
            () => Assert.Equal(true, res[2]),
            () => Assert.IsType<RequestException>(res[1]),
            () => Assert.IsType<RequestException>(res[3]),
            () => Assert.Contains("wrong kind of value", (res[1] as RequestException)!.Message),
            () => Assert.Contains("no such key", (res[3] as RequestException)!.Message)
        );

        // First exception is raised, all data lost
        Exception err = await Assert.ThrowsAsync<RequestException>(async () => _ = isCluster
            ? await ((GlideClusterClient)client).Exec((ClusterBatch)batch, true)
            : await ((GlideClient)client).Exec((Batch)batch, true));
        Assert.Contains("wrong kind of value", err.Message);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(GetTestClientWithAtomic))]
    public async Task BatchDumpAndRestore(BaseClient client, bool isAtomic)
    {
        bool isCluster = client is GlideClusterClient;
        string key1 = "{DumpRestore}" + Guid.NewGuid();
        string key2 = "{DumpRestore}" + Guid.NewGuid();

        Pipeline.IBatch batch = isCluster ? new ClusterBatch(isAtomic) : new Batch(isAtomic);
        _ = batch.Set(key1, "hello").Dump(key1);

        object?[] res = isCluster
            ? (await ((GlideClusterClient)client).Exec((ClusterBatch)batch, false))!
            : (await ((GlideClient)client).Exec((Batch)batch, false))!;

        Assert.Multiple(
            () => Assert.Equal(2, res.Length),
            () => Assert.True((bool)res[0]!),
            () => Assert.IsType<byte[]?>(res[1])
        );

        Pipeline.IBatch batch2 = isCluster ? new ClusterBatch(isAtomic) : new Batch(isAtomic);
        _ = batch2.Delete([key1, key2]).Restore(key1, (byte[])res[1]!).Restore(key2, (byte[])res[1]!, new RestoreOptions { ExpireAt = DateTimeOffset.UtcNow.AddHours(1) });

        res = isCluster
            ? (await ((GlideClusterClient)client).Exec((ClusterBatch)batch2, false))!
            : (await ((GlideClient)client).Exec((Batch)batch2, false))!;

        Assert.Equal([1L, ValkeyValue.Ok, ValkeyValue.Ok], res);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(GetTestClientWithAtomic))]
    public async Task BatchReset(BaseClient client, bool isAtomic)
    {
        Pipeline.IBatch batch = client is GlideClusterClient
            ? new ClusterBatch(isAtomic)
            : new Batch(isAtomic);

        _ = batch.ResetAsync();

        if (isAtomic)
        {
            // RESET cannot be used in atomic batches.
            _ = await Assert.ThrowsAsync<RequestException>(async () => _ =
                client is GlideClusterClient clusterClient
                ? await clusterClient.Exec((ClusterBatch)batch, true)
                : await ((GlideClient)client).Exec((Batch)batch, true));
        }
        else
        {
            var res = client is GlideClusterClient clusterClient
                ? (await clusterClient.Exec((ClusterBatch)batch, false))!
                : (await ((GlideClient)client).Exec((Batch)batch, false))!;

            Assert.Equal("RESET", Assert.Single(res)?.ToString());
        }
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(GetTestClientWithAtomic))]
    public async Task BatchMigrate(BaseClient client, bool isAtomic)
    {
        using var destServer = new StandaloneServer();
        await using var destClient = await destServer.CreateStandaloneClientAsync();

        string key = "{BatchMigrate}" + Guid.NewGuid();
        string value = "batch-migrate-value";

        await client.SetAsync(key, value);

        using var options = BuildMigrateOptions(address: destServer.Address);

        object?[] results;
        if (client is GlideClusterClient clusterClient)
        {
            ClusterBatch batch = new(isAtomic);
            _ = batch.Migrate(key, options);
            results = (await clusterClient.Exec(batch, false))!;
        }
        else
        {
            Batch batch = new(isAtomic);
            _ = batch.Migrate(key, options);
            results = (await ((GlideClient)client).Exec(batch, false))!;
        }

        Assert.True((bool)results[0]!);
        Assert.False(await client.ExistsAsync(key));
        Assert.Equal(value, await destClient.GetAsync(key));
    }

    #endregion
    #region Transaction Tests

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Transaction_WatchedKeysModified_Fails(BaseClient client)
    {
        var keys = BuildKeysOnAllPrimaries();

        // Watch all keys before each transaction, since EXEC clears all watched keys on its connection.
        foreach (var key in keys)
        {
            await client.WatchAsync(keys);
            await client.SetAsync(key, "value");

            Assert.Null(await ExecSetTransaction(client, key, "modified"));
            Assert.Equal("value", await client.GetAsync(key));
        }

        await client.UnwatchAsync();
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task Transaction_WatchedKeysModifiedThenUnwatched_Succeeds(BaseClient client)
    {
        var keys = BuildKeysOnAllPrimaries();

        await client.WatchAsync(keys);

        foreach (var key in keys)
        {
            await client.SetAsync(key, "value");
        }

        await client.UnwatchAsync();

        foreach (var key in keys)
        {
            Assert.NotNull(await ExecSetTransaction(client, key, "modified"));
            Assert.Equal("modified", await client.GetAsync(key));
        }
    }

    #endregion
    #region Helpers

    /// <summary>
    /// Executes a transaction that sets <paramref name="key"/> to <paramref name="value"/>.
    /// Returns <see langword="null"/> if the transaction was aborted because a watched key was modified.
    /// </summary>
    private static async Task<object?[]?> ExecSetTransaction(BaseClient client, ValkeyKey key, ValkeyValue value)
        => client is GlideClusterClient clusterClient
            ? await clusterClient.Exec(new ClusterBatch(true).SetAsync(key, value), true)
            : await ((GlideClient)client).Exec(new Batch(true).SetAsync(key, value), true);

    #endregion
}
