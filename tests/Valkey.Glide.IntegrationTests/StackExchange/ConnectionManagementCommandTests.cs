// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using static Valkey.Glide.Errors;

namespace Valkey.Glide.IntegrationTests.StackExchange;

/// <summary>
/// Tests for <see cref="IDatabaseAsync"/> connection management commands.
/// </summary>
public class ConnectionManagementCommandTests(TestConfiguration config)
{
    public TestConfiguration Config { get; } = config;

    #region SelectAsync

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestDatabases), MemberType = typeof(TestConfiguration))]
    public async Task SelectAsync_DefaultDatabase_Succeeds(IDatabaseAsync db)
        => await db.SelectAsync(0);

    // Switching to another valid database affects tests running in parallel, so test an invalid index instead.
    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(TestConfiguration.TestDatabases), MemberType = typeof(TestConfiguration))]
    public async Task SelectAsync_InvalidDatabase_Throws(IDatabaseAsync db)
        => _ = await Assert.ThrowsAsync<RequestException>(() => db.SelectAsync(-1));

    #endregion
}
