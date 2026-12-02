// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.ModuleTests;
using Valkey.Glide.TestUtils;

[assembly: AssemblyFixture(typeof(ModuleTestConfiguration))]

namespace Valkey.Glide.ModuleTests;

/// <summary>
/// Assembly fixture for the module tests. Connects to servers that already have the modules loaded, at the
/// endpoints in <c>MODULES_STANDALONE_ENDPOINT</c> and <c>MODULES_CLUSTER_ENDPOINTS</c>, which the CI
/// <c>test-modules</c> job exports after starting its Docker servers.
/// </summary>
/// <remarks>
/// Unlike <c>Valkey.Glide.IntegrationTests.TestConfiguration</c>, it never starts its own server, because
/// those servers have no modules loaded.
/// </remarks>
public sealed class ModuleTestConfiguration : IDisposable
{
    private const string StandaloneEndpointEnvVar = "MODULES_STANDALONE_ENDPOINT";
    private const string ClusterEndpointsEnvVar = "MODULES_CLUSTER_ENDPOINTS";

    public static Address? StandaloneAddress { get; private set; }

    public static IList<Address> ClusterAddresses { get; private set; } = [];

    public static bool HasCluster => ClusterAddresses.Count > 0;

    public ModuleTestConfiguration()
    {
        var standaloneEndpoint = Environment.GetEnvironmentVariable(StandaloneEndpointEnvVar);
        if (string.IsNullOrWhiteSpace(standaloneEndpoint))
        {
            throw new InvalidOperationException(
                $"{StandaloneEndpointEnvVar} is not set. The module tests need servers with the modules loaded.");
        }

        StandaloneAddress = Address.FromHosts(standaloneEndpoint).First();

        var clusterEndpoints = Environment.GetEnvironmentVariable(ClusterEndpointsEnvVar);
        if (!string.IsNullOrWhiteSpace(clusterEndpoints))
        {
            ClusterAddresses = Address.FromHosts(clusterEndpoints);
        }
    }

    public static GlideClient CreateStandaloneClient()
    {
        Address address = StandaloneAddress
            ?? throw new InvalidOperationException($"{nameof(StandaloneAddress)} was never set; the fixture constructor should have thrown first.");

        return GlideClient.CreateClient(
            Config.BuildStandaloneConfig(address, requestTimeout: TimeSpan.FromSeconds(30))
                .WithProtocolVersion(ConnectionConfiguration.Protocol.RESP3)
                .Build())
            .GetAwaiter()
            .GetResult();
    }

    public static GlideClusterClient? CreateClusterClient()
    {
        if (!HasCluster)
        {
            return null;
        }

        Address address = ClusterAddresses.First();
        return GlideClusterClient.CreateClient(
            Config.BuildClusterConfig(address, requestTimeout: TimeSpan.FromSeconds(30))
                .WithProtocolVersion(ConnectionConfiguration.Protocol.RESP3)
                .Build())
            .GetAwaiter()
            .GetResult();
    }

    /// <summary>
    /// Every client under test: the standalone module server, plus the cluster module deployment
    /// when its endpoints were provided.
    /// </summary>
    public static TheoryData<BaseClient> TestClients
    {
        get
        {
            if (field.Count == 0)
            {
                List<BaseClient> clients = [CreateStandaloneClient()];
                GlideClusterClient? cluster = CreateClusterClient();
                if (cluster is not null)
                {
                    clients.Add(cluster);
                }

                field = [.. clients];
                s_testClientsWereCreated = true;
            }

            return field;
        }
    } = [];

    private static bool s_testClientsWereCreated;

    public void Dispose()
    {
        if (!s_testClientsWereCreated)
        {
            return;
        }

        foreach (TheoryDataRow<BaseClient> row in TestClients)
        {
            row.Data.Dispose();
        }
    }
}
