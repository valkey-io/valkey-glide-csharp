// Copyright Valkey GLIDE Project Contributors - SPDX Identifier: Apache-2.0

using Valkey.Glide.TestUtils;

using static Valkey.Glide.ConnectionConfiguration;
using static Valkey.Glide.Errors;
using static Valkey.Glide.IntegrationTests.PubSubUtils;
using static Valkey.Glide.TestUtils.Data;

namespace Valkey.Glide.IntegrationTests;

/// <summary>
/// Integration tests for pub/sub queue.
/// </summary>
[Collection(typeof(PubSubQueueTests))]
[CollectionDefinition(DisableParallelization = true)]
public class PubSubQueueTests
{
    [Theory]
    [MemberData(nameof(ClusterAndChannelModeData), MemberType = typeof(PubSubUtils))]
    public static async Task Queue_Channel_ReceivesMessage(bool isCluster, PubSubChannelMode channelMode)
    {
        var message = BuildMessage(channelMode);
        await using var subscriber = await BuildSubscriber(isCluster, message);

        await using var publisher = BuildPublisher(isCluster);
        await PublishAsync(publisher, message);

        // Verify that message is received.
        PubSubMessageQueue queue = subscriber.PubSubQueue!;

        await Polling.WaitFor(
            () => queue.Count > 0,
            "Expected message was not received.",
            timeout: MaxDuration,
            interval: RetryInterval);

        var received = await queue.GetMessageAsync(TestContext.Current.CancellationToken);
        Assert.Equal(message, received);
    }

    [Theory]
    [MemberData(nameof(ClusterMode), MemberType = typeof(Data))]
    public static async Task Queue_WithHighVolume_HandlesAllMessages(bool isCluster)
    {
        var channel = BuildChannel();

        var messageCount = 100;
        var messages = Enumerable.Range(0, messageCount).Select(i => PubSubMessage.FromChannel($"Message-{i:D3}", channel)).ToArray();

        await using var subscriber = await BuildSubscriber(isCluster, messages);

        // Publish many messages rapidly.
        await using var publisher = BuildPublisher(isCluster);
        await PublishAsync(publisher, messages);

        // Verify that all messages are received.
        PubSubMessageQueue queue = subscriber.PubSubQueue!;

        await Polling.WaitFor(
            () => queue!.Count >= messageCount,
            $"Expected {messageCount} messages but only received {queue.Count}.",
            timeout: MaxDuration,
            interval: RetryInterval);

        Assert.Equal(messageCount, queue.Count);
    }

    [Fact]
    public static async Task Queue_IsAvailableWhileClientConnects()
    {
        // The native client delivers messages as soon as the subscription is confirmed, before the create call returns.
        // The address resolver runs inside that same call, so the queue must already exist when it is invoked.
        CapturingClient? client = null;
        PubSubMessageQueue? queueWhileConnecting = null;

        var config = TestConfiguration.DefaultClientConfig()
            .WithAddressResolver((host, port) =>
            {
                queueWhileConnecting ??= client!.PubSubQueue;
                return (host, port);
            })
            .WithPubSubSubscriptions(new StandalonePubSubSubscriptionConfig().WithChannel(BuildChannel()))
            .Build();

        await using var subscriber = await CapturingClient.CreateAsync(config, c => client = c);

        Assert.NotNull(queueWhileConnecting);
        Assert.Same(subscriber.PubSubQueue, queueWhileConnecting);
    }

    [Fact]
    public static async Task Queue_IsDisposedWhenClientCreationFails()
    {
        CapturingClient? client = null;
        PubSubMessageQueue? queueWhileConnecting = null;

        // Nothing listens on port 42, so creation fails after the address resolver has run.
        var config = new StandaloneClientConfigurationBuilder()
            .WithAddress(null, 42)
            .WithAddressResolver((host, port) =>
            {
                queueWhileConnecting ??= client!.PubSubQueue;
                return (host, port);
            })
            .WithPubSubSubscriptions(new StandalonePubSubSubscriptionConfig().WithChannel(BuildChannel()))
            .Build();

        _ = await Assert.ThrowsAsync<ConnectionException>(() => CapturingClient.CreateAsync(config, c => client = c));

        Assert.NotNull(queueWhileConnecting);
        _ = Assert.Throws<ObjectDisposedException>(() => queueWhileConnecting.TryGetMessage(out _));
    }

    /// <summary>
    /// A standalone client that is handed to the test as soon as it is constructed, before it connects.
    /// </summary>
    private sealed class CapturingClient : GlideClient
    {
        public static Task<CapturingClient> CreateAsync(StandaloneClientConfiguration config, Action<CapturingClient> onConstructed)
        {
            CapturingClient Construct()
            {
                CapturingClient client = new();
                onConstructed(client);
                return client;
            }

            return CreateClient(config, Construct);
        }
    }
}
