// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using System.Diagnostics;
using System.Net;

using Valkey.Glide.Commands.Options;
using Valkey.Glide.TestUtils;

using static Valkey.Glide.Errors;
using static Valkey.Glide.TestUtils.Builders;

namespace Valkey.Glide.IntegrationTests;

/// <summary>
/// Tests for connection management commands.
/// </summary>
[Collection(typeof(ConnectionManagementCommandTests))]
[CollectionDefinition(DisableParallelization = true)]
public class ConnectionManagementCommandTests(ServerFixture fixture) : IClassFixture<ServerFixture>
{
    #region Constants

    // TODO #414: Remove when ClientInfoAsync implemented.
    private static readonly GlideString[] InfoCommand = ["CLIENT", "INFO"];

    // Library version is set dynamically by the CD workflow,
    // and defaults to "unknown" for local and CI builds.
    private static readonly string LibVersion =
        Environment.GetEnvironmentVariable("GLIDE_VERSION") ?? "unknown";

    #endregion
    #region ClientInfoAsync

    // TODO #414: Update when ClientInfoAsync implemented.
    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task TestClientInfo_ReportsCorrectLibNameAndVersion(bool clusterMode)
    {
        Version.SkipIfLessThan(Version.Valkey7_2);

        await using var client = await fixture.GetServer(clusterMode).CreateClientAsync();

        var result = client is GlideClusterClient clusterClient
            ? (await clusterClient.CustomCommand(InfoCommand, Route.Random)).SingleValue
            : await ((GlideClient)client).CustomCommand(InfoCommand);
        var info = result!.ToString()!;

        Assert.Contains("lib-name=GlideCsharp", info);
        Assert.Contains($"lib-ver={LibVersion}", info);
        Assert.Contains("name= ", info);
    }

    // TODO #414: Update when ClientInfoAsync implemented.
    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task TestClientInfo_WithClientName_ReportsName(bool clusterMode)
    {
        const string clientName = "client";

        await using BaseClient client = clusterMode
            ? await GlideClusterClient.CreateClient(
                fixture.ClusterServer.CreateConfigBuilder()
                    .WithClientName(clientName)
                    .Build())
            : await GlideClient.CreateClient(
                fixture.StandaloneServer.CreateConfigBuilder()
                    .WithClientName(clientName)
                    .Build());

        var result = client is GlideClusterClient clusterClient
            ? (await clusterClient.CustomCommand(InfoCommand, Route.Random)).SingleValue
            : await ((GlideClient)client).CustomCommand(InfoCommand);

        Assert.Contains($"name={clientName} ", result!.ToString());
    }

    #endregion
    #region ClientKillAsync

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task ClientKillAsync_ByAddress_NonExistentAddress_ReturnsZero(bool clusterMode)
    {
        await using var client = await fixture.GetServer(clusterMode).CreateClientAsync();
        Assert.Equal(0, await client.ClientKillAsync(new ClientFilterOptions().WithAddress("192.0.2.1", 9999)));
    }

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task ClientKillAsync_ByAddress_KillsClient(bool clusterMode)
    {
        await using var client = await fixture.GetServer(clusterMode).CreateClientAsync();

        // TODO #414: Update to use ClientInfoAsync()
        var info = client is GlideClusterClient clusterClient
            ? (await clusterClient.CustomCommand(InfoCommand, Route.Random)).SingleValue!.ToString()!
            : (await ((GlideClient)client).CustomCommand(InfoCommand))!.ToString()!;
        var addr = info.Split(' ').First(f => f.StartsWith("addr=")).Split('=')[1];
        var endpoint = IPEndPoint.Parse(addr);

        var options = new ClientFilterOptions().WithAddress(endpoint.Address.ToString(), (ushort)endpoint.Port).WithSkipMe(false);
        Assert.Equal(1, await client.ClientKillAsync(options));
    }

    // In Valkey, client IDs are only unique per-server. As a result, we only test killing
    // clients by ID for standalone clients, since calls to ClientIdAsync() on cluster clients
    // are routed to all nodes and so could unexpectedly kill other clients.

    [Fact]
    public async Task ClientKillAsync_ById_NonExistentId_ReturnsZero()
    {
        await using var client = await fixture.StandaloneServer.CreateClientAsync();
        Assert.Equal(0, await client.ClientKillAsync(new ClientFilterOptions().WithId(999999999)));
    }

