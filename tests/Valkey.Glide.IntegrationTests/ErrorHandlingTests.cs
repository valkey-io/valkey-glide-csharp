// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.TestUtils;

using static Valkey.Glide.ConnectionConfiguration;
using static Valkey.Glide.Errors;

namespace Valkey.Glide.IntegrationTests;

[Collection(typeof(ErrorHandlingTests))]
[CollectionDefinition(DisableParallelization = true)]
public class ErrorHandlingTests
{
    [Fact]
    public async Task ErrorIfConnectionFailed() =>
        await Assert.ThrowsAsync<ConnectionException>(async () =>
            await GlideClient.CreateClient(new StandaloneClientConfigurationBuilder().WithAddress(null, 42).Build())
        );

    [Fact]
    public async Task ErrorIfIncorrectArgs()
    {
        await using GlideClient client = TestConfiguration.DefaultStandaloneClient();
        _ = await Assert.ThrowsAsync<RequestException>(()
            => client.CustomCommand(["ping", "pong", "pang"])
        );
    }

    [Theory]
    [MemberData(nameof(Data.ClusterMode), MemberType = typeof(Data))]
    public async Task ErrorIfClientDisposed(bool clusterMode)
    {
        BaseClient client = clusterMode ? TestConfiguration.DefaultClusterClient() : TestConfiguration.DefaultStandaloneClient();
        client.Dispose();

        var e = await Assert.ThrowsAsync<ObjectDisposedException>(() => client.GetAsync("key"));
        Assert.Equal(client.GetType().FullName, e.ObjectName);
    }
}