    [Fact]
    public async Task ClientKillAsync_ById_KillsClient()
    {
        await using var client = await fixture.StandaloneServer.CreateClientAsync();

        // TODO #519: ClientIdAsync on standalone is fine
#pragma warning disable CS0618
        var id = await client.ClientIdAsync();
#pragma warning restore CS0618
        var options = new ClientFilterOptions().WithId(id).WithSkipMe(false);
        Assert.Equal(1, await client.ClientKillAsync(options));
    }

    #endregion
    #region ClientPauseAsync / ClientUnpauseAsync

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task TestClientPause_ReadsPausedUntilExpires(bool clusterMode)
    {
        // Request timeout must be longer than the pause duration.
        var pauseFor = TimeSpan.FromSeconds(1);
        var requestTimeout = pauseFor + TimeSpan.FromSeconds(1);

        await using BaseClient client = clusterMode
            ? await GlideClusterClient.CreateClient(
                fixture.ClusterServer.CreateConfigBuilder()
                    .WithRequestTimeout(requestTimeout)
                    .Build())
            : await GlideClient.CreateClient(
                fixture.StandaloneServer.CreateConfigBuilder()
                    .WithRequestTimeout(requestTimeout)
                    .Build());

        var key = Guid.NewGuid().ToString();
        await client.SetAsync(key, "value");

        var sw = Stopwatch.StartNew();
        await client.ClientPauseAsync(pauseFor);

        // Verify that read commands are blocked until the pause expires.
        _ = await client.GetAsync(key);
        Assert.True(sw.Elapsed >= pauseFor);

        await client.ClientUnpauseAsync();
    }

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task TestClientPause_WritesPausedUntilExpires(bool clusterMode)
    {
        // Request timeout must be longer than the pause duration.
        var pauseFor = TimeSpan.FromSeconds(1);
        var requestTimeout = pauseFor + TimeSpan.FromSeconds(1);

        await using BaseClient client = clusterMode
            ? await GlideClusterClient.CreateClient(
                fixture.ClusterServer.CreateConfigBuilder()
                    .WithRequestTimeout(requestTimeout)
                    .Build())
            : await GlideClient.CreateClient(
                fixture.StandaloneServer.CreateConfigBuilder()
                    .WithRequestTimeout(requestTimeout)
                    .Build());

        var key = Guid.NewGuid().ToString();
        await client.SetAsync(key, "before");

        var sw = Stopwatch.StartNew();
        await client.ClientPauseAsync(pauseFor);

        // Verify that write commands are blocked until the pause expires.
        await client.SetAsync(key, "after");
        Assert.True(sw.Elapsed >= pauseFor);

        await client.ClientUnpauseAsync();
    }

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task TestClientPauseWrite_ReadsNotPaused(bool clusterMode)
    {
        await using var client = await fixture.GetServer(clusterMode).CreateClientAsync();

        var key = Guid.NewGuid().ToString();
        await client.SetAsync(key, "before");

        var pauseFor = TimeSpan.FromMinutes(1);
        await client.ClientPauseWriteAsync(pauseFor);

        var sw = Stopwatch.StartNew();

        // Verify that read commands are not blocked.
        Assert.Equal("before", await client.GetAsync(key));
        Assert.True(sw.Elapsed < pauseFor);

        await client.ClientUnpauseAsync();
    }

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task TestClientPauseWrite_ThenUnpause(bool clusterMode)
    {
        await using var client = await fixture.GetServer(clusterMode).CreateClientAsync();

        var key = Guid.NewGuid().ToString();
        await client.SetAsync(key, "before");

        var pausedFor = TimeSpan.FromMinutes(1);
        await client.ClientPauseWriteAsync(pausedFor);

        var sw = Stopwatch.StartNew();

        // Verify that write commands are unblocked once unpaused.
        await client.ClientUnpauseAsync();
        await client.SetAsync(key, "after");
        Assert.True(sw.Elapsed < pausedFor);
    }

    #endregion
    #region ClientTrackingInfoAsync

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task ClientTrackingInfo_Off(bool clusterMode)
    {
        await using var client = await fixture.GetServer(clusterMode).CreateClientAsync();

        var info = await client.ClientTrackingInfoAsync();
        AssertTrackingInfoOff(info);
    }

    [Fact]
    public async Task ClientTrackingInfo_Off_WithRoute()
    {
        await using GlideClusterClient client = await fixture.ClusterServer.CreateClusterClientAsync();

        var response = await client.ClientTrackingInfoAsync(Route.AllNodes);

        Assert.NotEmpty(response.MultiValue);
        foreach (var info in response.MultiValue.Values)
        {
            AssertTrackingInfoOff(info);
        }
    }

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task ClientTrackingInfo_On(bool clusterMode)
    {
        var cache = BuildClientSideCacheConfig().WithServerAssisted();

        await using BaseClient client = clusterMode
            ? await GlideClusterClient.CreateClient(
                fixture.ClusterServer.CreateConfigBuilder()
                    .WithClientSideCache(cache)
                    .Build())
            : await GlideClient.CreateClient(
                fixture.StandaloneServer.CreateConfigBuilder()
                    .WithClientSideCache(cache)
                    .Build());

        AssertTrackingInfoOn(await client.ClientTrackingInfoAsync());
    }

    [Fact]
    public async Task ClientTrackingInfo_On_WithRoute()
    {
        var cache = BuildClientSideCacheConfig().WithServerAssisted();

        await using var client = await GlideClusterClient.CreateClient(
            fixture.ClusterServer.CreateConfigBuilder()
                .WithClientSideCache(cache)
                .Build());

        var response = await client.ClientTrackingInfoAsync(Route.AllNodes);

        Assert.NotEmpty(response.MultiValue);
        foreach (var multiInfo in response.MultiValue.Values)
        {
            AssertTrackingInfoOn(multiInfo);
        }
    }

    #endregion
    #region ResetAsync

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task TestReset_ResetsConnectionState(bool clusterMode)
    {
        var cache = BuildClientSideCacheConfig().WithServerAssisted();

        await using BaseClient client = clusterMode
            ? await GlideClusterClient.CreateClient(
                fixture.ClusterServer.CreateConfigBuilder()
                    .WithClientSideCache(cache)
                    .Build())
            : await GlideClient.CreateClient(
                fixture.StandaloneServer.CreateConfigBuilder()
                    .WithClientSideCache(cache)
                    .Build());

        // Verify tracking is enabled.
        var infoBefore = await client.ClientTrackingInfoAsync();
        Assert.Contains("on", infoBefore.Flags);

        await client.ResetAsync();

        // Verify tracking is disabled after reset.
        var infoAfter = await client.ClientTrackingInfoAsync();
        Assert.Contains("off", infoAfter.Flags);
    }

    #endregion
    #region SelectAsync

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task SelectAsync_ChangesDatabase(bool clusterMode)
    {
        if (clusterMode)
        {
            Version.SkipIfLessThan(Version.Valkey9_0);
        }

        await using var client = await fixture.GetServer(clusterMode).CreateClientAsync();

        var key = Data.BuildKey();
        await client.SetAsync(key, "db0");

        await client.SelectAsync(1);
        Assert.Equal(ValkeyValue.Null, await client.GetAsync(key));

        await client.SelectAsync(0);
        Assert.Equal("db0", await client.GetAsync(key));
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestClients), MemberType = typeof(TestConfiguration))]
    public async Task SelectAsync_InvalidDatabase_Throws(IBaseClient client)
    {
        if (client is IGlideClusterClient)
        {
            Version.SkipIfLessThan(Version.Valkey9_0);
        }

        _ = await Assert.ThrowsAsync<RequestException>(() => client.SelectAsync(-1));
    }

    #endregion
    #region Helpers

    private static void AssertTrackingInfoOff(ClientTrackingInfo info)
    {
        Assert.Equal(new HashSet<string> { "off" }, info.Flags);
        Assert.Equal(-1, info.Redirect);
        Assert.Empty(info.Prefixes);
    }

    private static void AssertTrackingInfoOn(ClientTrackingInfo info)
    {
        Assert.Equal(new HashSet<string> { "on", "bcast" }, info.Flags);
        Assert.Equal(0, info.Redirect);
        Assert.Equal(new HashSet<string> { "" }, info.Prefixes);
    }

    #endregion
}
